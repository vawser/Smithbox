using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.FileBrowser;
using StudioCore.Utilities;
using System.Collections.Generic;
using System.IO;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace StudioCore.Editors.Common;

/// <summary>
///     An exception thrown while an editor's window was drawn. The editor shows <see cref="DrawPanel"/> in place of
///     its contents until Retry, so one editor's error doesn't close the program (Crash Hardening Plan.md P3).
/// </summary>
public sealed class EditorFault
{
    public Exception Exception;

    /// <summary>The crash log written for it, or null if none could be written</summary>
    public string CrashLogPath;
}

/// <summary>
///     The editors that hit an error while being drawn, and the ImGui recovery used by <see cref="EditorStub"/>.
/// </summary>
public static class EditorFaults
{
    // Keyed by the editor itself, so a fault is dropped with its project rather than shown in the next one
    private static readonly ConditionalWeakTable<EditorScreen, EditorFault> Faults = new();

    public static EditorFault Get(EditorScreen screen)
    {
        return screen != null && Faults.TryGetValue(screen, out var fault) ? fault : null;
    }

    public static bool IsFaulted(EditorScreen screen) => Get(screen) != null;

    /// <summary>
    ///     Ends what the editor left open (windows, child windows, popups, style pushes, tables, ID stack...) back to
    ///     <paramref name="state"/>, which was stored before its window began. ImGui reports each item it closes as a
    ///     user error; asserts are turned off for the call, so that report is only a log line.
    /// </summary>
    public static void Recover(ref ImGuiErrorRecoveryState state)
    {
        var io = ImGui.GetIO();

        var recovery = io.ConfigErrorRecovery;
        var assert = io.ConfigErrorRecoveryEnableAssert;
        var tooltip = io.ConfigErrorRecoveryEnableTooltip;

        io.ConfigErrorRecovery = true;
        io.ConfigErrorRecoveryEnableAssert = false;
        io.ConfigErrorRecoveryEnableTooltip = false;

        try
        {
            ImGuiP.ErrorRecoveryTryToRecoverState(ref state);
        }
        finally
        {
            io.ConfigErrorRecovery = recovery;
            io.ConfigErrorRecoveryEnableAssert = assert;
            io.ConfigErrorRecoveryEnableTooltip = tooltip;
        }
    }

    /// <summary>Marks the editor as stopped: logs the error and writes a crash log for it</summary>
    public static void Record(EditorEntry entry, EditorScreen screen, Exception exception)
    {
        var editorName = LOC.Get(entry.LabelKey);

        var lines = new List<string>
        {
            $"Smithbox - Version {Smithbox.Instance?._version}\n",
            $"Editor error, recovered without closing: {editorName}\n",
            exception.ToString()
        };

        var fault = new EditorFault
        {
            Exception = exception,
            CrashLogPath = CrashLogFile.Write(lines)
        };

        Faults.AddOrUpdate(screen, fault);

        Smithbox.LogError(typeof(EditorFaults), LOC.Get("EDITOR_Fault_Log", editorName, fault.CrashLogPath ?? "-"), exception);
    }

    // Errors already reported by Guard, so one that repeats every frame is logged (and crash-logged) once
    private static readonly HashSet<string> GuardedErrorsSeen = new();

    /// <summary>
    ///     Draws a screen that isn't drawn through <see cref="EditorStub"/> (the Project Editor, the Settings
    ///     Editor), so an exception in its drawing or its click handlers is logged with a crash log and ImGui is
    ///     recovered, instead of closing the program. There is no error panel: the screen is simply drawn again on
    ///     the next frame. The same error is only reported once per session.
    /// </summary>
    public static void Guard(string screenName, Action draw)
    {
        var recovery = new ImGuiErrorRecoveryState();
        ImGuiP.ErrorRecoveryStoreState(ref recovery);

        try
        {
            draw();
        }
        catch (Exception exception)
        {
            Recover(ref recovery);

            var key = $"{screenName}|{exception.GetType().FullName}|{exception.Message}|{exception.TargetSite}";

            if (!GuardedErrorsSeen.Add(key))
                return;

            var crashLog = CrashLogFile.Write(new List<string>
            {
                $"Smithbox - Version {Smithbox.Instance?._version}\n",
                $"Editor error, recovered without closing: {screenName}\n",
                exception.ToString()
            });

            Smithbox.LogError(typeof(EditorFaults), LOC.Get("EDITOR_Fault_Log_Recovered", screenName, crashLog ?? "-"), exception);
        }
    }

    // Errors already reported by LogOnce
    private static readonly HashSet<string> LoggedOnce = new();

    /// <summary>
    ///     Logs an error caught inside per-frame drawing once per session, so a catch in a list drawn every frame
    ///     says what went wrong without filling the log. Call on the main thread.
    /// </summary>
    public static void LogOnce(Type owner, string message, Exception exception)
    {
        var key = $"{owner?.FullName}|{exception?.GetType().FullName}|{exception?.Message}|{exception?.TargetSite}";

        if (LoggedOnce.Add(key))
            Smithbox.LogError(owner ?? typeof(EditorFaults), message, exception);
    }

    /// <summary>Lets the editor draw again. If the error happens again, it is stopped again.</summary>
    public static void Clear(EditorScreen screen)
    {
        if (screen != null)
            Faults.Remove(screen);
    }

    /// <summary>Drawn inside the editor's window in place of its contents</summary>
    public static void DrawPanel(EditorEntry entry, EditorScreen screen, EditorFault fault)
    {
        GUI.EmptyState(LOC.Get("EDITOR_Fault_Title", LOC.Get(entry.LabelKey)), LOC.Get("EDITOR_Fault_Body"));

        ImGui.Indent(12f * DPI.UIScale());

        GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, fault.Exception.Message);

        ImGui.Dummy(new Vector2(0, 4f * DPI.UIScale()));

        GUI.WrappedText(fault.CrashLogPath != null
            ? LOC.Get("EDITOR_Fault_Crash_Log", fault.CrashLogPath)
            : LOC.Get("EDITOR_Fault_No_Crash_Log"));

        ImGui.Dummy(new Vector2(0, 8f * DPI.UIScale()));

        var width = 220f * DPI.UIScale();

        if (ImGui.Button($"{LOC.Get("EDITOR_Fault_Retry")}##editorFaultRetry", new Vector2(width, 0)))
        {
            Clear(screen);
        }
        GUI.Tooltip(LOC.Get("EDITOR_Fault_Retry_TT"));

        if (ImGui.Button($"{LOC.Get("EDITOR_Fault_Copy")}##editorFaultCopy", new Vector2(width, 0)))
        {
            GUI.CopyToClipboard(fault.Exception.ToString());
        }
        GUI.Tooltip(LOC.Get("EDITOR_Fault_Copy_TT"));

        if (fault.CrashLogPath != null)
        {
            if (ImGui.Button($"{LOC.Get("EDITOR_Fault_Open_Folder")}##editorFaultOpenFolder", new Vector2(width, 0)))
            {
                FileBrowserScreen.OpenInExplorer(Path.GetDirectoryName(fault.CrashLogPath));
            }
            GUI.Tooltip(LOC.Get("EDITOR_Fault_Open_Folder_TT"));
        }

        ImGui.Unindent(12f * DPI.UIScale());
    }
}
