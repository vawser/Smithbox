using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.ModelEditor;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// The headless MCP capture mode (MCP Analysis.md §11.4, V9; decision D3):
/// <c>Smithbox.exe --mcp-capture &lt;GAME&gt; --game-data &lt;game_data.txt&gt; [--mcp-port &lt;port&gt;]
/// [--mcp-root &lt;dir&gt;] [--mcp-idle-minutes &lt;n&gt;] [--mcp-allow-file-access]</c>.
/// <para>
/// Opens a temporary project on the game's vanilla data (in &lt;root&gt;/.projects/&lt;GAME&gt;, never added to the
/// project list), starts the MCP server on its own port (22731 by default) with edits on and saving off, keeps the
/// full frame rate while unfocused, writes no settings, and closes on the <c>shutdown</c> tool or after an idle
/// time with no tool calls (30 minutes by default). Nothing here touches the user's projects or settings: the
/// settings are read as usual, but MCP's own (server, port, edits, saving, file access) are overridden for the run.
/// Progress goes to &lt;root&gt;/mcp-capture.log; the root defaults to %TEMP%/Smithbox MCP Capture.
/// </para>
/// </summary>
public static class McpCaptureMode
{
    private enum Stage { Starting, Loading, Ready, ShuttingDown, Done }

    private const int StartupFrames = 60;
    private static readonly TimeSpan LoadTimeout = TimeSpan.FromMinutes(10);

    private static string Game;
    private static string GameDataPath;
    private static string Root;
    private static StreamWriter Log;
    private static TimeSpan IdleTimeout = TimeSpan.FromMinutes(30);

    private static Stage CurrentStage = Stage.Starting;
    private static int Frames;
    private static readonly Stopwatch StageTime = new();
    private static ProjectEntry Project;
    private static Task<bool> LoadTask;

    // Ticks of the last tool call, set on the server's threads
    private static long _lastActivity = DateTime.UtcNow.Ticks;
    private static volatile bool _shutdownRequested;

    /// <summary>Whether Smithbox was started in the headless capture mode</summary>
    public static bool Active { get; private set; }

    /// <summary>The server's port in this mode</summary>
    public static int Port { get; private set; } = 22731;

    /// <summary>Whether saveTo may write files (--mcp-allow-file-access)</summary>
    public static bool AllowFileAccess { get; private set; }

    /// <summary>The temporary project's state, for get_status</summary>
    public static string State => CurrentStage.ToString();

    /// <summary>Reads the command line. Called before Smithbox starts.</summary>
    public static void Configure(string[] args)
    {
        Game = Value(args, "--mcp-capture");
        if (string.IsNullOrWhiteSpace(Game))
            return;

        Game = Game.Replace('-', '_').ToUpperInvariant();

        Root = Path.GetFullPath(Value(args, "--mcp-root") ?? Path.Join(Path.GetTempPath(), "Smithbox MCP Capture"));
        GameDataPath = Value(args, "--game-data");

        if (int.TryParse(Value(args, "--mcp-port"), out var port) && port is > 0 and < 65536)
            Port = port;

        if (double.TryParse(Value(args, "--mcp-idle-minutes"), out var minutes) && minutes > 0)
            IdleTimeout = TimeSpan.FromMinutes(minutes);

        AllowFileAccess = Array.Exists(args, a => a.Equals("--mcp-allow-file-access", StringComparison.OrdinalIgnoreCase));

        Directory.CreateDirectory(Root);
        Log = new StreamWriter(Path.Join(Root, "mcp-capture.log"), append: false) { AutoFlush = true };
        Active = true;

        Write($"MCP capture mode: {Game}, port {Port}, game data from {GameDataPath ?? "(none given)"}, " +
              $"idle timeout {IdleTimeout.TotalMinutes} min, file access {(AllowFileAccess ? "on" : "off")}");
    }

    /// <summary>Notes a tool call, which keeps the idle timeout off. Any thread.</summary>
    public static void NoteActivity() => Interlocked.Exchange(ref _lastActivity, DateTime.UtcNow.Ticks);

    /// <summary>Asks for Smithbox to close at the next frame. Any thread.</summary>
    public static void RequestShutdown() => _shutdownRequested = true;

    /// <summary>Advances the mode. Called every frame by the project orchestrator.</summary>
    public static void Update()
    {
        if (!Active || CurrentStage == Stage.Done)
            return;

        try
        {
            if (CurrentStage != Stage.ShuttingDown)
            {
                if (_shutdownRequested)
                {
                    Write("Shutdown requested");
                    CurrentStage = Stage.ShuttingDown;
                }
                else if (DateTime.UtcNow - new DateTime(Interlocked.Read(ref _lastActivity), DateTimeKind.Utc) > IdleTimeout)
                {
                    Write($"No tool call for {IdleTimeout.TotalMinutes} minutes: closing");
                    CurrentStage = Stage.ShuttingDown;
                }
            }

            switch (CurrentStage)
            {
                case Stage.Starting: UpdateStarting(); break;
                case Stage.Loading: UpdateLoading(); break;
                case Stage.ShuttingDown: UpdateShuttingDown(); break;
            }
        }
        catch (Exception e)
        {
            Write($"Failed: {e}");
            CurrentStage = Stage.ShuttingDown;
        }
    }

