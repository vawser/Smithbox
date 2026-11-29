using Andre.Formats;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.ParamEditor;

/// <summary>
/// What the structured mass edit's Find looks through
/// </summary>
public enum ParamMassEditScope
{
    SelectedRows,
    ActiveParam,
    ChosenParams,
    AllParams
}

public enum ParamMassEditComparison
{
    Equals,
    NotEquals,
    Contains,
    AtLeast,
    AtMost,
    Between
}

public enum ParamMassEditAction
{
    Edit,
    Delete
}

public enum ParamMassEditFieldKind
{
    Number,
    Text,
    Unsupported
}

public enum ParamMassEditOperator
{
    Set,
    Add,
    Subtract,
    MultiplyBy,
    DivideBy,
    AtLeast,
    AtMost,
    Round,
    SetRandom,
    SetRandomInteger,
    CopyField,
    Prefix,
    Suffix,
    Replace
}

/// <summary>
/// A row found by the structured mass edit, with the key of the param it is in
/// </summary>
public record ParamMassEditMatch(string ParamKey, Param Param, Param.Row Row)
{
    public string Label => string.IsNullOrEmpty(Row.Name)
        ? $"{ParamKey}  {Row.ID}"
        : $"{ParamKey}  {Row.ID}  {Row.Name}";
}

/// <summary>
/// A condition on a field: [field] [comparison] [value], with a second value for Between
/// </summary>
public record ParamMassEditCondition(string Field, ParamMassEditComparison Comparison, string Value, string Value2)
{
    public bool IsEmpty => string.IsNullOrWhiteSpace(Field);
}

/// <summary>
/// What a row must be to be found. Empty inputs match everything.
/// </summary>
public class ParamMassEditFilter
{
    public string IDs = "";
    public string Name = "";
    public bool ExactName = false;
    public bool ModifiedOnly = false;
    public List<ParamMassEditCondition> Conditions = new();
}

/// <summary>
/// One change to the matches: [field] [operator] [value], with a second value for the operators that take two
/// </summary>
public record ParamMassEditStep(string Field, ParamMassEditOperator Operator, string Value, string Value2)
{
    public static bool TakesTwoValues(ParamMassEditOperator op) =>
        op is ParamMassEditOperator.SetRandom or ParamMassEditOperator.SetRandomInteger or ParamMassEditOperator.Replace;

    /// <summary>
    /// The operators that can change a field of this kind, the first being the default
    /// </summary>
    public static IReadOnlyList<ParamMassEditOperator> GetOperators(ParamMassEditFieldKind kind) => kind switch
    {
        ParamMassEditFieldKind.Number =>
        [
            ParamMassEditOperator.Set,
            ParamMassEditOperator.Add,
            ParamMassEditOperator.Subtract,
            ParamMassEditOperator.MultiplyBy,
            ParamMassEditOperator.DivideBy,
            ParamMassEditOperator.AtLeast,
            ParamMassEditOperator.AtMost,
            ParamMassEditOperator.Round,
            ParamMassEditOperator.SetRandom,
            ParamMassEditOperator.SetRandomInteger,
            ParamMassEditOperator.CopyField
        ],
        ParamMassEditFieldKind.Text =>
        [
            ParamMassEditOperator.Set,
            ParamMassEditOperator.Prefix,
            ParamMassEditOperator.Suffix,
            ParamMassEditOperator.Replace,
            ParamMassEditOperator.CopyField
        ],
        _ => [ParamMassEditOperator.Set]
    };

    /// <summary>
    /// A step without a field, or without the value its operator needs, is left out of the plan. Text fields can
    /// be set to nothing, so only number fields need a value.
    /// </summary>
    public bool IsComplete(ParamMassEditFieldKind kind)
    {
        if (string.IsNullOrEmpty(Field))
            return false;

        return Operator switch
        {
            ParamMassEditOperator.Round => true,
            ParamMassEditOperator.Replace => Value != "",
            ParamMassEditOperator.SetRandom or ParamMassEditOperator.SetRandomInteger =>
                Value.Trim() != "" && Value2.Trim() != "",
            ParamMassEditOperator.CopyField => Value.Trim() != "",
            _ => kind is not ParamMassEditFieldKind.Number || Value.Trim() != ""
        };
    }
}

/// <summary>
/// A field the matches (or the params in the scope) have. Count is how many of them have it.
/// </summary>
public record ParamMassEditFieldInfo(string Field, string DisplayName, ParamMassEditFieldKind Kind, Type ValueType, int Count);

