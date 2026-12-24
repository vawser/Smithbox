using StudioCore.Application;
using StudioCore.Interface.CodeEditor;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.TextEditor;

public enum TextFormatKind
{
    Color,
    Size,
    Bold,
    Italic,
    Underline,
    Align
}

/// <summary>
/// The formatting markup a game's text supports, and the edits that apply it to a selection. Offsets are into the raw text.
///
/// What each game supports was read from its executable and from all of its vanilla text
/// (Claude/Documentation/Text Editor/7. Text markup by game.md):
/// - DS3, SDT, ER, AC6, NR: Scaleform HTML (font, b, i, u, p, ...). BB's text uses the same HTML img tags.
/// - DS1, DS1R: #c[AARRGGBB]text#c. DS2, DS2S: #c[RRGGBB]text#c. Colour only.
/// - DES, DB, DB_NT: only &lt;?name?&gt; placeholders are known, so there is nothing to apply.
/// </summary>
public sealed class TextMarkup : CodeDisplay
{
    private static readonly TextMarkup Html = new(true, false);
    private static readonly TextMarkup ColorCode = new(false, false);
    private static readonly TextMarkup ColorCodeAlpha = new(false, true);

    // <font ...>, <b>, <p ...>: only real formatting tags. Subtitles hold notes such as "<A shout>", which stay text.
    // Placeholders (<?name?>), <img> and <br> stand for something of their own, so they aren't formatting either.
    private static readonly Regex HtmlTags = new(
        @"<(?<close>/)?(?:(?<name>b|i|u)\s*|(?<name>font|p|textformat|span)(?:\s+[^<>\r\n]*=[^<>\r\n]*)?\s*)>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex CodeTags = new(
        @"#(?<name>c)(?:\[(?<hex>[0-9A-Fa-f]{8}|[0-9A-Fa-f]{6})\]|(?<close>)(?!\[))",
        RegexOptions.Compiled);

    // Anything in <...>: a selection never cuts one in half
    private static readonly Regex AnyTag = new(@"<[^<>\r\n]*>", RegexOptions.Compiled);

    private readonly bool IsHtml;
    private readonly bool WithAlpha;

    private TextMarkup(bool html, bool withAlpha)
    {
        IsHtml = html;
        WithAlpha = withAlpha;
    }

    /// <summary>
    /// The markup of a game's text, or null when it has none that is known.
    /// </summary>
    public static TextMarkup For(ProjectType type)
    {
        return type switch
        {
            ProjectType.DS1 or ProjectType.DS1R => ColorCodeAlpha,
            ProjectType.DS2 or ProjectType.DS2S => ColorCode,
            ProjectType.DS3 or ProjectType.BB or ProjectType.SDT or ProjectType.ER or ProjectType.AC6 or ProjectType.NR => Html,
            _ => null
        };
    }

    public bool Supports(TextFormatKind kind) => IsHtml || kind == TextFormatKind.Color;

    // ------------------------------------------------------------------
    // Reading
    // ------------------------------------------------------------------

    /// <summary>
    /// A formatting tag. Raw is its text as written, and Name is in lower case.
    /// </summary>
    public readonly record struct Tag(int Start, int End, bool Open, string Name, string Raw);

    public List<Tag> GetTags(string text)
    {
        var tags = new List<Tag>();

        foreach (Match m in (IsHtml ? HtmlTags : CodeTags).Matches(text))
        {
            tags.Add(new Tag(m.Index, m.Index + m.Length, !m.Groups["close"].Success, m.Groups["name"].Value.ToLowerInvariant(), m.Value));
        }

        return tags;
    }

    /// <summary>
    /// For each tag, the index of its other half, or -1.
    /// </summary>
    private static int[] Pair(List<Tag> tags)
    {
        var partner = new int[tags.Count];
        Array.Fill(partner, -1);
        var open = new List<int>();

        for (var i = 0; i < tags.Count; i++)
        {
            if (tags[i].Open)
            {
                open.Add(i);
                continue;
            }

            var at = open.FindLastIndex(o => tags[o].Name == tags[i].Name);

            if (at >= 0)
            {
                partner[i] = open[at];
                partner[open[at]] = i;
                open.RemoveAt(at);
            }
        }

        return partner;
    }

