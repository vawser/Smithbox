using System.Globalization;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>How a template field is filled: one value, or a value per copy (Claude/Documentation/EMEVD and ESD.md §1.4)</summary>
public enum EmevdFillMode
{
    /// <summary>One value, the same in every copy</summary>
    Value,
    /// <summary>From, From+Step, … up to To inclusive</summary>
    Range,
    /// <summary>Numbers as typed, separated by commas, semicolons or spaces</summary>
    List,
    /// <summary>Start (From), Start+Step, … one per copy, however many copies the other fields make</summary>
    Counter,
}

/// <summary>Why copies of a template don't repeat safely one after another in one event (EMEVD and ESD.md §1.4)</summary>
[Flags]
public enum EmevdRepeatHazard
{
    None = 0,
    /// <summary>Goto labels: copies make duplicate labels, and an earlier goto may land on a later copy's</summary>
    Labels = 1,
    /// <summary>End / restart lines: later copies may never run</summary>
    Ends = 2,
    /// <summary>Condition groups or waits: each copy waits in turn, so later copies wait on the earlier ones</summary>
    Waits = 4,
}

/// <summary>A field's fill as typed: raw texts, parsed by EmevdTemplateFill</summary>
public class EmevdFieldFill
{
    public EmevdFillMode Mode { get; set; }
    public string Value { get; set; } = "";
    /// <summary>Range: the first value; Counter: the start</summary>
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public string Step { get; set; } = "1";
    public string List { get; set; } = "";

    /// <summary>Value mode with the field's default; Range and Counter start from the default too</summary>
    public static EmevdFieldFill Of(EmevdTemplateField field)
    {
        var text = EmevdTemplateFill.Format(field, field.Default);
        return new EmevdFieldFill { Value = text, From = text, To = text, List = text };
    }
}

/// <summary>
/// Fills a template with ranges (EMEVD and ESD.md §1.4): expands each field's fill into one value per copy, in lockstep (copy i takes
/// value i of every Range and List field; Counter fields count along; Value fields stay), drops copies by a field's
/// value, and builds every copy's lines in order. Pure, so EmevdEditorCheck templatefill runs the same code.
/// </summary>
public static class EmevdTemplateFill
{
    /// <summary>Most copies one fill may make, so a typo can't insert a million lines</summary>
    public const int MaxCopies = 500;

    /// <summary>Most lines one fill may make (copies × the template's lines)</summary>
    public const int MaxLines = 5000;

    /// <summary>
    /// The values of every copy: copies[i][f] is field f's value in copy i. Null when a field doesn't parse, the Range
    /// and List fields give different counts, or the fill passes the caps; the problem says which. Every field in
    /// Value mode gives one copy, as a plain insert.
    /// </summary>
    public static List<List<double>> Expand(EmevdTemplate t, IReadOnlyList<EmevdFieldFill> fills, out string problem, int maxCopies = MaxCopies, int maxLines = MaxLines)
    {
        problem = null;
        var columns = new List<double>[t.Fields.Count];
        var counters = new (double Start, double Step)?[t.Fields.Count];
        int? count = null;
        string countField = null;

        for (var f = 0; f < t.Fields.Count; f++)
        {
            var field = t.Fields[f];
            var fill = fills != null && f < fills.Count ? fills[f] : null;
            var mode = fill?.Mode ?? EmevdFillMode.Value;

            switch (mode)
            {
                case EmevdFillMode.Value:
                {
                    var value = field.Default;
                    if (fill != null && !TryValue(field, fill.Value, out value))
                    {
                        problem = $"{field.Name}: '{fill.Value}' isn't a number";
                        return null;
                    }
                    columns[f] = new List<double> { value };
                    continue;
                }

                case EmevdFillMode.Counter:
                {
                    if (!TryCounter(field, fill, out var start, out var step, out problem))
                        return null;
                    counters[f] = (start, step);
                    continue;
                }

                case EmevdFillMode.Range:
                    columns[f] = RangeValues(field, fill, maxCopies, out problem);
                    break;

                case EmevdFillMode.List:
                    columns[f] = ListValues(field, fill, out problem);
                    break;
            }

            if (columns[f] == null)
                return null;

            if (count == null)
            {
                count = columns[f].Count;
                countField = field.Name;
            }
            else if (count != columns[f].Count)
            {
                problem = $"{countField}: {count} values, {field.Name}: {columns[f].Count} values (ranges and lists must give the same count)";
                return null;
            }
        }

        var copies = count ?? 1;
        if (copies > maxCopies)
        {
            problem = $"{copies} copies: at most {maxCopies}";
            return null;
        }
        if ((long)copies * t.Lines.Count > maxLines)
        {
            problem = $"{copies} copies of {t.Lines.Count} lines: at most {maxLines} lines";
            return null;
        }

        var result = new List<List<double>>(copies);
        for (var i = 0; i < copies; i++)
        {
            var values = new List<double>(t.Fields.Count);
            for (var f = 0; f < t.Fields.Count; f++)
            {
                if (counters[f] is { } c)
                    values.Add(c.Start + i * c.Step);
                else
                    values.Add(IsSequence(fills, f) ? columns[f][i] : columns[f][0]);
            }
            result.Add(values);
        }

        return result;
    }