    private static void UpdateStarting()
    {
        if (++Frames < StartupFrames)
            return;

        if (!TryCreateProject(out var reason))
        {
            Write($"{Game}: {reason}. The server stays up without a project until shutdown.");
            CurrentStage = Stage.Ready;
            return;
        }

        Write($"{Game}: loading {Project.Descriptor.DataPath}");
        LoadTask = Smithbox.Orchestrator.StartupTemporaryProject(Project);
        CurrentStage = Stage.Loading;
        StageTime.Restart();
    }

    private static bool TryCreateProject(out string reason)
    {
        reason = null;

        if (!Enum.TryParse<ProjectType>(Game, out var type))
        {
            reason = "unknown game";
            return false;
        }

        var dataPath = ReadGameDataPath();
        if (dataPath == null)
        {
            reason = $"no path for it in {GameDataPath ?? "(no --game-data given)"}";
            return false;
        }

        dataPath = RenderSnapshotAutomation.ResolveDataRoot(dataPath);

        if (!Directory.Exists(dataPath))
        {
            reason = $"the data folder {dataPath} doesn't exist";
            return false;
        }

        // An empty project folder of its own, so the project shows the game's data and nothing a mod changed
        var projectPath = Path.Join(Root, ".projects", Game);
        Directory.CreateDirectory(projectPath);

        var descriptor = new ProjectDescriptor
        {
            ProjectGUID = Guid.NewGuid(),
            ProjectName = $"MCP Capture {Game}",
            ProjectPath = projectPath,
            DataPath = dataPath,
            ProjectType = type
        };
        descriptor.EnableAllEditors();

        Project = new ProjectEntry { Descriptor = descriptor };
        return true;
    }

    private static string ReadGameDataPath()
    {
        if (GameDataPath == null || !File.Exists(GameDataPath))
            return null;

        foreach (var line in File.ReadAllLines(GameDataPath))
        {
            var parts = line.Split(':', 2);

            if (parts.Length == 2 && parts[0].Trim().Equals(Game, StringComparison.OrdinalIgnoreCase))
                return parts[1].Trim().Trim('"').Trim();
        }

        return null;
    }

    private static void UpdateLoading()
    {
        if (StageTime.Elapsed > LoadTimeout)
        {
            Write($"{Game}: the project load timed out");
            CurrentStage = Stage.Ready;
            return;
        }

        if (!LoadTask.IsCompleted)
            return;

        if (LoadTask.IsFaulted || !LoadTask.Result)
        {
            Write($"{Game}: the project failed to load (see get_recent_logs)");
            CurrentStage = Stage.Ready;
            return;
        }

        if (!Project.Initialized)
            return;

        Write($"{Game}: ready in {StageTime.Elapsed:mm\\:ss}");
        CurrentStage = Stage.Ready;
    }

    private static void UpdateShuttingDown()
    {
        if (Project != null && (Project.Initialized || Project.IsInitializing))
        {
            // A load still running is left to finish first, as disposing it midway would race its tasks
            if (LoadTask != null && !LoadTask.IsCompleted)
                return;

            Smithbox.Orchestrator.UnloadProject(Project);
        }

        Project = null;
        CurrentStage = Stage.Done;

        Write("Done");
        Log?.Dispose();
        Log = null;

        // Edits are never saved in this mode, so there is nothing to ask about
        Smithbox.Instance._context.Window.Close();
    }

    private static string Value(string[] args, string name)
    {
        var index = Array.FindIndex(args, a => a.Equals(name, StringComparison.OrdinalIgnoreCase));
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static void Write(string line)
    {
        try
        {
            Log?.WriteLine($"{DateTime.Now:HH:mm:ss} {line}");
        }
        catch (ObjectDisposedException)
        {
        }
    }
}

/// <summary>
/// Tools offered only in the headless capture mode
/// </summary>
[McpServerToolType]
public static class McpCaptureModeTools
{
    [McpServerTool(Name = "shutdown", Title = "Close Smithbox (capture mode)", Destructive = true, OpenWorld = false)]
    [Description("Closes this headless Smithbox (started with --mcp-capture): unloads its temporary project, discarding " +
                 "any edits (nothing is ever saved in this mode), and exits.")]
    public static Task<string> Shutdown(CancellationToken cancellationToken = default)
    {
        McpCaptureMode.RequestShutdown();
        return Task.FromResult(ToJson(new { closing = true }));
    }
}
