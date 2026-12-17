using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>An MSB object with an entity ID: its name, its MSB type (Enemy, Asset, SpawnPoint…) and its section (Part, Region, Event)</summary>
public record struct EmevdMapEntity(long Id, string Name, string Type, string Section)
{
    /// <summary>"Part: Enemy", for kind lists</summary>
    public string Kind => string.IsNullOrEmpty(Section) ? Type : $"{Section}: {Type}";

    /// <summary>An enemy of any game: Enemy, DummyEnemy (DS2 enemies are generator params, not MSB parts)</summary>
    public bool IsEnemy => Type.Contains("Enemy", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// The entities of a map loaded in the Map Editor, for the role picker and the Templates tool's entity filter
/// (Claude/Documentation/EMEVD and ESD.md §1.4). Null while the map isn't loaded: nothing is read from disk here.
/// </summary>
public static class EmevdMapEntities
{
    public static List<EmevdMapEntity> Read(ProjectEntry project, string map)
    {
        if (map == null)
            return null;

        var maps = project?.Handler.MapData?.PrimaryBank?.Maps;
        var container = maps?.FirstOrDefault(e => e.Key.Filename == map).Value?.MapContainer;
        if (container == null)
            return null;

        var list = new List<EmevdMapEntity>();

        foreach (var ent in container.Objects)
        {
            var obj = ent.WrappedObject;
            if (obj == null || !MsbEntityIds.TryGet(obj, out var id) || id <= 0)
                continue;

            var type = obj.GetType();
            // MSB types nest in their section (MSBE.Part.Enemy); a flat one falls back to its base type
            var section = type.DeclaringType?.Name ?? type.BaseType?.Name;
            list.Add(new EmevdMapEntity(id, ent.Name, type.Name, section == nameof(Object) ? null : section));
        }

        return list.OrderBy(e => e.Id).ToList();
    }
}
