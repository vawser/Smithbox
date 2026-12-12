using System;
using System.Collections.Generic;
using System.Text;

namespace StudioCore.Application;

/// <summary>
/// Display support for Arabic-script languages (Arabic, Persian/Farsi, Urdu, ...).
///
/// ImGui has neither complex-script shaping nor bidi: it draws the codepoints it is given from
/// left to right, so an unshaped Persian string shows isolated letters in reverse order. This
/// class turns a logical string into the string that has to be handed to ImGui so it looks right:
/// - each letter is replaced by the matching contextual form (isolated/initial/medial/final) from
///   the Arabic Presentation Forms blocks (U+FB50-FDFF, U+FE70-FEFF), which the UI font carries,
/// - lam followed by an alef becomes the lam-alef ligature,
/// - ZWNJ/ZWJ are removed (they only affected joining, which is already applied),
/// - the runs of a line are reordered for right-to-left display, leaving numbers and Latin words
///   in their own order.
///
/// This is display only: the FMG data keeps its logical text, so nothing written to a file changes.
/// </summary>
public static class TextShaper
{
    private const char Zwnj = '\u200C';
    private const char Zwj = '\u200D';
    private const char Tatweel = '\u0640';

    /// <summary>Whether the text holds a character that needs shaping or reordering.</summary>
    public static bool ContainsRtl(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        foreach (var c in text)
        {
            if (IsRtlChar(c))
                return true;
        }

        return false;
    }

    /// <summary>
    /// The text as it has to be drawn to read correctly. Lines are handled separately.
    /// Texts without Arabic-script content are returned unchanged, so this is safe to call everywhere.
    /// </summary>
    public static string Shape(string text)
    {
        if (!ContainsRtl(text))
            return text;

        if (Cache.TryGetValue(text, out var cached))
            return cached;

        var lines = text.Replace("\r\n", "\n").Split('\n');
        var result = new StringBuilder(text.Length + 8);

        for (int i = 0; i < lines.Length; i++)
        {
            if (i > 0)
                result.Append('\n');

            if (ContainsRtl(lines[i]))
            {
                var (chars, _) = ShapeLineTracked(lines[i]);
                result.Append(chars);
            }
            else
            {
                result.Append(lines[i]);
            }
        }

        var shaped = result.ToString();

        if (Cache.Count >= MaxCacheEntries)
            Cache.Clear();

        Cache[text] = shaped;

        return shaped;
    }

    /// <summary>
    /// Shapes a single line (no line break) and reports where each of the resulting characters came
    /// from, so an editor can map its caret and selection through the reordering. A left-to-right
    /// line is returned unchanged with the identity map.
    /// </summary>
    public static string ShapeLineWithMap(string line, out int[] visualToLogical)
    {
        if (!ContainsRtl(line))
        {
            visualToLogical = new int[line.Length];

            for (int i = 0; i < line.Length; i++)
            {
                visualToLogical[i] = i;
            }

            return line;
        }

        var (chars, sources) = ShapeLineTracked(line);
        visualToLogical = sources;

        return new string(chars);
    }

    private static readonly Dictionary<string, string> Cache = new();
    private const int MaxCacheEntries = 256;

    private static string ShapeLine(string line)
    {
        if (!ContainsRtl(line))
            return line;

        var (chars, _) = ShapeLineTracked(line);

        return new string(chars);
    }

    private static (char[] Chars, int[] Sources) ShapeLineTracked(string line)
    {
        var chars = new List<char>(line.Length);
        var sources = new List<int>(line.Length);

        ApplyJoiningTracked(line, chars, sources);

        return ReorderTracked(chars, sources);
    }

    #region Joining

    private readonly struct Forms
    {
        public Forms(char isolated, char final, char initial, char medial)
        {
            Isolated = isolated;
            Final = final;
            Initial = initial;
            Medial = medial;
        }

        public readonly char Isolated;
        public readonly char Final;
        public readonly char Initial;
        public readonly char Medial;

        /// <summary>Letters that connect to the following letter as well (initial/medial exist).</summary>
        public bool Dual => Medial != '\0';
    }

    private static readonly Dictionary<char, Forms> FormTable = BuildFormTable();