    /// <summary>
    /// The copies whose value of the given field passes keep, in order; Counter fields count the kept copies only, so
    /// slot numbers stay contiguous
    /// </summary>
    public static List<List<double>> Filter(EmevdTemplate t, IReadOnlyList<EmevdFieldFill> fills, List<List<double>> copies, int field, Func<double, bool> keep)
    {
        var kept = copies.Where(c => keep(c[field])).Select(c => c.ToList()).ToList();

        for (var f = 0; f < t.Fields.Count; f++)
        {
            var fill = fills != null && f < fills.Count ? fills[f] : null;
            if (fill?.Mode != EmevdFillMode.Counter || !TryCounter(t.Fields[f], fill, out var start, out var step, out _))
                continue;

            for (var i = 0; i < kept.Count; i++)
                kept[i][f] = start + i * step;
        }

        return kept;
    }

    /// <summary>Every copy's lines, in copy order, each line with its own parameters; null when a copy doesn't build</summary>
    public static List<EmevdClipLine> BuildAll(EmevdTemplate t, List<List<double>> copies, out string problem)
    {
        problem = null;
        var all = new List<EmevdClipLine>();

        for (var i = 0; i < copies.Count; i++)
        {
            var lines = EmevdTemplates.Build(t, copies[i], out var buildProblem);
            if (lines == null)
            {
                problem = copies.Count > 1 ? $"{buildProblem} (copy {i + 1})" : buildProblem;
                return null;
            }
            all.AddRange(lines);
        }

        return all;
    }

    /// <summary>What makes the template's lines unsafe to repeat in one event, by their block kinds (None when safe)</summary>
    public static EmevdRepeatHazard RepeatHazard(EmevdCatalog catalog, EmevdTemplate t)
    {
        var ev = EmevdTemplates.MakeEvent(t, 0, (IReadOnlyList<double>)null, out _);
        if (ev == null || catalog == null)
            return EmevdRepeatHazard.None;

        var hazard = EmevdRepeatHazard.None;
        foreach (var line in EmevdScript.Build(catalog, ev).Lines)
        {
            hazard |= line.Kind switch
            {
                EmevdBlockKind.Label or EmevdBlockKind.Goto => EmevdRepeatHazard.Labels,
                EmevdBlockKind.End => EmevdRepeatHazard.Ends,
                EmevdBlockKind.Condition or EmevdBlockKind.Wait => EmevdRepeatHazard.Waits,
                _ => EmevdRepeatHazard.None,
            };
        }

        return hazard;
    }

    // ---------------------------------------------------------------- parsing

