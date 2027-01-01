using Andre.Formats;
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.ParamEditor;
using System.Reflection;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// What a map object refers to, for the shared reference layer (<see cref="RefUi"/>): its entity ID and entity
/// group IDs, its model, the param rows of its model (ER, AC6), and every field the map meta tags as a reference
/// (ParamRef, FmgRef, EsdRef Talk, ParticleAlias, SoundAlias, EventFlagAlias). Only what the meta states is linked.
/// </summary>
public static class MapEntityRefs
{
    /// <summary>The MSB's own name for the entity group IDs a part belongs to</summary>
    public const string EntityGroupField = "EntityGroupIDs";

    // A menu redraws each frame, so an object's references are kept for a moment
    private static Entity CachedEntity;
    private static double CachedTime;
    private static List<RefTarget> Cached = new();

    /// <summary>Every reference of a map object (empty for none)</summary>
    public static List<RefTarget> For(ProjectEntry project, Entity ent)
    {
        var now = ImGui.GetTime();
        if (ent == CachedEntity && now - CachedTime < 0.5)
            return Cached;

        CachedEntity = ent;
        CachedTime = now;
        Cached = Build(project, ent);
        return Cached;
    }

    private static List<RefTarget> Build(ProjectEntry project, Entity ent)
    {
        var list = new List<RefTarget>();
        var obj = ent?.WrappedObject;
        if (obj == null || obj is Param.Row || obj is MergedParamRow)
            return list;

        var mapName = ent.Container?.Name;

        try
        {
            // The entity ID: where EMEVD uses it, and viewing it in the map
            if (MsbEntityIds.TryGet(obj, out var entityId) && entityId > 0)
                list.Add(RefTarget.Entity(entityId, mapName));

            // The model it places
            if (ModelTarget(ent) is { } model)
                list.Add(model);

            list.AddRange(PropInfo_ParamJumps.GetModelParamRefs(project, ent));

            // Every field the meta tags as a reference
            var meta = project.Handler.MapData?.Meta;
            if (meta != null)
            {
                var matcher = new MsbQueryMatcher(project);
                foreach (var field in matcher.GetFields(obj))
                {
                    if (field.Property == null || field.Owner == null)
                        continue;

                    var fieldMeta = meta.GetFieldMeta(field.Property.Name, field.Owner.GetType());
                    list.AddRange(ForField(project, fieldMeta, field.Property.Name, field.Value, mapName, skipEntityId: true));
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(MapEntityRefs), LOC.Get("REF_WLD_Map_Refs_Failed", ent.Name), e);
        }

        return list.Where(t => !t.IsEmptyValue).Distinct().ToList();
    }

    /// <summary>
    /// The model a part places, for the Model Editor: characters and assets (map pieces are opened with their map, which
    /// a model reference can't carry yet)
    /// </summary>
    public static RefTarget? ModelTarget(Entity ent)
    {
        var modelName = ent.GetPropertyValue<string>("ModelName");
        if (string.IsNullOrEmpty(modelName))
            return null;

        if (EntityHelper.IsPartEnemy(ent) || EntityHelper.IsPartDummyEnemy(ent))
            return RefTarget.Model(modelName, "Character");

        if (EntityHelper.IsPartAsset(ent) || EntityHelper.IsPartDummyAsset(ent))
            return RefTarget.Model(modelName, "Asset");

        return null;
    }

    /// <summary>
    /// What one field's value refers to, by its meta. The entity ID field itself is left out when
    /// <paramref name="skipEntityId"/> is set (the object's own ID is added once by <see cref="For"/>).
    /// </summary>
    public static List<RefTarget> ForField(ProjectEntry project, MapEntityPropertyFieldMeta fieldMeta, string propertyName,
        object value, string mapName, bool skipEntityId = false)
    {
        var list = new List<RefTarget>();
        if (!TryLong(value, out var number))
            return list;

        if (propertyName == EntityGroupField && number > 0)
            list.Add(RefTarget.Entity(number, mapName));

        if (fieldMeta == null || fieldMeta.IsEmpty)
            return list;

        if (fieldMeta.EntityIdentifierProperty && !skipEntityId && number > 0)
            list.Add(RefTarget.Entity(number, mapName));

        if (fieldMeta.ParamRef.Count > 0)
            list.AddRange(ParamRows(project, ParamNames(fieldMeta, mapName), value, number));

        foreach (var fmg in fieldMeta.FmgRef)
        {
            if (!string.IsNullOrEmpty(fmg.fmg) && number > 0)
                list.Add(RefTarget.Text(fmg.fmg, number));
        }

        if (fieldMeta.EsdRef == EsdReferenceHelper.TalkRef && number > 0)
            list.Add(RefTarget.EsdTalk(number));

        if (fieldMeta.ShowParticleList && number > 0)
            list.Add(RefTarget.Fx(number));

        if (fieldMeta.ShowSoundList && number > 0)
            list.Add(RefTarget.Sound(number));

        if (fieldMeta.ShowEventFlagList && number > 0)
            list.Add(RefTarget.Flag(number));

        return list;
    }

    /// <summary>
    /// The params a ParamRef field refers to, with the map-specific params of DS1 (bank params) and DS2 (map and object
    /// instance params) named for the map, as the Properties window names them
    /// </summary>
    public static List<string> ParamNames(MapEntityPropertyFieldMeta fieldMeta, string mapName)
    {
        var names = new List<string>();
        foreach (var pRef in fieldMeta.ParamRef)
        {
            switch (fieldMeta.SpecialHandling)
            {
                case "ObjectInstanceParam":
                    if (mapName != null)
                        names.AddRange(MapEditorDecorations.DS2_ObjectInstanceParams.Select(p => $"{p}_{mapName}".ToLower()));
                    break;
                case "BankParam":
                    if (mapName is { Length: >= 3 })
                    {
                        var prefix = mapName == "m15_01_00_00" ? "m51_1" : mapName.Substring(0, 3);
                        names.Add($"{prefix}_{pRef.ParamName}");
                    }
                    break;
                case "MapParam":
                    if (mapName != null)
                        names.Add($"{pRef.ParamName}_{mapName}");
                    break;
                default:
                    names.Add(pRef.ParamName);
                    break;
            }
        }

        return names.Distinct().ToList();
    }

    /// <summary>The rows a value is in the params, resolved as the Properties window resolves them</summary>
    public static List<RefTarget> ParamRows(ProjectEntry project, List<string> paramNames, object value, long number)
    {
        var list = new List<RefTarget>();
        var bank = project.Handler.ParamData?.PrimaryBank?.Params;
        if (bank == null)
            return list;

        var names = paramNames.Where(bank.ContainsKey).ToList();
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

        // A value with no row yet can still be searched for
        if (list.Count == 0 && number > 0)
            list.Add(RefTarget.Row(names[0], number));

        return list;
    }

    /// <summary>A "Find Usages" item for each reference, for menus that already go to them their own way</summary>
    public static bool FindUsagesItems(ProjectEntry project, IEnumerable<RefTarget> targets)
    {
        return RefUi.FindUsagesItems(project, targets);
    }

    public static bool TryLong(object value, out long result)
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
