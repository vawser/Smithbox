#nullable enable
using StudioCore.Interface;
using StudioCore.Keybinds;
using System;
using System.Collections.Generic;
using System.IO;

namespace StudioCore.Application;

/// <summary>
/// Reading and writing of the user's configuration files (Configuration.json, Interface.json, the bindings), so a
/// file that can't be read or written doesn't stop Smithbox from starting or closing, and doesn't lose the user's
/// settings.
/// </summary>
public static class ConfigFiles
{
    // Files that couldn't be read and couldn't be backed up either. Saving over them would lose what's in them, so
    // they're left alone for the rest of the session.
    private static readonly HashSet<string> ProtectedFiles = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object Lock = new();

    /// <summary>
    /// Writes the file, through a temporary file so that a crash or a full disk during the write can't leave it
    /// half-written. Throws on failure. A file protected by <see cref="KeepUnreadable"/> is skipped.
    /// </summary>
    public static void Write(string file, string content) => WriteThroughTemp(file, temp => File.WriteAllText(temp, content));

    /// <summary><see cref="Write(string, string)"/> for binary content.</summary>
    public static void WriteBytes(string file, byte[] content) => WriteThroughTemp(file, temp => File.WriteAllBytes(temp, content));

    /// <summary><see cref="Write(string, string)"/> for lines, as <see cref="File.WriteAllLines(string, IEnumerable{string})"/>.</summary>
    public static void WriteLines(string file, IEnumerable<string> lines) => WriteThroughTemp(file, temp => File.WriteAllLines(temp, lines));

    private static void WriteThroughTemp(string file, Action<string> writeTemp)
    {
        lock (Lock)
        {
            if (ProtectedFiles.Contains(file))
                return;
        }

        var dir = Path.GetDirectoryName(file);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var temp = file + ".tmp";
        try
        {
            writeTemp(temp);
            File.Move(temp, file, true);
        }
        catch
        {
            try { File.Delete(temp); } catch { }
            throw;
        }
    }

    /// <summary>
    /// <see cref="Write"/>, logging a warning instead of throwing. For saves made while Smithbox runs, starts or
    /// closes, which mustn't crash it.
    /// </summary>
    public static bool TryWrite(string file, string content, Type owner)
    {
        try
        {
            Write(file, content);
            return true;
        }
        catch (Exception e)
        {
            Smithbox.LogWarning(owner, LOC.Get("SYS_Config_Save_Failed", file), e);
            return false;
        }
    }

    ///------------------------------------------------------------
    /// Save on change
    ///------------------------------------------------------------
    // The settings are fields that the UI changes through refs, so there is no setter to save from. Instead each
    // owner keeps its file's content as last written, and the file is written again when the current content differs.
    private static float _timeSinceChangeCheck;

    /// <summary>How often, in seconds, <see cref="SaveChanged"/> compares the settings with the saved files</summary>
    public const float ChangeCheckInterval = 1.0f;

    /// <summary>
    /// Called every frame. Saves Configuration.json, Interface.json and the bindings when they have changed since
    /// they were last saved, checking once every <see cref="ChangeCheckInterval"/> seconds. Pass
    /// <paramref name="editInProgress"/> while a widget is being used (a slider dragged, a field typed in), so the
    /// files are written once the edit ends, not on every step of it.
    /// </summary>
    public static void SaveChanged(float deltaseconds, bool editInProgress)
    {
        // The headless MCP capture mode writes no settings
        if (StudioCore.Utilities.MCP.McpCaptureMode.Active)
            return;

        _timeSinceChangeCheck += deltaseconds;

        if (_timeSinceChangeCheck < ChangeCheckInterval || editInProgress)
            return;

        _timeSinceChangeCheck = 0;

        CFG.SaveIfChanged();
        UI.SaveIfChanged();
        InputManager.SaveBindingsIfChanged();
    }

    /// <summary>
    /// Writes the file with <see cref="TryWrite"/> if <paramref name="serialize"/> gives something other than
    /// <paramref name="lastSaved"/>, which is then updated. It's updated even when the write fails, so a file that
    /// can't be written isn't retried (and warned about) every check, only after the next change.
    /// </summary>
    public static void WriteIfChanged(string file, Func<string> serialize, ref string? lastSaved, Type owner)
    {
        string content;
        try
        {
            content = serialize();
        }
        catch (Exception)
        {
            // A list being changed by a background task while it's read: the next check picks the change up
            return;
        }

        if (content == lastSaved)
            return;

        lastSaved = content;
        TryWrite(file, content, owner);
    }

    /// <summary>
    /// Called when a configuration file couldn't be read, before the defaults replace it. Keeps a copy of it as
    /// <c>.bak</c>; if that can't be made either (the file may be locked), the file is protected from being saved over
    /// for the rest of the session.
    /// </summary>
    public static void KeepUnreadable(string file, Type owner)
    {
        var backup = file + ".bak";

        try
        {
            File.Copy(file, backup, true);
            Smithbox.LogWarning(owner, LOC.Get("SYS_Config_Backed_Up", backup));
        }
        catch (Exception e)
        {
            lock (Lock)
            {
                ProtectedFiles.Add(file);
            }

            Smithbox.LogWarning(owner, LOC.Get("SYS_Config_Backup_Failed", file), e);
        }
    }
}
