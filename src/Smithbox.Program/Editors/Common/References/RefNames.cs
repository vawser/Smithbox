using StudioCore.Editors.EmevdEditor;
using StudioCore.Editors.TextEditor;

namespace StudioCore.Editors.Common;

/// <summary>
/// What a reference's target is called, from the owning editor's data when it is loaded: a param row's name, an FMG
/// entry's text, an entity's name in a map loaded in the Map Editor. Null when it isn't known.
/// </summary>
public static class RefNames
{
    /// <summary>The target's name, or null</summary>
    public static string Name(ProjectEntry project, RefTarget t)
    {
        if (project?.Handler == null || t.IsEmptyValue)
            return null;

        try
        {
            switch (t.Kind)
            {
                case RefKind.ParamRow:
                {
                    var row = FindRow(project, t.Sub, t.Id);
                    return string.IsNullOrWhiteSpace(row?.Name) ? null : row.Name;
                }
                case RefKind.Text:
                {
                    var text = FindText(project, t.Sub, t.Id)?.Entry?.Text;
                    return string.IsNullOrEmpty(text) ? null : Shorten(text);
                }
                case RefKind.Entity when t.Sub != null:
                    return EntityName(project, t.Sub, t.Id);
                case RefKind.EventFlag:
                    return EventFlagDisplay.Summary(project, t.Id);
            }
        }
        catch (Exception e)
        {
            // A name that can't be read is left out rather than breaking the window asking for it
            Smithbox.LogError(typeof(RefNames), LOC.Get("REF_Name_Failed", t.Label), e);
        }

        return null;
    }

    /// <summary>The label with the target's name after it, when known: "SpEffectParam 1234 (Poison)"</summary>
    public static string LabelWithName(ProjectEntry project, RefTarget t)
    {
        var name = Name(project, t);
        return name == null ? t.Label : $"{t.Label} — {name}";
    }

    /// <summary>A row of the primary param bank, or null</summary>
    public static Andre.Formats.Param.Row FindRow(ProjectEntry project, string param, long id)
    {
        var bank = project?.Handler?.ParamData?.PrimaryBank;
        if (bank?.Params == null || param == null || id < int.MinValue || id > int.MaxValue
            || !bank.Params.TryGetValue(param, out var p))
            return null;

        return p[(int)id];
    }

    /// <summary>An FMG entry (with its container, for text/select), or null when the Text Editor isn't ready</summary>
    public static TextResult FindText(ProjectEntry project, string fmg, long id)
    {
        var view = project?.Handler?.TextEditor?.ViewHandler?.ActiveView;
        if (view == null || fmg == null || id < 0 || id > int.MaxValue)
            return null;

        return TextFinder.GetTextResult(view, fmg, (int)id);
    }

    // Entity names by map, from the maps loaded in the Map Editor, read again at most once a second
    private static readonly Dictionary<string, (double Time, Dictionary<long, EmevdMapEntity> ById)> EntityCache = new();

    /// <summary>The name of the entity with an ID in a map loaded in the Map Editor, or null</summary>
    public static string EntityName(ProjectEntry project, string map, long id)
    {
        var now = Hexa.NET.ImGui.ImGui.GetTime();
        var key = $"{project.GetHashCode()}:{map}";
        if (!EntityCache.TryGetValue(key, out var cached) || now - cached.Time > 1.0)
        {
            var byId = new Dictionary<long, EmevdMapEntity>();
            foreach (var e in EmevdMapEntities.Read(project, map) ?? new())
                byId.TryAdd(e.Id, e);
            cached = (now, byId);
            EntityCache[key] = cached;
        }

        return cached.ById.TryGetValue(id, out var entity) ? $"{entity.Name} ({entity.Type})" : null;
    }

    private static string Shorten(string text)
    {
        var oneLine = text.Replace("\r", "").Replace('\n', ' ');
        return oneLine.Length > 60 ? oneLine[..57] + "..." : oneLine;
    }
}