    /// <summary>A float field takes a decimal number; an integer one a whole number (negative allowed) or 0x hex</summary>
    public static bool TryValue(EmevdTemplateField field, string text, out double value)
    {
        value = 0;
        text = (text ?? "").Trim();

        if (field.IsFloat)
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase) && long.TryParse(text.AsSpan(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var hex))
        {
            value = hex;
            return true;
        }

        if (long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
        {
            value = v;
            return true;
        }

        return false;
    }

    public static string Format(EmevdTemplateField field, double value)
    {
        return field.IsFloat ? ((float)value).ToString(CultureInfo.InvariantCulture) : ((long)value).ToString(CultureInfo.InvariantCulture);
    }

    private static bool IsSequence(IReadOnlyList<EmevdFieldFill> fills, int f)
    {
        var mode = fills != null && f < fills.Count ? fills[f]?.Mode : null;
        return mode is EmevdFillMode.Range or EmevdFillMode.List;
    }

    private static bool TryCounter(EmevdTemplateField field, EmevdFieldFill fill, out double start, out double step, out string problem)
    {
        problem = null;
        step = 0;

        if (!TryValue(field, fill.From, out start))
        {
            problem = $"{field.Name}: start '{fill.From}' isn't a number";
            return false;
        }
        if (!TryValue(field, fill.Step, out step))
        {
            problem = $"{field.Name}: step '{fill.Step}' isn't a number";
            return false;
        }
        return true;
    }

    /// <summary>From to To inclusive by Step; the step must head towards To (From = To gives one value)</summary>
    private static List<double> RangeValues(EmevdTemplateField field, EmevdFieldFill fill, int maxCopies, out string problem)
    {
        problem = null;

        if (!TryValue(field, fill.From, out var from))
        {
            problem = $"{field.Name}: from '{fill.From}' isn't a number";
            return null;
        }
        if (!TryValue(field, fill.To, out var to))
        {
            problem = $"{field.Name}: to '{fill.To}' isn't a number";
            return null;
        }
        if (!TryValue(field, fill.Step, out var step) || step == 0)
        {
            problem = $"{field.Name}: step '{fill.Step}' must be a number other than 0";
            return null;
        }
        if (from != to && (to - from > 0) != (step > 0))
        {
            problem = $"{field.Name}: a step of {Format(field, step)} never reaches {Format(field, to)} from {Format(field, from)}";
            return null;
        }

        if (!field.IsFloat)
        {
            // Whole numbers in long arithmetic: exact, and the count is known before anything is made
            long a = (long)from, b = (long)to, s = (long)step;
            var count = (long)Math.Floor(((decimal)b - a) / s) + 1;
            if (count > maxCopies)
            {
                problem = $"{field.Name}: {count} values, at most {maxCopies}";
                return null;
            }
            return Enumerable.Range(0, (int)count).Select(i => (double)(a + i * s)).ToList();
        }

        // Floats: a small slack so 0..1 by 0.1 ends on 1, not 0.9
        var steps = Math.Floor((to - from) / step + 1e-6);
        if (steps + 1 > maxCopies)
        {
            problem = $"{field.Name}: {steps + 1} values, at most {maxCopies}";
            return null;
        }
        return Enumerable.Range(0, (int)steps + 1).Select(i => from + i * step).ToList();
    }

    private static readonly char[] ListSeparators = { ',', ';', ' ', '\t', '\r', '\n' };

    private static List<double> ListValues(EmevdTemplateField field, EmevdFieldFill fill, out string problem)
    {
        problem = null;
        var values = new List<double>();

        foreach (var part in (fill.List ?? "").Split(ListSeparators, StringSplitOptions.RemoveEmptyEntries))
        {
            if (!TryValue(field, part, out var v))
            {
                problem = $"{field.Name}: '{part}' isn't a number";
                return null;
            }
            values.Add(v);
        }

        if (values.Count == 0)
        {
            problem = $"{field.Name}: the list is empty";
            return null;
        }

        return values;
    }
}
