using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Protocol;
using StudioCore.Application;
using StudioCore.Interface;
using System;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// The MCP (Model Context Protocol) server: lets AI assistants read and edit the open project's params and text.
/// It listens on http://127.0.0.1:{port}/mcp (Streamable HTTP). Clients that can only start a command use the
/// Smithbox.Mcp shim, which forwards stdio to this endpoint.
/// Started, stopped or moved to a new port by <see cref="ApplySettings"/> whenever the settings change.
/// </summary>
public static class McpServerHost
{
    private static readonly SemaphoreSlim Gate = new(1, 1);

    private static WebApplication _app;
    private static int _runningPort;

    public static bool IsRunning => _app != null;

    /// <summary>
    /// The endpoint clients connect to, for the settings page.
    /// </summary>
    public static string Url => $"http://127.0.0.1:{(IsRunning ? _runningPort : CFG.Current.Program.Mcp_Port)}/mcp";

    /// <summary>
    /// Why the last start failed (e.g. the port is in use), or null.
    /// </summary>
    public static string LastError { get; private set; }

    /// <summary>
    /// Starts, stops or restarts the server to match the settings. Returns at once; the work runs in the background.
    /// </summary>
    public static void ApplySettings()
    {
        _ = Task.Run(ApplySettingsAsync);
    }

    private static async Task ApplySettingsAsync()
    {
        await Gate.WaitAsync().ConfigureAwait(false);

        try
        {
            // The headless capture mode runs its own server, whatever the settings say
            var enable = McpCaptureMode.Active || CFG.Current.Program.Mcp_Enable_Server;
            var port = McpCaptureMode.Active ? McpCaptureMode.Port : CFG.Current.Program.Mcp_Port;

            if (_app != null && (!enable || port != _runningPort))
            {
                await StopInternalAsync().ConfigureAwait(false);
            }

            if (enable && _app == null)
            {
                await StartInternalAsync(port).ConfigureAwait(false);
            }
        }
        finally
        {
            Gate.Release();
        }
    }

    private static async Task StartInternalAsync(int port)
    {
        LastError = null;

        if (port is < 1 or > 65535)
        {
            LastError = LOC.Get("SYS_MCP_Invalid_Port", port);
            Smithbox.LogError(typeof(McpServerHost), LastError);
            return;
        }

        WebApplication app = null;

        McpToolGroups.Initialize();

        try
        {
            var builder = WebApplication.CreateSlimBuilder();

            // Smithbox has its own logger; Kestrel's console logging would only be noise
            builder.Logging.ClearProviders();

            // Loopback only: the server is for assistants on this machine
            builder.WebHost.UseKestrel(options => options.Listen(IPAddress.Loopback, port));

            builder.Services
                .AddMcpServer(options =>
                {
                    options.ServerInfo = new Implementation
                    {
                        Name = "Smithbox",
                        Title = "Smithbox",
                        Version = Smithbox.Instance?._version ?? "unknown"
                    };
                    options.ServerInstructions = McpTools.ServerInstructions;

                    // One shared collection, which McpToolGroups narrows to the groups in use; changes to it are
                    // sent to connected clients as a changed tool list
                    options.ToolCollection = McpToolGroups.Collection;

                    // Reference material and task prompts (F5, P8): fixed lists, not split into tool groups
                    options.ResourceCollection = McpToolGroups.Resources();
                    options.PromptCollection = McpToolGroups.Prompts();
                })
                // Clients on the older protocol (initialize handshake, most today) get a session, which is what lets
                // the SDK push a changed tool list to them; clients on 2026-07-28 or later are served per request, which
                // has no channel for it, so they see a group change the next time they list tools
                .WithHttpTransport(http => http.SessionMode = ModelContextProtocol.AspNetCore.HttpServerSessionMode.StatefulForInitializeClients)
                .WithRequestFilters(filters => filters.AddCallToolFilter(next => async (context, ct) =>
                {
                    McpCaptureMode.NoteActivity();

                    // A tool of a group that isn't offered: say why, rather than "unknown tool"
                    var disabled = McpToolGroups.DisabledMessage(context.Params?.Name);

                    if (disabled != null)
                        return McpToolGroups.ErrorResult(disabled);

                    return await next(context, ct).ConfigureAwait(false);
                }));

            app = builder.Build();
            app.MapMcp("/mcp");

            await app.StartAsync().ConfigureAwait(false);

            _app = app;
            _runningPort = port;

            Smithbox.Log(typeof(McpServerHost), LOC.Get("SYS_MCP_Server_Running", Url));
        }
        catch (Exception e)
        {
            LastError = LOC.Get("SYS_MCP_Server_Start_Failed", port, e.Message);
            Smithbox.LogError(typeof(McpServerHost), LastError, e);

            if (app != null)
            {
                try
                {
                    await app.DisposeAsync().ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // Already failed; the start error is the one worth reporting
                }
            }
        }
    }

    private static async Task StopInternalAsync()
    {
        var app = _app;
        _app = null;

        try
        {
            await app.StopAsync().ConfigureAwait(false);
            await app.DisposeAsync().ConfigureAwait(false);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(McpServerHost), LOC.Get("SYS_MCP_Server_Stop_Failed", e.Message), e);
        }

        Smithbox.Log(typeof(McpServerHost), LOC.Get("SYS_MCP_Server_Stopped"));
    }
}
