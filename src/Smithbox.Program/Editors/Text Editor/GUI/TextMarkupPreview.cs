using Hexa.NET.ImGui;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.TextEditor;

/// <summary>
/// Read-only, word-wrapped rendering of FMG text with its markup made visible.
/// ImGui's multiline input can't wrap or colour text, so long lines scroll sideways
/// and tags read as plain text. This draws:
/// - tags (anything in &lt;...&gt;, e.g. &lt;font ...&gt;, &lt;?keyicon@31?&gt;) in the disabled-text colour,
/// - coloured text (the game's own markup, see TextMarkup) in its colour,
/// - everything else in the normal text colour, wrapped to the available width.
/// </summary>
public static class TextMarkupPreview
{
    private static readonly Regex TagPattern = new(@"<[^<>]*>", RegexOptions.Compiled);

    private static readonly Regex FontClosePattern = new(@"^<\s*/\s*font\s*>$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly record struct Segment(string Text, Vector4 Color);

    // The text rarely changes between frames, so keep the parsed segments of the last few texts
    private static readonly Dictionary<string, List<Segment>> Cache = new();
    private const int MaxCacheEntries = 32;

    /// <summary>
    /// Draws the preview. With <paramref name="showTags"/> off, the formatting tags are left out.
    /// </summary>
    public static void Display(string id, string text, TextMarkup markup, bool showTags = true)
    {
        text ??= "";

        ImGui.BeginChild($"##textPreview_{id}", new Vector2(-1, 0),
            ImGuiChildFlags.Borders | ImGuiChildFlags.AutoResizeY);

        if (text.Length == 0)
        {
            ImGui.TextDisabled(" ");
        }
        else
        {
            DrawWrapped(GetSegments(text, markup, showTags));
        }

        ImGui.EndChild();
    }

    private static readonly Regex FontOpenPattern = new(@"^<\s*font\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Dictionary<string, string> WarningCache = new();

    /// <summary>
    /// Markup problems in the text, one per line, or null if there are none: a &lt;font&gt; that is
    /// never closed, a &lt;/font&gt; with no &lt;font&gt; before it, and a '&lt;' with no closing '&gt;'.
    /// Unknown tags aren't flagged, as the tags in use vary between games.
    /// </summary>
    public static string GetWarnings(string text)
    {
        if (string.IsNullOrEmpty(text) || !text.Contains('<'))
            return null;

        if (WarningCache.TryGetValue(text, out var cached))
            return cached;

        if (WarningCache.Count >= MaxCacheEntries)
            WarningCache.Clear();

        var depth = 0;
        var strayCloses = 0;
        var tagCount = 0;

        foreach (Match tag in TagPattern.Matches(text))
        {
            tagCount++;

            if (FontOpenPattern.IsMatch(tag.Value))
            {
                depth++;
            }
            else if (FontClosePattern.IsMatch(tag.Value))
            {
                if (depth > 0)
                    depth--;
                else
                    strayCloses++;
            }
        }

        // Every complete tag holds exactly one '<'; any others never reach a '>'
        var unclosedTags = text.Count(c => c == '<') - tagCount;

        var warnings = new List<string>();

        if (depth > 0)
            warnings.Add(LOC.Get("TEXT_Markup_Warning_Unclosed_Font", depth));

        if (strayCloses > 0)
            warnings.Add(LOC.Get("TEXT_Markup_Warning_Stray_Font_Close", strayCloses));

        if (unclosedTags > 0)
            warnings.Add(LOC.Get("TEXT_Markup_Warning_Unclosed_Tag", unclosedTags));

        var result = warnings.Count > 0 ? string.Join("\n", warnings) : null;
        WarningCache[text] = result;

        return result;
    }

    private static List<Segment> GetSegments(string text, TextMarkup markup, bool showTags)
    {
        // Colours are part of the cached result, so a theme change would need a clear;
        // keying on the current text colour handles that.
        var textColor = ImGui.GetStyle().Colors[(int)ImGuiCol.Text];
        var key = $"{textColor}|{markup?.GetHashCode()}|{showTags}|{text}";

        if (Cache.TryGetValue(key, out var cached))
            return cached;

        if (Cache.Count >= MaxCacheEntries)
            Cache.Clear();

        var segments = Parse(text, markup, showTags, textColor, ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled]);
        Cache[key] = segments;

        return segments;
    }

    private static List<Segment> Parse(string text, TextMarkup markup, bool showTags, Vector4 textColor, Vector4 tagColor)
    {
        var segments = new List<Segment>();

        void Add(int start, int end, Vector4 color)
        {
            if (end > start)
                segments.Add(new Segment(text.Substring(start, end - start), color));
        }

        if (markup == null)
        {
            AddRun(0, text.Length, textColor);
            return segments;
        }

        var position = 0;

        foreach (var run in markup.GetStyles(text))
        {
            // The formatting tags before it, dimmed
            if (showTags)
                Add(position, run.Start, tagColor);

            AddRun(run.Start, run.End, run.Color is { } rgb ? ToColor(rgb, textColor.W) : textColor);
            position = run.End;
        }

        if (showTags)
            Add(position, text.Length, tagColor);

        return segments;

        // Text between formatting tags. Any other tag in it (an image, a placeholder) is dimmed.
        void AddRun(int start, int end, Vector4 color)
        {
            for (var tag = TagPattern.Match(text, start, end - start); tag.Success; tag = tag.NextMatch())
            {
                Add(start, tag.Index, color);
                Add(tag.Index, tag.Index + tag.Length, tagColor);
                start = tag.Index + tag.Length;
            }

            Add(start, end, color);
        }
    }

    private static Vector4 ToColor(uint rgb, float alpha) =>
        new(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, alpha);

    /// <summary>
    /// Lay the segments out word by word, starting a new line when the next word doesn't fit.
    /// Each piece is drawn with its own colour and joined with SameLine(0, 0).
    /// Arabic-script lines are drawn from the right and shaped first, since ImGui itself does
    /// neither: see TextShaper.
    /// </summary>
    private static void DrawWrapped(List<Segment> segments)
    {
        var linePieces = new List<(string Text, Vector4 Color)>();

        foreach (var segment in segments)
        {
            var lines = segment.Text.Replace("\r\n", "\n").Split('\n');

            for (int l = 0; l < lines.Length; l++)
            {
                if (l > 0)
                {
                    DrawLine(linePieces);
                    linePieces.Clear();
                }

                // Split into words and the spaces between them, keeping both
                foreach (var piece in Regex.Split(lines[l], @"(\s+)"))
                {
                    if (piece.Length > 0)
                    {
                        linePieces.Add((piece, segment.Color));
                    }
                }
            }
        }

        DrawLine(linePieces);
    }

    private static void DrawLine(List<(string Text, Vector4 Color)> pieces)
    {
        var lineStartX = ImGui.GetCursorPosX();
        var maxWidth = Math.Max(1f, ImGui.GetContentRegionAvail().X);

        if (pieces.Count == 0)
        {
            // An empty line still needs its height
            ImGui.TextUnformatted(" ");
            return;
        }

        var isRtl = false;

        foreach (var (text, _) in pieces)
        {
            if (TextShaper.ContainsRtl(text))
            {
                isRtl = true;
                break;
            }
        }

        // A right-to-left line reads from the right edge: its pieces run backwards, and each one
        // is shaped into the joined presentation forms the font provides.
        var ordered = pieces;

        if (isRtl)
        {
            ordered = new List<(string, Vector4)>(pieces);
            ordered.Reverse();
        }

        var shownPieces = new List<(string Text, Vector4 Color)>(ordered.Count);
        var totalWidth = 0f;

        foreach (var (text, color) in ordered)
        {
            var shown = TextShaper.Shape(text);
            shownPieces.Add((shown, color));
            totalWidth += ImGui.CalcTextSize(shown).X;
        }

        // A line that fits is moved to the right edge, as the paragraph direction asks for
        if (isRtl && totalWidth <= maxWidth)
        {
            ImGui.SetCursorPosX(lineStartX + (maxWidth - totalWidth));
        }

        var availableWidth = Math.Max(1f, ImGui.GetContentRegionAvail().X);
        var lineWidth = 0f;
        var lineHasContent = false;

        foreach (var (text, color) in shownPieces)
        {
            var width = ImGui.CalcTextSize(text).X;

            // Wrap before a piece that doesn't fit (unless it starts the line)
            if (lineHasContent && lineWidth + width > availableWidth)
            {
                lineWidth = 0f;
                lineHasContent = false;

                // A space that caused the wrap isn't drawn at the start of the next line
                if (string.IsNullOrWhiteSpace(text))
                    continue;
            }

            if (lineHasContent)
                ImGui.SameLine(0f, 0f);

            // TextUnformatted, not TextColored: the latter treats the text as a printf
            // format, so a '%' in game text would be misread
            ImGui.PushStyleColor(ImGuiCol.Text, color);
            ImGui.TextUnformatted(text);
            ImGui.PopStyleColor();

            lineWidth += width;
            lineHasContent = true;
        }
    }
}
