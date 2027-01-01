using Andre.Formats;
using StudioCore.Editors.ParamEditor;
using System.Globalization;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in params: every field whose metadata says it holds this kind of reference (a row of the param, an FMG
/// entry, an event flag, an FX, a sound, a cutscene), with the field's offset and condition applied. Runs on the main
/// thread, as params are edited there (a few tens of milliseconds on ER's params).
/// </summary>
public sealed class ParamUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_Source_Params");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (project.Handler.ParamData?.PrimaryBank?.Params == null)
            return false;

        return t.Kind is RefKind.ParamRow or RefKind.Text or RefKind.EventFlag or RefKind.Fx or RefKind.Sound or RefKind.Cutscene;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var data = project.Handler.ParamData;
        var bank = data.PrimaryBank;

        // A param row reference holds the row ID less the referenced param's fixed offset
        var fixedOffset = 0;
        if (t.Kind == RefKind.ParamRow && bank.Params.TryGetValue(t.Sub, out var targetParam) && targetParam?.AppliedParamdef != null)
            fixedOffset = data.GetParamMeta(targetParam.AppliedParamdef)?.FixedOffset ?? 0;

        foreach (var (name, param) in bank.Params)
        {
            if (param?.AppliedParamdef == null)
                continue;

            var meta = data.GetParamMeta(param.AppliedParamdef);
            var checks = new List<(Param.Column Column, long Expected, string Condition, string ConditionValue)>();

            foreach (var col in param.Columns)
            {
                var fm = data.GetParamFieldMeta(meta, col.Def);
                if (fm == null)
                    continue;

                switch (t.Kind)
                {
                    case RefKind.ParamRow when fm.RefTypes != null:
                        foreach (var r in fm.RefTypes.Where(r => r.ParamName == t.Sub))
                            checks.Add((col, t.Id - r.Offset - fixedOffset, r.ConditionField, r.ConditionField != null ? r.ConditionValue.ToString(CultureInfo.InvariantCulture) : null));
                        break;
                    case RefKind.Text when fm.FmgRef != null:
                        foreach (var r in fm.FmgRef.Where(r => r.fmg == t.Sub))
                            checks.Add((col, t.Id - r.offset, r.conditionField, r.conditionField != null ? r.conditionValue.ToString(CultureInfo.InvariantCulture) : null));
                        break;
                    case RefKind.EventFlag when fm.ShowFlagEnumList:
                        checks.Add((col, t.Id, string.IsNullOrEmpty(fm.FlagAliasEnum_ConditionalField) ? null : fm.FlagAliasEnum_ConditionalField,
                            fm.FlagAliasEnum_ConditionalValue));
                        break;
                    case RefKind.Fx when fm.ShowParticleEnumList:
                    case RefKind.Sound when fm.ShowSoundEnumList:
                    case RefKind.Cutscene when fm.ShowCutsceneEnumList:
                        checks.Add((col, t.Id, null, null));
                        break;
                }
            }

            if (checks.Count == 0)
                continue;

            foreach (var row in param.Rows)
            {
                foreach (var (col, expected, condField, condValue) in checks)
                {
                    if (!TryLong(col.GetValue(row), out var v) || v != expected)
                        continue;

                    if (condField != null && !ConditionHolds(row, condField, condValue))
                        continue;

                    var paramName = name;
                    var rowId = row.ID;
                    var location = string.IsNullOrWhiteSpace(row.Name)
                        ? LOC.Get("REF_Usage_Param_Row", paramName, rowId)
                        : LOC.Get("REF_Usage_Param_Row_Named", paramName, rowId, row.Name);
                    report(new RefUsage(Name, location, col.Def.InternalName,
                        () => RefNav.Send("param", "select", "-1", paramName, RefNav.N(rowId))));
                }
            }
        }

        return null;
    }

    private static bool ConditionHolds(Param.Row row, string field, string value)
    {
        if (row[field] is not { } cell)
            return false;

        return TryLong(cell.Value, out var v) && long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var want) && v == want;
    }

    private static bool TryLong(object value, out long result)
    {
        result = 0;
        switch (value)
        {
            case null:
                return false;
            case byte b: result = b; return true;
            case sbyte sb: result = sb; return true;
            case short s: result = s; return true;
            case ushort us: result = us; return true;
            case int i: result = i; return true;
            case uint ui: result = ui; return true;
            case long l: result = l; return true;
            case ulong ul when ul <= long.MaxValue: result = (long)ul; return true;
            default:
                return false;
        }
    }
}
