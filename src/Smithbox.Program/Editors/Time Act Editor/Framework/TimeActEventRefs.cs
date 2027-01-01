#nullable enable
using Andre.Formats;
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.ParamEditor;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.TimeActEditor;

/// <summary>
/// What the parameters of a time act event refer to, for the shared reference layer (<see cref="RefUi"/>): only what
/// the TAE meta states. A ParamRef field is a row of those params, a BehaviorRef field the BehaviorParam rows the
/// judge ID picks (and the row each of those rows' refId points to, by the param meta of BehaviorParam), a Particles
/// alias an FX, a Sounds alias a sound. Used by the graph, the properties and the viewport alike.
/// </summary>
public static class TimeActEventRefs
{
    // The behavior rows a judge ID picks can be many (one per NPC variation); more than this are left to the properties
    private const int MaxBehaviorRows = 8;

    /// <summary>Every reference of an event, parameter by parameter, in the order of its parameters</summary>
    public static List<RefTarget> ForEvent(TimeActEditorView view, TAE.Event? ev)
    {
        var list = new List<RefTarget>();
        if (ev?.Parameters == null || view.Project.Handler.TimeActData is not { } data)
            return list;

        foreach (var parameter in ev.Parameters.Template.Values)
        {
            if (data.GetFieldMeta(ev, parameter.Name) is not { } meta)
                continue;

            list.AddRange(ForParameter(view, ev, parameter.Name, meta));
        }

        return list.Where(t => !t.IsEmptyValue).Distinct().ToList();
    }

    /// <summary>
    /// The default target for an event: its first behavior row, else its first reference. None when it has none.
    /// </summary>
    public static RefTarget Primary(TimeActEditorView view, TAE.Event? ev)
    {
        if (ev?.Parameters != null && view.Project.Handler.TimeActData is { } data)
        {
            foreach (var parameter in ev.Parameters.Template.Values)
            {
                if (data.GetFieldMeta(ev, parameter.Name) is { BehaviorRef.Length: > 0 } meta &&
                    ForParameter(view, ev, parameter.Name, meta).FirstOrDefault(t => !t.IsEmptyValue) is { IsNone: false } behavior)
                    return behavior;
            }
        }

        var refs = ForEvent(view, ev);
        return refs.Count > 0 ? refs[0] : default;
    }

    /// <summary>The references of one parameter of an event</summary>
    public static List<RefTarget> ForParameter(TimeActEditorView view, TAE.Event ev, string key, TimeActField meta)
    {
        var list = new List<RefTarget>();
        object value;
        try
        {
            value = ev.Parameters[key];
        }
        catch
        {
            return list;
        }

        if (!TryLong(value, out var number))
            return list;

        if (!string.IsNullOrEmpty(meta.BehaviorRef))
            list.AddRange(BehaviorRefs(view, ev, number, meta.BehaviorRef.Equals("Common", StringComparison.OrdinalIgnoreCase)));

        if (!string.IsNullOrEmpty(meta.ParamRef))
            list.AddRange(ParamRefs(view.Project, meta.ParamRef, value, number));

        if (meta.Alias == nameof(ProjectAliasType.Particles) && FxReferenceHelper.TryGetId(value, out var fx))
            list.Add(RefTarget.Fx(fx));

        if (meta.Alias == nameof(ProjectAliasType.Sounds) && SoundReferenceHelper.TryGetId(value, out _) && number > 0)
            list.Add(RefTarget.Sound(number));

        return list;
    }