    private static Dictionary<char, Forms> BuildFormTable()
    {
        // (isolated, final, initial, medial); initial/medial are '\0' for right-joining letters,
        // which only connect to the letter before them.
        var d = new Dictionary<char, Forms>(160);

        void Add(char c, char iso, char fin, char init = '\0', char med = '\0')
            => d[c] = new Forms(iso, fin, init, med);

        // Non-joining
        Add('\u0621', '\uFE80', '\uFE80'); // hamza

        // Right-joining (two forms)
        Add('\u0622', '\uFE81', '\uFE82'); // alef madda
        Add('\u0623', '\uFE83', '\uFE84'); // alef hamza above
        Add('\u0624', '\uFE85', '\uFE86'); // waw hamza
        Add('\u0625', '\uFE87', '\uFE88'); // alef hamza below
        Add('\u0627', '\uFE8D', '\uFE8E'); // alef
        Add('\u0629', '\uFE93', '\uFE94'); // teh marbuta
        Add('\u062F', '\uFEA9', '\uFEAA'); // dal
        Add('\u0630', '\uFEAB', '\uFEAC'); // thal
        Add('\u0631', '\uFEAD', '\uFEAE'); // reh
        Add('\u0632', '\uFEAF', '\uFEB0'); // zain
        Add('\u0648', '\uFEED', '\uFEEE'); // waw
        Add('\u0649', '\uFEEF', '\uFEF0'); // alef maksura
        Add('\u0671', '\uFB50', '\uFB51'); // alef wasla
        Add('\u0688', '\uFB88', '\uFB89'); // dd
        Add('\u068C', '\uFB84', '\uFB85'); // ddal
        Add('\u068D', '\uFB82', '\uFB83'); // dhal
        Add('\u068E', '\uFB86', '\uFB87'); // dhal
        Add('\u0691', '\uFB8C', '\uFB8D'); // rreh
        Add('\u0698', '\uFB8A', '\uFB8B'); // jeh (Persian zhe)
        Add('\u06BA', '\uFB9E', '\uFB9F'); // noon ghunna
        Add('\u06C6', '\uFBD9', '\uFBDA'); // oe
        Add('\u06C7', '\uFBD7', '\uFBD8'); // u
        Add('\u06CB', '\uFBDE', '\uFBDF'); // ve
        Add('\u06D0', '\uFBE4', '\uFBE5'); // e
        Add('\u06D2', '\uFBAE', '\uFBAF'); // yeh barree

        // Dual-joining (four forms)
        Add('\u0626', '\uFE89', '\uFE8A', '\uFE8B', '\uFE8C'); // yeh hamza
        Add('\u0628', '\uFE8F', '\uFE90', '\uFE91', '\uFE92'); // beh
        Add('\u062A', '\uFE95', '\uFE96', '\uFE97', '\uFE98'); // teh
        Add('\u062B', '\uFE99', '\uFE9A', '\uFE9B', '\uFE9C'); // theh
        Add('\u062C', '\uFE9D', '\uFE9E', '\uFE9F', '\uFEA0'); // jeem
        Add('\u062D', '\uFEA1', '\uFEA2', '\uFEA3', '\uFEA4'); // hah
        Add('\u062E', '\uFEA5', '\uFEA6', '\uFEA7', '\uFEA8'); // khah
        Add('\u0633', '\uFEB1', '\uFEB2', '\uFEB3', '\uFEB4'); // seen
        Add('\u0634', '\uFEB5', '\uFEB6', '\uFEB7', '\uFEB8'); // sheen
        Add('\u0635', '\uFEB9', '\uFEBA', '\uFEBB', '\uFEBC'); // sad
        Add('\u0636', '\uFEBD', '\uFEBE', '\uFEBF', '\uFEC0'); // dad
        Add('\u0637', '\uFEC1', '\uFEC2', '\uFEC3', '\uFEC4'); // tah
        Add('\u0638', '\uFEC5', '\uFEC6', '\uFEC7', '\uFEC8'); // zah
        Add('\u0639', '\uFEC9', '\uFECA', '\uFECB', '\uFECC'); // ain
        Add('\u063A', '\uFECD', '\uFECE', '\uFECF', '\uFED0'); // ghain
        Add('\u0641', '\uFED1', '\uFED2', '\uFED3', '\uFED4'); // feh
        Add('\u0642', '\uFED5', '\uFED6', '\uFED7', '\uFED8'); // qaf
        Add('\u0643', '\uFED9', '\uFEDA', '\uFEDB', '\uFEDC'); // kaf
        Add('\u0644', '\uFEDD', '\uFEDE', '\uFEDF', '\uFEE0'); // lam
        Add('\u0645', '\uFEE1', '\uFEE2', '\uFEE3', '\uFEE4'); // meem
        Add('\u0646', '\uFEE5', '\uFEE6', '\uFEE7', '\uFEE8'); // noon
        Add('\u0647', '\uFEE9', '\uFEEA', '\uFEEB', '\uFEEC'); // heh
        Add('\u064A', '\uFEF1', '\uFEF2', '\uFEF3', '\uFEF4'); // yeh
        Add('\u0679', '\uFB66', '\uFB67', '\uFB68', '\uFB69'); // tteh
        Add('\u067A', '\uFB5E', '\uFB5F', '\uFB60', '\uFB61'); // tteheh
        Add('\u067B', '\uFB52', '\uFB53', '\uFB54', '\uFB55'); // beeh
        Add('\u067E', '\uFB56', '\uFB57', '\uFB58', '\uFB59'); // peh (Persian pe)
        Add('\u0680', '\uFB5A', '\uFB5B', '\uFB5C', '\uFB5D'); // beh
        Add('\u0683', '\uFB76', '\uFB77', '\uFB78', '\uFB79'); // nyeh
        Add('\u0684', '\uFB72', '\uFB73', '\uFB74', '\uFB75'); // dyeh
        Add('\u0686', '\uFB7A', '\uFB7B', '\uFB7C', '\uFB7D'); // tcheh (Persian che)
        Add('\u0687', '\uFB7E', '\uFB7F', '\uFB80', '\uFB81'); // tcheheh
        Add('\u06A4', '\uFB6A', '\uFB6B', '\uFB6C', '\uFB6D'); // veh
        Add('\u06A6', '\uFB6E', '\uFB6F', '\uFB70', '\uFB71'); // peheh
        Add('\u06A9', '\uFB8E', '\uFB8F', '\uFB90', '\uFB91'); // keheh (Persian ke)
        Add('\u06AF', '\uFB92', '\uFB93', '\uFB94', '\uFB95'); // gaf (Persian ge)
        Add('\u06B1', '\uFB9A', '\uFB9B', '\uFB9C', '\uFB9D'); // ngoeh
        Add('\u06B3', '\uFB96', '\uFB97', '\uFB98', '\uFB99'); // gueh
        Add('\u06BB', '\uFBA0', '\uFBA1', '\uFBA2', '\uFBA3'); // rnoon
        Add('\u06BE', '\uFBAA', '\uFBAB', '\uFBAC', '\uFBAD'); // heh doachashmee
        Add('\u06C1', '\uFBA6', '\uFBA7', '\uFBA8', '\uFBA9'); // heh goal
        Add('\u06CC', '\uFBFC', '\uFBFD', '\uFBFE', '\uFBFF'); // farsi yeh (Persian ye)
        // Tatweel joins like a dual letter but always renders as itself
        Add(Tatweel, Tatweel, Tatweel, Tatweel, Tatweel);

        return d;
    }