    /// <summary>
    /// The tags still open at a position, outermost first.
    /// </summary>
    private List<Tag> OpenAt(string text, int position)
    {
        var open = new List<Tag>();

        foreach (var tag in GetTags(text))
        {
            if (tag.End > position)
                break;

            if (tag.Open)
            {
                // A colour code doesn't nest: the next one takes over
                if (!IsHtml)
                    open.Clear();

                open.Add(tag);
            }
            else if (open.FindLastIndex(o => o.Name == tag.Name) is var at && at >= 0)
            {
                open.RemoveAt(at);
            }
        }

        return open;
    }

    /// <summary>
    /// The text between the formatting tags, as runs that each have one style (0xRRGGBB colour, or null for the default).
    /// </summary>
    public List<CodeStyleRun> GetStyles(string text)
    {
        var runs = new List<CodeStyleRun>();
        var open = new List<Tag>();
        var position = 0;

        void Add(int end)
        {
            if (end > position)
            {
                uint? color = null;

                for (var i = open.Count - 1; i >= 0 && color == null; i--)
                    color = ColorOf(open[i]);

                runs.Add(new CodeStyleRun(position, end, color, open.Any(t => t.Name == "b"), open.Any(t => t.Name == "i"),
                    open.Any(t => t.Name == "u")));
            }
        }

        foreach (var tag in GetTags(text))
        {
            Add(tag.Start);
            position = tag.End;

            if (tag.Open)
            {
                if (!IsHtml)
                    open.Clear();

                open.Add(tag);
            }
            else if (open.FindLastIndex(o => o.Name == tag.Name) is var at && at >= 0)
            {
                open.RemoveAt(at);
            }
        }

        Add(text.Length);

        return runs;
    }

    private uint? ColorOf(Tag tag)
    {
        var hex = IsHtml
            ? tag.Name == "font" ? GetAttribute(tag.Raw, "color")?.TrimStart('#') : null
            : CodeTags.Match(tag.Raw).Groups["hex"].Value;

        return hex is { Length: > 0 and <= 8 } &&
            uint.TryParse(hex, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value)
            ? value & 0xFFFFFF
            : null;
    }

    private static Regex AttributePattern(string name) =>
        new($@"\s+{name}\s*=\s*(?:""(?<v>[^""]*)""|'(?<v>[^']*)'|(?<v>[^\s""'>]+))", RegexOptions.IgnoreCase);

    private static string GetAttribute(string tag, string name)
    {
        var m = AttributePattern(name).Match(tag);
        return m.Success ? m.Groups["v"].Value : null;
    }

    // ------------------------------------------------------------------
    // The selection
    // ------------------------------------------------------------------

    /// <summary>
    /// The colour at the start of a selection (0xRRGGBB), or null for the default.
    /// </summary>
    public uint? GetColor(string text, int start, int end)
    {
        (start, end) = Normalize(text, start, end);

        return GetStyles(text).FirstOrDefault(r => r.End > start && r.Start < end).Color;
    }

    /// <summary>
    /// Whether all of the selected text is already bold, italic or underlined.
    /// </summary>
    public bool IsApplied(string text, int start, int end, TextFormatKind kind)
    {
        (start, end) = Normalize(text, start, end);
        var runs = GetStyles(text).Where(r => r.End > start && r.Start < end).ToList();

        return runs.Count > 0 && runs.All(r => kind switch
        {
            TextFormatKind.Bold => r.Bold,
            TextFormatKind.Italic => r.Italic,
            TextFormatKind.Underline => r.Underline,
            _ => false
        });
    }

