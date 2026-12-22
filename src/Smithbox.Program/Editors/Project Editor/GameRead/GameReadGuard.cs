#nullable enable
using Andre.Formats.GameRead;
using Andre.IO.VFS;
using StudioCore.Logger;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;

namespace StudioCore.Application;

/// <summary>
/// Thrown by a write the game file check stopped. The editors treat it as any failed write, so what was being saved
/// stays unsaved.
/// </summary>
public sealed class GameReadHeldException(string message) : IOException(message);

/// <param name="File">Name inside the saved file; empty for the saved file itself</param>
/// <param name="Count">How often the rule was broken. At most <see cref="GameReadReport.MaxPerRule"/> are listed.</param>
public sealed record GameReadFinding(string Path, string File, GameReadIssue Issue, int Count);

/// <summary>
/// The last check of one saved file
/// </summary>
/// <param name="HeldFiles">What the save was about to write, if the check stopped it; empty if the file was written</param>
public sealed record GameReadSave(string Path, List<GameReadFinding> Findings, IReadOnlyList<(string Path, byte[] Data)> HeldFiles)
{
    public bool IsHeld => HeldFiles.Count > 0;
}

/// <summary>
/// Checks every file a project saves against how the game reads it (<see cref="GameReadChecker"/>), whichever editor
/// saves it. A file the game can't load is held back until the user decides; anything less is saved and reported.
/// Writes come from the save workers too, so everything here is thread-safe.
/// </summary>
public sealed class GameReadGuard
{
    private readonly VirtualFileSystem _projectFs;
    private readonly GameReadProfile _game;

    private readonly object _lock = new();
    private readonly Dictionary<string, GameReadSave> _saves = new(StringComparer.OrdinalIgnoreCase);

    // Files the user chose to save anyway, for as long as the project is loaded
    private readonly HashSet<string> _allowed = new(StringComparer.OrdinalIgnoreCase);

    // Problems already shown for each file, so an automatic save repeating them every few minutes opens nothing
    private readonly Dictionary<string, HashSet<(string, string, string)>> _seen = new(StringComparer.OrdinalIgnoreCase);

    // Follows the save onto its worker thread
    private static readonly AsyncLocal<bool> Automatic = new();

    // Logged on the main thread
    private readonly ConcurrentQueue<Action> _log = new();

    private int _version;
    private bool _wantsAttention;

    public GameReadGuard(VirtualFileSystem projectFs, GameReadProfile game)
    {
        _game = game;
        _projectFs = projectFs;
        projectFs.BeforeWrite = BeforeWrite;
    }

    /// <summary>Marks the saves started until this is disposed as automatic: they only open the window for new problems</summary>
    public static IDisposable AutomaticSave() => new AutomaticScope();

    private sealed class AutomaticScope : IDisposable
    {
        private readonly bool _before = Automatic.Value;

        public AutomaticScope() => Automatic.Value = true;
        public void Dispose() => Automatic.Value = _before;
    }

    /// <summary>Changes when the results do</summary>
    public int Version
    {
        get { lock (_lock) return _version; }
    }

    public List<GameReadSave> GetSaves()
    {
        lock (_lock)
            return _saves.Values.OrderByDescending(s => s.IsHeld).ThenBy(s => s.Path, StringComparer.OrdinalIgnoreCase).ToList();
    }

    /// <summary>True once after a check found something new the user should see</summary>
    public bool TakeAttention()
    {
        lock (_lock)
        {
            var wants = _wantsAttention;
            _wantsAttention = false;
            return wants;
        }
    }

    public void FlushLog()
    {
        while (_log.TryDequeue(out var write))
            write();
    }

