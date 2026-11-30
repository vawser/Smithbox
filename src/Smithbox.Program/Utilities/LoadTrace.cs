using StudioCore.Application;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Utilities;

/// <summary>
/// The project load log: each load phase, each data loader's start and end, and the memory use, written straight to
/// disk. It covers a process that closes during project load without a crash log (out of memory, stack overflow or a
/// native crash, none of which reach the crash handler): each line is appended and the file closed at once, so
/// everything before the process died is kept.
/// The file is "project_load_log.txt" beside the executable (or in %LocalAppData%\Smithbox if that folder can't be
/// written, e.g. under Program Files), started fresh each session.
/// </summary>
public static class LoadTrace
{
    public const string FileName = "project_load_log.txt";

    private static readonly object _lock = new();
    private static string _path;
    private static bool _resolved;
    private static readonly Stopwatch _clock = Stopwatch.StartNew();

    private static Timer _memoryTimer;
    private static int _memoryUsers;

    /// <summary>Off by default: the System preference "Project Load Log"</summary>
    public static bool Enabled => CFG.Current?.Program?.Logger_Enable_Project_Load_Log == true;

    public static void Write(string message)
    {
        if (!Enabled)
            return;

        lock (_lock)
        {
            try
            {
                if (!_resolved)
                    Resolve();

                if (_path == null)
                    return;

                var line = $"[{_clock.Elapsed.TotalSeconds,8:F2}s] [T{Environment.CurrentManagedThreadId,3}] [{Memory()}] {message}{Environment.NewLine}";
                File.AppendAllText(_path, line);
            }
            catch
            {
                // Diagnostics only: never a reason for the load itself to fail
            }
        }
    }

    /// <summary>Runs a loader's setup, writing when it starts, ends or throws</summary>
    public static async Task<bool> Traced(string name, Func<Task<bool>> setup)
    {
        Write($"{name}: start");

        try
        {
            var result = await setup();
            Write($"{name}: done ({(result ? "ok" : "failed")})");
            return result;
        }
        catch (Exception e)
        {
            Write($"{name}: threw {e.GetType().Name}: {e.Message}");
            throw;
        }
    }

    /// <summary>Writes the memory use every second until the matching <see cref="StopMemorySampling"/></summary>
    public static void StartMemorySampling()
    {
        lock (_lock)
        {
            // Counted even when off, so a Stop after the preference is changed mid-load stays paired
            if (_memoryUsers++ == 0 && Enabled)
                _memoryTimer = new Timer(_ => Write("memory sample"), null, 1000, 1000);
        }
    }

    public static void StopMemorySampling()
    {
        lock (_lock)
        {
            if (_memoryUsers > 0 && --_memoryUsers == 0)
            {
                _memoryTimer?.Dispose();
                _memoryTimer = null;
            }
        }
    }

    private static string Memory()
    {
        var info = GC.GetGCMemoryInfo();
        using var process = Process.GetCurrentProcess();

        return $"managed {Mb(GC.GetTotalMemory(false))}, committed {Mb(info.TotalCommittedBytes)}, " +
               $"private {Mb(process.PrivateMemorySize64)}, working set {Mb(process.WorkingSet64)}";
    }

    private static string Mb(long bytes) => $"{bytes / (1024 * 1024)} MB";

    private static void Resolve()
    {
        _resolved = true;

        string[] folders =
        {
            // The executable's folder, rather than the working directory, which can still be the launching folder
            AppContext.BaseDirectory,
            Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Smithbox")
        };

        foreach (var folder in folders)
        {
            try
            {
                Directory.CreateDirectory(folder);
                var path = Path.Join(folder, FileName);

                var info = GC.GetGCMemoryInfo();
                var version = System.Reflection.Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? "unknown";
                File.WriteAllText(path,
                    $"Smithbox {version} project load log, {DateTime.Now:yyyy-MM-dd HH:mm:ss}{Environment.NewLine}" +
                    $"OS: {Environment.OSVersion}, 64-bit: {Environment.Is64BitProcess}, cores: {Environment.ProcessorCount}{Environment.NewLine}" +
                    $"Memory available to the process: {Mb(info.TotalAvailableMemoryBytes)}{Environment.NewLine}" +
                    $"Server GC: {System.Runtime.GCSettings.IsServerGC}{Environment.NewLine}");

                _path = path;
                return;
            }
            catch
            {
                // Try the next folder
            }
        }
    }
}