    /// <summary>
    /// The selection with whole tags only, and without the tags at its edges whose other half is outside it.
    /// </summary>
    private (int Start, int End) Normalize(string text, int start, int end)
    {
        if (end < start)
            (start, end) = (end, start);

        start = Math.Clamp(start, 0, text.Length);
        end = Math.Clamp(end, 0, text.Length);

        var tags = GetTags(text);

        foreach (var (s, e) in tags.Select(t => (t.Start, t.End)).Concat(AnyTag.Matches(text).Select(m => (m.Index, m.Index + m.Length))))
        {
            if (s < start && start < e)
                start = s;

            if (s < end && end < e)
                end = e;
        }

        while (true)
        {
            var inside = tags.Where(t => t.Start >= start && t.End <= end).ToList();

            if (inside.Count == 0)
                break;

            var partner = Pair(inside);

            if (partner[0] < 0 && inside[0].Start == start)
                start = inside[0].End;
            else if (partner[^1] < 0 && inside[^1].End == end)
                end = inside[^1].Start;
            else
                break;
        }

        return (start, end);
    }

    // ------------------------------------------------------------------
    // Applying
    // ------------------------------------------------------------------

    /// <summary>
    /// The text after an edit, and the selection that covers the same words.
    /// </summary>
    public readonly record struct Result(string Text, int Start, int End);

    private static readonly Dictionary<TextFormatKind, (string Tag, string Attribute)> HtmlKinds = new()
    {
        [TextFormatKind.Color] = ("font", "color"),
        [TextFormatKind.Size] = ("font", "size"),
        [TextFormatKind.Align] = ("p", "align"),
        [TextFormatKind.Bold] = ("b", null),
        [TextFormatKind.Italic] = ("i", null),
        [TextFormatKind.Underline] = ("u", null),
    };

    /// <summary>
    /// Formats the selection. Color takes "RRGGBB", Size a number and Align left, center or right. Bold, Italic and
    /// Underline take no value, and are removed instead when all of the selection already has them.
    /// </summary>
    public Result Apply(string text, int start, int end, TextFormatKind kind, string value = null)
    {
        (start, end) = Normalize(text, start, end);

        if (start == end || !Supports(kind))
            return new Result(text, start, end);

        if (!IsHtml)
            return Rebuild(text, start, end, t => true, $"#c[{(WithAlpha ? "FF" : "")}{value}]", "#c");

        var (name, attribute) = HtmlKinds[kind];

        if (attribute == null)
        {
            return IsApplied(text, start, end, kind)
                ? Rebuild(text, start, end, t => t.Name == name, null, null)
                : Wrap(text, start, end, StripPairs(text[start..end], t => t.Name == name ? "" : t.Raw), $"<{name}>", $"</{name}>");
        }

        var written = $"{attribute}=\"{(kind == TextFormatKind.Color ? "#" : "")}{value}\"";

        // Exactly the contents of an element that already sets this: change its value rather than nest another
        if (FindEnclosing(text, start, end, t => t.Name == name && GetAttribute(t.Raw, attribute) != null) is { } outer)
        {
            var raw = AttributePattern(attribute).Replace(outer.Raw, $" {written}", 1);
            var shift = raw.Length - outer.Raw.Length;
            var inner = StripPairs(text[start..end], t => WithoutAttribute(t, name, attribute));
            var changed = text[..outer.Start] + raw + text[outer.End..start] + inner + text[end..];

            return new Result(changed, start + shift, start + shift + inner.Length);
        }

        return Wrap(text, start, end, StripPairs(text[start..end], t => WithoutAttribute(t, name, attribute)),
            $"<{name} {written}>", $"</{name}>");
    }

    /// <summary>
    /// Removes all formatting from the selection. What surrounds it keeps its own.
    /// </summary>
    public Result Clear(string text, int start, int end)
    {
        (start, end) = Normalize(text, start, end);

        return start == end ? new Result(text, start, end) : Rebuild(text, start, end, t => true, null, null);
    }

    /// <summary>
    /// The tag without the attribute: "" when nothing else is left on it.
    /// </summary>
    private static string WithoutAttribute(Tag tag, string name, string attribute)
    {
        if (tag.Name != name)
            return tag.Raw;

        var raw = AttributePattern(attribute).Replace(tag.Raw, "");

        return raw.Contains('=') ? raw : "";
    }