public record ParamPlannedChange(ParamMassEditMatch Match, string Field, (ParamEditorPseudoColumn, Param.Column) Column,
    object NewValue, string OldText, string NewText);

public record ParamPlannedSkip(ParamMassEditMatch Match, string Reason);

/// <summary>
/// What an edit will do: every field it changes, and the rows it couldn't change
/// </summary>
public class ParamMassEditPlan
{
    public List<ParamPlannedChange> Changes = new();
    public List<ParamPlannedSkip> Skips = new();

    // Rows with at least one change
    public int RowCount;

    // Params with at least one change
    public int ParamCount;

    // Fields the steps leave as they are
    public int Unchanged;
}

/// <summary>
/// Finds rows, works out what the steps change in them, and applies it. The new values are worked out by the
/// script engine's own cell operations (<see cref="MEValueOperation"/>), so a step gives the same result as the
/// matching Command Palette command, type conversion and rounding included.
/// </summary>
public class ParamStructuredMassEditPlanner
{
    public const string IDField = "ID";
    public const string NameField = "Name";

    private readonly ParamEditorView View;

    public ParamStructuredMassEditPlanner(ParamEditorView view)
    {
        View = view;
    }

    #region Fields
    /// <summary>
    /// The column for a field name: the ID and Name pseudo fields, or a field of the param's definition
    /// </summary>
    public static bool TryGetColumn(Param param, string field, out (ParamEditorPseudoColumn, Param.Column) column)
    {
        column = default;

        if (string.IsNullOrEmpty(field))
            return false;

        if (field == IDField)
        {
            column = (ParamEditorPseudoColumn.ID, null);
            return true;
        }

        if (field == NameField)
        {
            column = (ParamEditorPseudoColumn.Name, null);
            return true;
        }

        var col = param?[field];

        if (col == null)
            return false;

        column = (ParamEditorPseudoColumn.None, col);
        return true;
    }

    public static ParamMassEditFieldKind GetKind(Type type)
    {
        if (type == null || type == typeof(byte[]))
            return ParamMassEditFieldKind.Unsupported;

        if (type == typeof(string))
            return ParamMassEditFieldKind.Text;

        return Type.GetTypeCode(type) switch
        {
            TypeCode.Byte or TypeCode.SByte or TypeCode.Int16 or TypeCode.UInt16 or TypeCode.Int32 or TypeCode.UInt32
                or TypeCode.Int64 or TypeCode.UInt64 or TypeCode.Single or TypeCode.Double or TypeCode.Decimal
                or TypeCode.Boolean => ParamMassEditFieldKind.Number,
            _ => ParamMassEditFieldKind.Unsupported
        };
    }

    /// <summary>
    /// The fields of the params, ID and Name first, then in the order the first param that has them lists them.
    /// Count is how many of the params have each field.
    /// </summary>
    public List<ParamMassEditFieldInfo> GetFields(IEnumerable<Param> parameters)
    {
        return GetFields(parameters.Select(p => (p, 1)));
    }

    /// <summary>
    /// The fields of the matches' params. Count is how many of the matches have each field.
    /// </summary>
    public List<ParamMassEditFieldInfo> GetFields(IReadOnlyList<ParamMassEditMatch> matches)
    {
        return GetFields(matches.GroupBy(m => m.Param).Select(g => (g.Key, g.Count())));
    }

    private List<ParamMassEditFieldInfo> GetFields(IEnumerable<(Param Param, int Weight)> parameters)
    {
        var order = new List<string>();
        var info = new Dictionary<string, (string DisplayName, Type Type, int Count)>();

        var total = 0;

        foreach (var (param, weight) in parameters)
        {
            total += weight;

            var annotations = View.GetParamData().GetParamAnnotations(param.AppliedParamdef?.ParamType);

            foreach (var column in param.Columns)
            {
                var name = column.Def.InternalName;

                if (info.TryGetValue(name, out var existing))
                {
                    info[name] = (existing.DisplayName, existing.Type, existing.Count + weight);
                    continue;
                }

                var displayName = View.GetParamData().GetFieldAnnotation(annotations, name)?.Name;

                if (string.IsNullOrWhiteSpace(displayName))
                {
                    displayName = column.Def.DisplayName;
                }

                order.Add(name);
                info[name] = (string.IsNullOrWhiteSpace(displayName) ? name : displayName, column.ValueType, weight);
            }
        }

        var fields = new List<ParamMassEditFieldInfo>
        {
            new(IDField, IDField, ParamMassEditFieldKind.Number, typeof(int), total),
            new(NameField, NameField, ParamMassEditFieldKind.Text, typeof(string), total)
        };

        foreach (var name in order)
        {
            var (displayName, type, count) = info[name];

            fields.Add(new ParamMassEditFieldInfo(name, displayName, GetKind(type), type, count));
        }

        return fields;
    }
    #endregion