    /// <summary>Combining marks that don't take part in joining (harakat and similar).</summary>
    private static bool IsTransparent(char c)
    {
        return c is >= '\u064B' and <= '\u065F' or '\u0670' or >= '\u06D6' and <= '\u06ED';
    }

    /// <summary>Whether the letter at <paramref name="index"/> connects to the letter before it.</summary>
    private static bool JoinsWithPrevious(string line, int index)
    {
        for (int i = index - 1; i >= 0; i--)
        {
            var c = line[i];

            if (c == Zwnj)
                return false;
            if (c == Zwj || IsTransparent(c))
                continue;

            return FormTable.TryGetValue(c, out var f) && f.Dual;
        }

        return false;
    }

    /// <summary>Whether the letter at <paramref name="index"/> connects to the letter after it.</summary>
    private static bool JoinsWithNext(string line, int index)
    {
        for (int i = index + 1; i < line.Length; i++)
        {
            var c = line[i];

            if (c == Zwnj)
                return false;
            if (c == Zwj || IsTransparent(c))
                continue;

            return FormTable.ContainsKey(c);
        }

        return false;
    }

    private static void ApplyJoiningTracked(string line, List<char> chars, List<int> sources)
    {
        for (int i = 0; i < line.Length; i++)
        {
            var c = line[i];

            // ZWNJ/ZWJ only decide joining, which is already resolved: they must not be drawn
            if (c == Zwnj || c == Zwj)
                continue;

            // Lam followed by an alef is a single ligature
            if (c == '\u0644' && i + 1 < line.Length && TryLamAlef(line[i + 1], out var iso, out var fin))
            {
                chars.Add(JoinsWithPrevious(line, i) ? fin : iso);
                sources.Add(i);
                i++;
                continue;
            }

            if (!FormTable.TryGetValue(c, out var forms))
            {
                chars.Add(c);
                sources.Add(i);
                continue;
            }

            var joinedBefore = JoinsWithPrevious(line, i);
            var joinedAfter = forms.Dual && JoinsWithNext(line, i);

            chars.Add(
                joinedBefore && joinedAfter ? forms.Medial :
                joinedBefore ? forms.Final :
                joinedAfter ? forms.Initial :
                forms.Isolated);

            sources.Add(i);
        }
    }