    /// <summary>
    /// Rewrites the opening tags of the complete elements in a piece of text. One rewritten to "" is removed with its
    /// closing tag.
    /// </summary>
    private string StripPairs(string text, Func<Tag, string> rewrite)
    {
        var tags = GetTags(text);
        var partner = Pair(tags);
        var replaced = tags.Select(t => t.Raw).ToArray();

        for (var i = 0; i < tags.Count; i++)
        {
            if (!tags[i].Open || partner[i] < 0)
                continue;

            replaced[i] = rewrite(tags[i]);

            if (replaced[i].Length == 0)
                replaced[partner[i]] = "";
        }

        return Replace(text, tags, replaced);
    }

    private static string Replace(string text, List<Tag> tags, string[] replaced)
    {
        var sb = new StringBuilder();
        var position = 0;

        for (var i = 0; i < tags.Count; i++)
        {
            sb.Append(text, position, tags[i].Start - position).Append(replaced[i]);
            position = tags[i].End;
        }

        return sb.Append(text, position, text.Length - position).ToString();
    }

    /// <summary>
    /// Wraps the content in a pair of tags. Where an element reaches out of the content, the pair is closed before its tag
    /// and opened again after, so elements never overlap.
    /// </summary>
    private Result Wrap(string text, int start, int end, string content, string open, string close)
    {
        var tags = GetTags(content);
        var partner = Pair(tags);
        var sb = new StringBuilder();
        var position = 0;

        void Piece(int to)
        {
            if (to > position)
                sb.Append(open).Append(content, position, to - position).Append(close);
        }

        for (var i = 0; i < tags.Count; i++)
        {
            if (partner[i] >= 0)
                continue;

            Piece(tags[i].Start);
            sb.Append(tags[i].Raw);
            position = tags[i].End;
        }

        Piece(content.Length);

        return new Result(text[..start] + sb + text[end..], start, start + sb.Length);
    }

    /// <summary>
    /// The innermost matching element that holds exactly the selection, looking through other elements that do too.
    /// </summary>
    private Tag? FindEnclosing(string text, int start, int end, Func<Tag, bool> match)
    {
        var tags = GetTags(text);
        var partner = Pair(tags);

        while (true)
        {
            var i = tags.FindIndex(t => t.Open && t.End == start);

            if (i < 0 || partner[i] < 0 || tags[partner[i]].Start != end)
                return null;

            if (match(tags[i]))
                return tags[i];

            start = tags[i].Start;
            end = tags[partner[i]].End;
        }
    }

    /// <summary>
    /// Takes the selection out of the elements that match (they are closed before it and opened again after it) and removes
    /// their tags from it, then wraps it in a new pair if one is given.
    /// </summary>
    private Result Rebuild(string text, int start, int end, Func<Tag, bool> match, string open, string close)
    {
        var before = text[..start];
        var after = text[end..];
        var openBefore = OpenAt(text, start);
        var openAfter = OpenAt(text, end);

        // Before: close from the innermost out to the outermost match, then open the others again
        var first = openBefore.FindIndex(t => match(t));

        if (first >= 0)
        {
            for (var i = openBefore.Count - 1; i >= first; i--)
            {
                // An element that would be left empty goes instead
                var raw = openBefore[i].Raw;
                before = before.EndsWith(raw, StringComparison.Ordinal) ? before[..^raw.Length] : before + CloseOf(openBefore[i]);
            }

            foreach (var tag in openBefore.Skip(first).Where(t => !match(t)))
                before += tag.Raw;
        }

        // After: the same, mirrored
        var last = openAfter.FindIndex(t => match(t));

        if (last >= 0)
        {
            for (var i = openAfter.Count - 1; i >= last; i--)
            {
                var closing = GetTags(after).FirstOrDefault();

                after = closing.Raw != null && closing.Start == 0 && !closing.Open && closing.Name == openAfter[i].Name
                    ? after[closing.End..]
                    : openAfter[i].Raw + after;
            }

            foreach (var tag in openAfter.Skip(last).Where(t => !match(t)))
                after = CloseOf(tag) + after;
        }

        var tags = GetTags(text[start..end]);
        var partner = Pair(tags);
        var content = Replace(text[start..end], tags, tags.Select((t, i) =>
            match(t) || (partner[i] >= 0 && match(tags[partner[i]])) ? "" : t.Raw).ToArray());

        if (open != null)
            content = open + content + close;

        return new Result(before + content + after, before.Length, before.Length + content.Length);
    }