    /// <summary>Writes the held files as they were when the save was stopped. Main thread.</summary>
    /// <returns>Whether all of them were written</returns>
    public bool SaveHeld()
    {
        var done = true;

        foreach (var save in GetSaves().Where(s => s.IsHeld))
        {
            lock (_lock)
                _allowed.Add(save.Path);

            try
            {
                foreach (var (path, _) in save.HeldFiles)
                {
                    if (CFG.Current.Project.Project_Enable_Backup_Saves && _projectFs.FileExists(path))
                        _projectFs.Copy(path, path + ".prev");
                }

                // The check runs again, and lists the file as written
                if (save.HeldFiles.Count == 2)
                    _projectFs.WritePair(save.HeldFiles[0].Path, save.HeldFiles[0].Data, save.HeldFiles[1].Path, save.HeldFiles[1].Data);
                else
                    _projectFs.WriteFile(save.HeldFiles[0].Path, save.HeldFiles[0].Data);
            }
            catch (Exception e)
            {
                done = false;
                Smithbox.LogError(this, LOC.Get("PROJECT_GameRead_Log_Save_Failed", save.Path), LogPriority.High, e);
            }
        }

        return done;
    }

    /// <summary>Forgets the held files. What was being saved is still unsaved in its editor.</summary>
    public void DropHeld()
    {
        lock (_lock)
        {
            foreach (var path in _saves.Values.Where(s => s.IsHeld).Select(s => s.Path).ToList())
                _saves.Remove(path);
            _version++;
        }
    }

    private void BeforeWrite(IReadOnlyList<(string Path, byte[] Data)> files)
    {
        // Crash recovery saves whatever there is, to a folder of its own
        if (!CFG.Current.Project.Project_Check_Files_On_Save || CrashRecovery.Active)
            return;

        var written = files.Select(f => (Path: TargetPath(f.Path), f.Data)).ToList();
        var path = written[0].Path;

        // Backups are written outside the project by their full path
        if (Path.IsPathRooted(path))
            return;

        List<GameReadFinding> findings;

        try
        {
            findings = GameReadChecker.Check(_game, path, written[0].Data, written.Count > 1 ? written[1].Data : (ReadOnlyMemory<byte>?)null)
                .SelectMany(r => r.Report.Issues.Select(i => new GameReadFinding(path, r.File, i, r.Report.Counts[i.Rule])))
                .OrderByDescending(f => f.Issue.Severity)
                .ToList();
        }
        catch (Exception e)
        {
            // The check itself failed, which must never cost the user their save
            _log.Enqueue(() => Smithbox.LogWarning(this, LOC.Get("PROJECT_GameRead_Log_Check_Failed", path), LogPriority.Low, e));
            return;
        }

        bool held;

        lock (_lock)
        {
            held = !_allowed.Contains(path) && findings.Any(f => f.Issue.Severity == GameReadSeverity.Fatal);

            if (findings.Count == 0)
                _saves.Remove(path);
            else
                _saves[path] = new GameReadSave(path, findings, held ? written : []);

            _version++;

            var seen = _seen.GetValueOrDefault(path);
            var isNew = held && !Automatic.Value
                || findings.Any(f => f.Issue.Severity != GameReadSeverity.Notice && seen?.Contains(Describe(f)) != true);

            // Only what the file has now: a problem that was fixed and comes back is new again
            _seen[path] = findings.Select(Describe).ToHashSet();
            _wantsAttention |= isNew;

            LogFindings(path, findings, isNew ? LogPriority.High : LogPriority.Low);
        }

        if (held)
            throw new GameReadHeldException(LOC.Get("PROJECT_GameRead_Held", path, findings[0].Issue.Message));
    }

    private static (string, string, string) Describe(GameReadFinding f) => (f.File, f.Issue.Rule, f.Issue.Message);

    private void LogFindings(string path, List<GameReadFinding> findings, LogPriority priority)
    {
        if (findings.Count == 0)
            return;

        var fatal = findings.Count(f => f.Issue.Severity == GameReadSeverity.Fatal);
        var wrong = findings.Count(f => f.Issue.Severity == GameReadSeverity.Wrong);
        var message = LOC.Get("PROJECT_GameRead_Log_Found", path, fatal, wrong, findings.Count - fatal - wrong);

        _log.Enqueue(() =>
        {
            if (fatal + wrong > 0)
                Smithbox.LogWarning(this, message, priority);
            else
                Smithbox.Log(this, message);
        });
    }

    /// <summary>The path the bytes end up at: most saves write a .temp file first, then move it into place</summary>
    private static string TargetPath(string path)
    {
        if (path.EndsWith(".temp", StringComparison.OrdinalIgnoreCase))
            path = path[..^".temp".Length];

        var relative = path.Replace('\\', '/').TrimStart('/');
        return relative;
    }
}
