using Hexa.NET.ImGui;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Application;

/// <summary>
/// imgui.ini, read and written here rather than by ImGui, so the layout follows the UI scale (UI Flexibility
/// Plan.md §1, item 4; UI.md §3). The file starts with the scale it was saved at; opened at another scale, window,
/// dock node and table column sizes are scaled to match, so a layout saved at 100% isn't half-size at 200%.
/// Positions are left as they are (a floating window scaled out would land off screen). A file without the line
/// (from before this, or ImGui's own) is read as it is.
/// </summary>
public static partial class LayoutIni
{
    private const string ScalePrefix = "; Smithbox UIScale=";

    private static string _path;
    private static bool _enabled;

    /// <summary>
    /// Call once the ImGui context exists and the DPI is known, before the first frame: takes the file over from
    /// ImGui and reads it at the current scale.
    /// </summary>
    public static unsafe void Setup()
    {
        var io = ImGui.GetIO();

        // The same file ImGui used (relative to the working directory), so existing layouts are kept
        _path = Path.GetFullPath("imgui.ini");
        io.IniFilename = null;
        _enabled = true;

        try
        {
            if (!File.Exists(_path))
                return;

            var text = File.ReadAllText(_path);
            var scaled = Rescale(text, DPI.UIScale());
            ImGui.LoadIniSettingsFromMemory(scaled);
        }
        catch (Exception e)
        {
            // A layout that can't be read is started again from each editor's default
            Smithbox.LogError(typeof(LayoutIni), LOC.Get("INTERFACE_Layout_Load_Failed", _path), e);
        }
    }

    /// <summary>Call once a frame: writes the file when ImGui has layout changes to save</summary>
    public static void Update()
    {
        if (!_enabled)
            return;

        var io = ImGui.GetIO();
        if (!io.WantSaveIniSettings)
            return;

        io.WantSaveIniSettings = false;
        Save();
    }

    /// <summary>Writes the file now (on exit)</summary>
    public static void Save()
    {
        if (!_enabled)
            return;

        try
        {
            var settings = ImGui.SaveIniSettingsToMemoryS();
            var scale = DPI.UIScale().ToString("0.####", CultureInfo.InvariantCulture);
            File.WriteAllText(_path, $"{ScalePrefix}{scale}\n{settings}");
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(LayoutIni), LOC.Get("INTERFACE_Layout_Save_Failed", _path), e);
        }
    }

    /// <summary>The file's text with its sizes scaled from the scale it was saved at to <paramref name="scale"/></summary>
    public static string Rescale(string text, float scale)
    {
        var firstLineEnd = text.IndexOf('\n');
        var firstLine = (firstLineEnd < 0 ? text : text[..firstLineEnd]).TrimEnd('\r');

        if (!firstLine.StartsWith(ScalePrefix, StringComparison.Ordinal)
            || !float.TryParse(firstLine[ScalePrefix.Length..], NumberStyles.Float, CultureInfo.InvariantCulture, out var saved)
            || !(saved > 0) || scale <= 0)
            return text;

        var factor = scale / saved;
        if (MathF.Abs(factor - 1) < 0.01f)
            return text;

        var result = new StringBuilder(text.Length);
        foreach (var rawLine in text.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');

            // Size=w,h (windows, dock nodes), SizeRef=w,h (dock nodes), Width=n (table columns)
            line = SizePair().Replace(line, m => $"{m.Groups[1].Value}={Scale(m.Groups[2].Value, factor)},{Scale(m.Groups[3].Value, factor)}");
            line = Width().Replace(line, m => $"{m.Groups[1].Value}={Scale(m.Groups[2].Value, factor)}");

            result.Append(line).Append('\n');
        }

        return result.ToString();
    }

    private static string Scale(string value, float factor) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n)
            ? Math.Max(1, (int)MathF.Round(n * factor)).ToString(CultureInfo.InvariantCulture)
            : value;

    [GeneratedRegex(@"\b(Size|SizeRef)=(-?\d+),(-?\d+)")]
    private static partial Regex SizePair();

    // A table column's width (weights, "Weight=0.5000", are left as they are)
    [GeneratedRegex(@"\b(Width)=(\d+)\b")]
    private static partial Regex Width();
}