    /// <summary>The rows a ParamRef field's value is, resolved as the properties resolve them (offsets, fixed offsets)</summary>
    public static List<RefTarget> ParamRefs(ProjectEntry project, string paramRef, object value, long number)
    {
        var list = new List<RefTarget>();
        var bank = project.Handler.ParamData?.PrimaryBank?.Params;
        if (bank == null)
            return list;

        var names = paramRef.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(bank.ContainsKey)
            .ToList();
        if (names.Count == 0)
            return list;

        if (project.Handler.ParamEditor?.ViewHandler?.ActiveView is { } paramView)
        {
            var refs = names.Select(n => new ParamRef(null, n)).ToList();
            foreach (var (param, row, _) in ParamReferenceResolver.ResolveParamReferences(paramView, refs, "", null, value))
            {
                if (row != null)
                    list.Add(RefTarget.Row(param, row.ID));
            }
        }

        // A value with no row yet is still worth a usage search, under the first param it can be
        if (list.Count == 0 && number > 0)
            list.Add(RefTarget.Row(names[0], number));

        return list;
    }

    /// <summary>
    /// The BehaviorParam rows a judge ID picks (best first), each followed by the row its refId points to, as the
    /// param meta of BehaviorParam gives it (AtkParam, Bullet, SpEffectParam by refType).
    /// </summary>
    public static List<RefTarget> BehaviorRefs(TimeActEditorView view, TAE.Event ev, long judge, bool common)
    {
        var list = new List<RefTarget>();
        if (view.Selection.SelectedTimeActContainerWrapper is not { } source)
            return list;

        var paramName = TimeActEventResolver.GetBehaviorParamName(source.Name);
        var rows = view.Playback.EventDisplay.GetBehaviorRows(ev, source.Name, judge, common);

        var behaviorRows = rows.Take(MaxBehaviorRows).ToList();
        foreach (var row in behaviorRows)
            list.Add(RefTarget.Row(paramName, row.ID));

        foreach (var row in behaviorRows)
            list.AddRange(RowFieldRefs(view.Project, paramName, row, "refId"));

        return list;
    }

    /// <summary>The rows one field of a param row refers to, by the param meta of that field (its conditions applied)</summary>
    public static List<RefTarget> RowFieldRefs(ProjectEntry project, string paramName, Param.Row row, string field)
    {
        var list = new List<RefTarget>();
        var data = project.Handler.ParamData;
        if (data?.PrimaryBank?.Params is not { } bank || !bank.TryGetValue(paramName, out var param) ||
            param?.AppliedParamdef == null || project.Handler.ParamEditor?.ViewHandler?.ActiveView is not { } paramView)
            return list;

        if (row[field] is not { } cell)
            return list;

        var meta = data.GetParamMeta(param.AppliedParamdef);
        var fieldMeta = data.GetParamFieldMeta(meta, cell.Def);
        if (fieldMeta?.RefTypes == null || fieldMeta.RefTypes.Count == 0)
            return list;

        foreach (var (refParam, refRow, _) in ParamReferenceResolver.ResolveParamReferences(paramView, fieldMeta.RefTypes, "", row, cell.Value))
        {
            if (refRow != null)
                list.Add(RefTarget.Row(refParam, refRow.ID));
        }

        return list;
    }

    /// <summary>
    /// A tooltip for an event in the graph or viewport: its name, what it refers to, and what the mouse does there
    /// </summary>
    public static void Tooltip(ProjectEntry project, string eventName, IReadOnlyList<RefTarget> refs, string hint)
    {
        ImGui.BeginTooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 30f);
        ImGui.TextUnformatted(eventName);

        foreach (var t in refs.Take(8))
            ImGui.TextUnformatted(RefNames.LabelWithName(project, t));

        if (refs.Count > 8)
            ImGui.TextDisabled(LOC.Get("REF_WLD_More_Refs", refs.Count - 8));

        if (refs.Count > 0 && !string.IsNullOrEmpty(hint))
            ImGui.TextDisabled(hint);

        ImGui.PopTextWrapPos();
        ImGui.EndTooltip();
    }

    /// <summary>
    /// A "Find Usages" item for each reference, for menus that already go to the references in their own way. Returns
    /// whether anything was drawn.
    /// </summary>
    public static bool FindUsagesItems(ProjectEntry project, IEnumerable<RefTarget> targets)
    {
        return RefUi.FindUsagesItems(project, targets);
    }

    public static bool TryLong(object? value, out long result)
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