    private string CloseOf(Tag tag) => IsHtml ? $"</{tag.Name}>" : "#c";

    // ------------------------------------------------------------------
    // CodeDisplay: the formatted view in the text box
    // ------------------------------------------------------------------

    // The runs of the document last asked about. One markup serves every box, so this is per document.
    private readonly System.Runtime.CompilerServices.ConditionalWeakTable<CodeDocument, StyleCache> Styles = new();

    private sealed class StyleCache
    {
        public int Revision = -1;
        public List<CodeStyleRun>[] Lines;
    }

    public override IReadOnlyList<(int Start, int End)> HiddenRanges(string line)
    {
        var ranges = new List<(int Start, int End)>();

        foreach (var tag in GetTags(line))
        {
            if (ranges.Count > 0 && ranges[^1].End == tag.Start)
                ranges[^1] = (ranges[^1].Start, tag.End);
            else
                ranges.Add((tag.Start, tag.End));
        }

        return ranges;
    }

    public override IReadOnlyList<CodeStyleRun> StyleRuns(CodeDocument document, int line)
    {
        var cache = Styles.GetOrCreateValue(document);

        if (cache.Revision != document.Revision)
        {
            cache.Revision = document.Revision;
            cache.Lines = new List<CodeStyleRun>[document.LineCount];

            var runs = GetStyles(document.GetText(document.Start, document.End));
            var next = 0;
            var offset = 0;

            for (var l = 0; l < document.LineCount; l++)
            {
                var length = document.GetLineLength(l);
                cache.Lines[l] = new List<CodeStyleRun>();

                while (next < runs.Count && runs[next].End <= offset)
                    next++;

                for (var i = next; i < runs.Count && runs[i].Start < offset + length; i++)
                {
                    cache.Lines[l].Add(runs[i] with
                    {
                        Start = Math.Max(0, runs[i].Start - offset),
                        End = Math.Min(length, runs[i].End - offset)
                    });
                }

                offset += length + 1;
            }
        }

        return cache.Lines[line];
    }

    public override CodeRemoval Removal(CodeDocument document, CodePosition start, CodePosition end, bool inserting)
    {
        var tags = GetTags(document.GetText(start, end));
        var partner = Pair(tags);
        var kept = tags.Where((_, i) => partner[i] < 0).ToList();

        // Nothing typed in its place: an element left with nothing in it goes too
        while (!inserting)
        {
            var before = GetTags(document.GetLine(start.Line)[..start.Column]).LastOrDefault();
            var after = GetTags(document.GetLine(end.Line)[end.Column..]).FirstOrDefault();

            var openBefore = before.Raw != null && before.Open && before.End == start.Column;
            var closeAfter = after.Raw != null && !after.Open && after.Start == 0;

            if (openBefore && kept.Count > 0 && !kept[0].Open && kept[0].Name == before.Name)
            {
                kept.RemoveAt(0);
                start = start with { Column = before.Start };
            }
            else if (closeAfter && kept.Count > 0 && kept[^1].Open && kept[^1].Name == after.Name)
            {
                kept.RemoveAt(kept.Count - 1);
                end = end with { Column = end.Column + after.End };
            }
            else if (openBefore && closeAfter && kept.Count == 0 && before.Name == after.Name)
            {
                start = start with { Column = before.Start };
                end = end with { Column = end.Column + after.End };
            }
            else
            {
                break;
            }
        }

        return new CodeRemoval(start, end, string.Concat(kept.Select(t => t.Raw)));
    }

    public override string CopyText(string selected)
    {
        var tags = GetTags(selected);
        var partner = Pair(tags);

        return Replace(selected, tags, tags.Select((t, i) => partner[i] < 0 ? "" : t.Raw).ToArray());
    }
}