    #region Find
    private static readonly Regex IDRangePattern = new(@"^\s*(-?\d+)\s*(?:\.\.|-)\s*(-?\d+)\s*$");

    /// <summary>
    /// Reads "10, 20, 100-199" into single IDs and ranges. Null if a part can't be read.
    /// </summary>
    public static List<(int Low, int High)> ParseIDs(string text)
    {
        var ranges = new List<(int, int)>();

        if (string.IsNullOrWhiteSpace(text))
            return ranges;

        foreach (var part in text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(part, out var single))
            {
                ranges.Add((single, single));
                continue;
            }

            var range = IDRangePattern.Match(part);

            if (range.Success && int.TryParse(range.Groups[1].Value, out var low) &&
                int.TryParse(range.Groups[2].Value, out var high))
            {
                ranges.Add((Math.Min(low, high), Math.Max(low, high)));
                continue;
            }

            return null;
        }

        return ranges;
    }

    public static bool TryParseNumber(string text, out double value)
    {
        text = text?.Trim() ?? "";

        return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
               double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    private static bool TryGetNumber(object value, out double number)
    {
        number = 0;

        if (value == null || value is string || value is byte[])
            return false;

        try
        {
            number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Why the filter can't be used, or null
    /// </summary>
    public static string GetFilterProblem(ParamMassEditFilter filter)
    {
        if (ParseIDs(filter.IDs) == null)
            return LOC.Get("PARAM_StructuredMassEdit_Problem_IDs", filter.IDs);

        foreach (var condition in filter.Conditions)
        {
            if (condition.IsEmpty)
                continue;

            var numeric = condition.Comparison is ParamMassEditComparison.AtLeast or ParamMassEditComparison.AtMost
                or ParamMassEditComparison.Between;

            if (numeric && !TryParseNumber(condition.Value, out _))
                return LOC.Get("PARAM_StructuredMassEdit_Problem_Number", condition.Field, condition.Value);

            if (condition.Comparison is ParamMassEditComparison.Between && !TryParseNumber(condition.Value2, out _))
                return LOC.Get("PARAM_StructuredMassEdit_Problem_Number", condition.Field, condition.Value2);
        }

        return null;
    }

    /// <summary>
    /// The rows of the params that match the filter, in param then row order. When limitRows is given, only those
    /// rows are looked at. The filter must have no problem (<see cref="GetFilterProblem"/>).
    /// </summary>
    public List<ParamMassEditMatch> Find(ParamBank bank, IEnumerable<string> paramKeys, HashSet<Param.Row> limitRows,
        ParamMassEditFilter filter)
    {
        var matches = new List<ParamMassEditMatch>();

        var ids = ParseIDs(filter.IDs) ?? new();
        var name = filter.Name.Trim();
        var conditions = filter.Conditions.Where(e => !e.IsEmpty).ToList();

        foreach (var key in paramKeys)
        {
            if (!bank.Params.TryGetValue(key, out var param))
                continue;

            HashSet<Param.Row> modified = filter.ModifiedOnly ? bank.GetVanillaDiffRows(key) : null;

            // A param without a field a condition asks about has no matches
            var columns = new List<(ParamMassEditCondition, (ParamEditorPseudoColumn, Param.Column))>();
            var hasFields = true;

            foreach (var condition in conditions)
            {
                if (!TryGetColumn(param, condition.Field.Trim(), out var column))
                {
                    hasFields = false;
                    break;
                }

                columns.Add((condition, column));
            }

            if (!hasFields)
                continue;

            foreach (var row in param.Rows)
            {
                if (limitRows != null && !limitRows.Contains(row))
                    continue;

                if (ids.Count > 0 && !ids.Any(r => row.ID >= r.Low && row.ID <= r.High))
                    continue;

                if (name != "" && !IsNameMatch(row.Name ?? "", name, filter.ExactName))
                    continue;

                if (modified != null && !modified.Contains(row))
                    continue;

                if (!columns.All(c => IsConditionMatch(row, c.Item2, c.Item1)))
                    continue;

                matches.Add(new ParamMassEditMatch(key, param, row));
            }
        }

        return matches;
    }

    private static bool IsNameMatch(string rowName, string name, bool exact)
    {
        return exact
            ? string.Equals(rowName, name, StringComparison.OrdinalIgnoreCase)
            : rowName.Contains(name, StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsConditionMatch(Param.Row row, (ParamEditorPseudoColumn, Param.Column) column,
        ParamMassEditCondition condition)
    {
        var value = row.Get(column);
        var text = value.ToParamEditorString();
        var input = condition.Value.Trim();

        switch (condition.Comparison)
        {
            case ParamMassEditComparison.Equals:
                return IsEqual(value, text, input);

            case ParamMassEditComparison.NotEquals:
                return !IsEqual(value, text, input);

            case ParamMassEditComparison.Contains:
                return text.Contains(input, StringComparison.OrdinalIgnoreCase);
        }

        if (!TryGetNumber(value, out var number) || !TryParseNumber(input, out var low))
            return false;

        return condition.Comparison switch
        {
            ParamMassEditComparison.AtLeast => number >= low,
            ParamMassEditComparison.AtMost => number <= low,
            ParamMassEditComparison.Between => TryParseNumber(condition.Value2, out var high) &&
                number >= Math.Min(low, high) && number <= Math.Max(low, high),
            _ => false
        };
    }

    /// <summary>
    /// Numbers are compared as numbers (so 1 equals 1.0), anything else as text, ignoring case
    /// </summary>
    private static bool IsEqual(object value, string text, string input)
    {
        if (TryGetNumber(value, out var number) && TryParseNumber(input, out var wanted))
            return number == wanted;

        return string.Equals(text, input, StringComparison.OrdinalIgnoreCase);
    }
    #endregion

    #region Plan
    /// <summary>
    /// Works out what the steps change in each match. The steps run in order, each seeing what the steps before it
    /// did to the row. A step that can't change a row is skipped for that row and listed with the reason.
    /// </summary>
    public ParamMassEditPlan Plan(IReadOnlyList<ParamMassEditMatch> matches, IReadOnlyList<ParamMassEditStep> steps)
    {
        var plan = new ParamMassEditPlan();

        var changedParams = new HashSet<Param>();

        foreach (var match in matches)
        {
            // The values the steps have given the row so far, by field, in the order first changed
            var pending = new Dictionary<string, ((ParamEditorPseudoColumn, Param.Column) Column, object Value)>();
            var order = new List<string>();

            foreach (var step in steps)
            {
                if (!TryGetColumn(match.Param, step.Field, out var column))
                {
                    plan.Skips.Add(new ParamPlannedSkip(match, LOC.Get("PARAM_StructuredMassEdit_Skip_No_Field", step.Field)));
                    continue;
                }

                var current = pending.TryGetValue(step.Field, out var p) ? p.Value : match.Row.Get(column);

                object result;

                try
                {
                    result = Compute(step, current, match, pending);
                }
                catch (Exception e)
                {
                    var reason = e.InnerException?.Message ?? e.Message;

                    plan.Skips.Add(new ParamPlannedSkip(match,
                        LOC.Get("PARAM_StructuredMassEdit_Skip_Failed", step.Field, reason)));
                    continue;
                }

                if (result == null)
                {
                    plan.Skips.Add(new ParamPlannedSkip(match,
                        LOC.Get("PARAM_StructuredMassEdit_Skip_Failed", step.Field, LOC.Get("PARAM_StructuredMassEdit_Skip_No_Value"))));
                    continue;
                }

                if (!pending.ContainsKey(step.Field))
                {
                    order.Add(step.Field);
                }

                pending[step.Field] = (column, result);
            }

            var rowChanged = false;

            foreach (var field in order)
            {
                var (column, value) = pending[field];
                var old = match.Row.Get(column);

                if (IsSame(old, value))
                {
                    plan.Unchanged++;
                    continue;
                }

                plan.Changes.Add(new ParamPlannedChange(match, field, column, value, old.ToParamEditorString(),
                    value.ToParamEditorString()));

                rowChanged = true;
            }

            if (rowChanged)
            {
                plan.RowCount++;
                changedParams.Add(match.Param);
            }
        }

        plan.ParamCount = changedParams.Count;

        return plan;
    }

    private static bool IsSame(object a, object b)
    {
        if (a is byte[] x && b is byte[] y)
            return ParamUtils.ByteArrayEquals(x, y);

        return Equals(a, b);
    }

    /// <summary>
    /// The value the step gives the field, through the script engine's cell operation for it
    /// </summary>
    private object Compute(ParamMassEditStep step, object current, ParamMassEditMatch match,
        Dictionary<string, ((ParamEditorPseudoColumn, Param.Column) Column, object Value)> pending)
    {
        var ops = View.MassEdit.FieldOps.operations;

        object Run(string op, params string[] args) => ops[op].Item3(current, args);

        var value = step.Value;

        return step.Operator switch
        {
            ParamMassEditOperator.Set => Run("=", value),
            ParamMassEditOperator.Add => Run("+", value.Trim()),
            ParamMassEditOperator.Subtract => Run("-", value.Trim()),
            ParamMassEditOperator.MultiplyBy => Run("*", value.Trim()),
            ParamMassEditOperator.DivideBy => Run("/", value.Trim()),
            ParamMassEditOperator.AtLeast => Run("max", value.Trim()),
            ParamMassEditOperator.AtMost => Run("min", value.Trim()),
            ParamMassEditOperator.Round => Run("round", value.Trim() == "" ? "0" : value.Trim()),
            ParamMassEditOperator.SetRandom => Run("=", GetRandom(step, false)),
            ParamMassEditOperator.SetRandomInteger => Run("=", GetRandom(step, true)),
            ParamMassEditOperator.CopyField => Run("=", GetFieldValue(match, value.Trim(), pending)),
            ParamMassEditOperator.Prefix => Run("prepend", value),
            ParamMassEditOperator.Suffix => current is string text
                ? text + value
                : Run("=", current.ToParamEditorString() + value),
            ParamMassEditOperator.Replace => Run("replace", value, step.Value2),
            _ => null
        };
    }

    private static string GetRandom(ParamMassEditStep step, bool integer)
    {
        if (!TryParseNumber(step.Value, out var low) || !TryParseNumber(step.Value2, out var high))
            throw new Exception(LOC.Get("PARAM_StructuredMassEdit_Skip_Random_Range"));

        var min = Math.Min(low, high);
        var max = Math.Max(low, high);

        if (integer)
        {
            var result = Random.Shared.NextInt64((long)Math.Ceiling(min), (long)Math.Floor(max) + 1);

            return result.ToString(CultureInfo.CurrentCulture);
        }

        return (min + Random.Shared.NextDouble() * (max - min)).ToString("R", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// The other field's value, as the steps before have left it
    /// </summary>
    private static string GetFieldValue(ParamMassEditMatch match, string field,
        Dictionary<string, ((ParamEditorPseudoColumn, Param.Column) Column, object Value)> pending)
    {
        if (pending.TryGetValue(field, out var p))
            return p.Value.ToParamEditorString();

        if (!TryGetColumn(match.Param, field, out var column))
            throw new Exception(LOC.Get("PARAM_StructuredMassEdit_Skip_No_Source_Field", field));

        return match.Row.Get(column).ToParamEditorString();
    }
    #endregion

    #region Apply
    /// <summary>
    /// Applies the plan as one undoable step. Returns the number of fields changed, or -1 if the editor refused it
    /// (while saving, for example).
    /// </summary>
    public int ApplyEdit(ParamMassEditPlan plan)
    {
        var actions = new List<EditorAction>();

        foreach (var change in plan.Changes)
        {
            actions.AppendParamEditAction(change.Match.Row, change.Column, change.NewValue);
        }

        if (actions.Count == 0)
            return 0;

        var action = new CompoundAction(actions)
        {
            DisplayName = LOC.Get("PARAM_StructuredMassEdit_Action_Edit", actions.Count, plan.RowCount)
        };

        if (!View.Editor.ActionManager.ExecuteAction(action))
            return -1;

        View.GetParamData().RefreshParamDifferenceCacheTask();

        return actions.Count;
    }

    /// <summary>
    /// Deletes the matches as one undoable step. Returns the number of rows deleted, or -1 if the editor refused it.
    /// </summary>
    public int ApplyDelete(IReadOnlyList<ParamMassEditMatch> matches)
    {
        var actions = new List<EditorAction>();
        var count = 0;

        foreach (var group in matches.GroupBy(m => m.Param))
        {
            var param = group.Key;

            // Only rows still in the param: a row that is gone would make the delete remove index -1
            var rows = group.Select(m => m.Row)
                .Where(r => r != null && param.IndexOfRow(r) >= 0)
                .Distinct()
                .ToList();

            if (rows.Count == 0)
                continue;

            actions.Add(new DeleteParamsAction(View.Editor, param, rows));
            count += rows.Count;
        }

        if (actions.Count == 0)
            return 0;

        var action = new CompoundAction(actions)
        {
            DisplayName = LOC.Get("PARAM_StructuredMassEdit_Action_Delete", count)
        };

        if (!View.Editor.ActionManager.ExecuteAction(action))
            return -1;

        View.GetParamData().RefreshParamDifferenceCacheTask();

        return count;
    }
    #endregion
}