    private static bool TryLamAlef(char c, out char isolated, out char final)
    {
        (isolated, final) = c switch
        {
            '\u0622' => ('\uFEF5', '\uFEF6'), // alef madda
            '\u0623' => ('\uFEF7', '\uFEF8'), // alef hamza above
            '\u0625' => ('\uFEF9', '\uFEFA'), // alef hamza below
            '\u0627' => ('\uFEFB', '\uFEFC'), // alef
            _ => ('\0', '\0')
        };

        return isolated != '\0';
    }

    #endregion

    #region Bidi (run reordering)

    private const int CatRtl = 0;
    private const int CatLtr = 1;
    private const int CatNumber = 2;
    private const int CatNeutral = 3;

    private static bool IsRtlChar(char c)
    {
        return c is >= '\u0590' and <= '\u05FF'     // Hebrew
            or >= '\u0600' and <= '\u06FF'         // Arabic + Persian
            or >= '\u0750' and <= '\u077F'         // Arabic supplement
            or >= '\u08A0' and <= '\u08FF'         // Arabic extended-A
            or >= '\uFB1D' and <= '\uFDFF'         // presentation forms-A
            or >= '\uFE70' and <= '\uFEFF';        // presentation forms-B
    }

    private static int Categorize(char c)
    {
        if (IsRtlChar(c))
            return CatRtl;

        if (c is >= '0' and <= '9' or >= '\u0660' and <= '\u0669' or >= '\u06F0' and <= '\u06F9')
            return CatNumber;

        if (char.IsLetter(c))
            return CatLtr;

        return CatNeutral;
    }

    /// <summary>
    /// Flips the line into visual order: the runs are drawn from right to left, but each right-to-left
    /// run is also reversed (since ImGui draws left to right), while numbers and Latin runs keep their
    /// own order.
    /// </summary>
    private static (char[] Chars, int[] Sources) ReorderTracked(List<char> chars, List<int> sources)
    {
        var runs = new List<(int Start, int Length, int Category)>();
        var paragraphRtl = false;
        var directionKnown = false;

        for (int i = 0; i < chars.Count; i++)
        {
            var category = Categorize(chars[i]);

            if (category == CatNeutral)
            {
                if (runs.Count > 0)
                    runs[^1] = (runs[^1].Start, runs[^1].Length + 1, runs[^1].Category);

                continue;
            }

            if (!directionKnown)
            {
                paragraphRtl = category == CatRtl;
                directionKnown = true;
            }

            // A neutral prefix is part of the first run: Start stays at the first char
            if (runs.Count == 0)
                runs.Add((0, i + 1, category));
            else if (runs[^1].Category == category)
                runs[^1] = (runs[^1].Start, runs[^1].Length + 1, category);
            else
                runs.Add((i, 1, category));
        }

        var outChars = new char[chars.Count];
        var outSources = new int[chars.Count];
        var position = 0;

        void AppendForward(int start, int length)
        {
            for (int i = start; i < start + length; i++)
            {
                outChars[position] = chars[i];
                outSources[position] = sources[i];
                position++;
            }
        }

        void AppendReversed(int start, int length)
        {
            for (int i = start + length - 1; i >= start; i--)
            {
                // A surrogate pair (an emoji, say) stays in its own order, or it would no longer draw
                if (i > start && char.IsLowSurrogate(chars[i]) && char.IsHighSurrogate(chars[i - 1]))
                {
                    outChars[position] = chars[i - 1];
                    outSources[position] = sources[i - 1];
                    position++;
                    i--;
                }

                outChars[position] = chars[i];
                outSources[position] = sources[i];
                position++;
            }
        }

        if (!paragraphRtl)
        {
            // Left-to-right line that merely contains Arabic words: only those words are reversed
            foreach (var (start, length, category) in runs)
            {
                if (category == CatRtl)
                    AppendReversed(start, length);
                else
                    AppendForward(start, length);
            }

            return (outChars, outSources);
        }

        for (int r = runs.Count - 1; r >= 0; r--)
        {
            var (start, length, category) = runs[r];

            if (category == CatRtl)
                AppendReversed(start, length);
            else
                AppendForward(start, length);
        }

        return (outChars, outSources);
    }

    #endregion
}
