using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Smithbox.Mcp;

/// <summary>
/// Forwards MCP messages between stdio (the client that started this program) and Smithbox's MCP server
/// (Streamable HTTP on localhost). It doesn't read the messages, so every tool Smithbox has works through it.
/// </summary>
/// <remarks>
/// Usage: Smithbox.Mcp [--port 22730] [--url http://127.0.0.1:22730/mcp]
/// Smithbox must be running with Settings > System > MCP Server > Enable MCP Server on.
/// If Smithbox can't be reached, the pending request gets an error saying so and this program exits; the client
/// can start it again once Smithbox is running.
/// </remarks>
internal static class Program
{
    private const int DefaultPort = 22730;

    private static async Task<int> Main(string[] args)
    {
        Uri endpoint;

        try
        {
            endpoint = ParseEndpoint(args);
        }
        catch (ArgumentException e)
        {
            await Console.Error.WriteLineAsync(e.Message);
            await Console.Error.WriteLineAsync("Usage: Smithbox.Mcp [--port <port>] [--url <http://127.0.0.1:port/mcp>]");
            return 2;
        }

        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        await using var local = new StdioServerTransport("Smithbox");
        await using var http = new HttpClientTransport(new HttpClientTransportOptions
        {
            Endpoint = endpoint,
            TransportMode = HttpTransportMode.StreamableHttp,
            Name = "Smithbox"
        });

        ITransport remote;

        try
        {
            remote = await http.ConnectAsync(cts.Token);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            var text = Unreachable(endpoint, e);
            await Console.Error.WriteLineAsync(text);

            // Answer the client's first request (its initialize) with the reason, so it doesn't just see the program exit
            using var wait = CancellationTokenSource.CreateLinkedTokenSource(cts.Token);
            wait.CancelAfter(TimeSpan.FromSeconds(10));

            try
            {
                var first = await local.MessageReader.ReadAsync(wait.Token);
                if (first is JsonRpcRequest request)
                {
                    await local.SendMessageAsync(new JsonRpcError
                    {
                        Id = request.Id,
                        Error = new JsonRpcErrorDetail { Code = -32603, Message = text }
                    }, CancellationToken.None);
                }
            }
            catch (Exception)
            {
                // No request came (or stdin closed): the stderr line is all there is to report
            }

            return 1;
        }

        await using (remote)
        {
            var exitCode = 0;

            // Client -> Smithbox. Two kinds of failed send:
            // - Smithbox answered with an HTTP error (e.g. 404 for a method it doesn't have, such as prompts/list):
            //   pass its JSON-RPC error on and carry on.
            // - Smithbox can't be reached (closed, or the server turned off): answer the request with that, so the
            //   client shows a reason instead of waiting, then stop.
            var toSmithbox = Task.Run(async () =>
            {
                await foreach (var message in local.MessageReader.ReadAllAsync(cts.Token))
                {
                    try
                    {
                        await remote.SendMessageAsync(message, cts.Token);
                    }
                    catch (Exception e) when (e is not OperationCanceledException)
                    {
                        var request = message as JsonRpcRequest;
                        var answered = FindHttpError(e)?.StatusCode != null;

                        if (answered)
                        {
                            if (request != null)
                            {
                                await local.SendMessageAsync(ErrorFromResponse(request, e), CancellationToken.None);
                            }

                            continue;
                        }

                        var text = Unreachable(endpoint, e);
                        await Console.Error.WriteLineAsync(text);

                        if (request != null)
                        {
                            await local.SendMessageAsync(new JsonRpcError
                            {
                                Id = request.Id,
                                Error = new JsonRpcErrorDetail { Code = -32603, Message = text }
                            }, CancellationToken.None);
                        }

                        exitCode = 1;
                        return;
                    }
                }
            });

            // Smithbox -> client
            var toClient = Task.Run(async () =>
            {
                await foreach (var message in remote.MessageReader.ReadAllAsync(cts.Token))
                {
                    await local.SendMessageAsync(message, cts.Token);
                }
            });

            // Either side closing ends the session: the client exited, or Smithbox closed
            try
            {
                await Task.WhenAny(toSmithbox, toClient);
            }
            finally
            {
                cts.Cancel();
            }

            try
            {
                await Task.WhenAll(toSmithbox, toClient);
            }
            catch (OperationCanceledException)
            {
                // Expected: the other direction was cancelled
            }
            catch (Exception e)
            {
                await Console.Error.WriteLineAsync($"Smithbox MCP connection closed: {e.Message}");
                exitCode = exitCode == 0 ? 1 : exitCode;
            }

            return exitCode;
        }
    }

    private static Uri ParseEndpoint(string[] args)
    {
        var port = DefaultPort;
        string? url = null;

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--port" when i + 1 < args.Length:
                    if (!int.TryParse(args[++i], NumberStyles.Integer, CultureInfo.InvariantCulture, out port) || port is < 1 or > 65535)
                        throw new ArgumentException($"Invalid port '{args[i]}'.");
                    break;

                case "--url" when i + 1 < args.Length:
                    url = args[++i];
                    break;

                default:
                    throw new ArgumentException($"Unknown argument '{args[i]}'.");
            }
        }

        if (url != null)
        {
            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || (uri.Scheme != "http" && uri.Scheme != "https"))
                throw new ArgumentException($"Invalid URL '{url}'.");

            return uri;
        }

        return new Uri($"http://127.0.0.1:{port}/mcp");
    }

    private static HttpRequestException? FindHttpError(Exception? e)
    {
        for (; e != null; e = e.InnerException)
        {
            if (e is HttpRequestException http)
                return http;
        }

        return null;
    }

    /// <summary>
    /// The JSON-RPC error Smithbox sent with its HTTP error, re-addressed to the request. The SDK only exposes the
    /// response in the exception text ("... Response body: event: message\ndata: {json}"), so it is read from there;
    /// when it can't be, the client gets the HTTP error as the message.
    /// </summary>
    private static JsonRpcError ErrorFromResponse(JsonRpcRequest request, Exception e)
    {
        var errorCode = -32603;
        var errorMessage = FindHttpError(e)?.Message ?? e.Message;

        var text = e.ToString();
        var start = text.IndexOf("data: {", StringComparison.Ordinal);

        if (start >= 0)
        {
            start += "data: ".Length;
            var end = text.IndexOf('\n', start);
            var json = end < 0 ? text[start..] : text[start..end];

            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json.Trim());
                if (doc.RootElement.TryGetProperty("error", out var error))
                {
                    if (error.TryGetProperty("code", out var code) && code.TryGetInt32(out var c))
                        errorCode = c;
                    if (error.TryGetProperty("message", out var message) && message.GetString() is { } m)
                        errorMessage = m;
                }
            }
            catch (System.Text.Json.JsonException)
            {
                // Keep the HTTP error text
            }
        }

        return new JsonRpcError { Id = request.Id, Error = new JsonRpcErrorDetail { Code = errorCode, Message = errorMessage } };
    }

    private static string Unreachable(Uri endpoint, Exception e)
    {
        return $"Could not reach Smithbox at {endpoint} ({e.Message}). Start Smithbox, open a project, and turn on " +
               "Settings > System > MCP Server > Enable MCP Server (the port must match).";
    }
}
