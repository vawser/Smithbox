using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Writes the name of the collision under a part into its Part Names [2] and [4]. Offered for parts whose Part Names
/// holds six entries (the field decides, not the game). The collision is found by casting a ray straight down from
/// just above the part's position against the player collision (h, else l) of the part's map.
/// </summary>
public class AssignCollisionBelowAction
{
    public MapEditorView View;
    public ProjectEntry Project;

    /// <summary>The Part Names entries the collision is written to.</summary>
    private static readonly int[] TargetSlots = { 2, 4 };

    private const int PartNamesLength = 6;

    /// <summary>How far above the part's position the ray starts, so a part resting on the floor still finds it.</summary>
    private const float RayStartHeight = 0.5f;

    /// <summary>How far down the ray looks.</summary>
    private const float RayMaxDistance = 1000f;

    public AssignCollisionBelowAction(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>
    /// Context Menu
    /// </summary>
    public void OnContext(Entity ent)
    {
        if (!IsTarget(ent))
            return;

        if (ImGui.Selectable(LOC.Get("MAP_AssignCollisionBelow")))
        {
            Apply();
        }
        GUI.Tooltip(LOC.Get("MAP_AssignCollisionBelow_TT"));

        ImGui.Separator();
    }

    /// <summary>A part (not a collision) whose Part Names has six entries.</summary>
    private static bool IsTarget(Entity ent)
    {
        if (ent is not MsbEntity || !EntityHelper.IsPart(ent)
            || EntityHelper.IsPartCollision(ent) || EntityHelper.IsPartConnectCollision(ent))
            return false;

        return GetPartNamesProperty(ent) != null;
    }

    private static PropertyInfo GetPartNamesProperty(Entity ent)
    {
        var prop = ent.WrappedObject?.GetType().GetProperty("PartNames");

        if (prop == null || prop.PropertyType != typeof(string[]))
            return null;

        return prop.GetValue(ent.WrappedObject) is string[] { Length: PartNamesLength } ? prop : null;
    }

    /// <summary>
    /// Effect: for each selected part that qualifies, sets Part Names [2] and [4] to the collision under it, as one
    /// undoable change.
    /// </summary>
    public void Apply()
    {
        var targets = View.ViewportSelection.GetFilteredSelection<MsbEntity>()
            .Where(IsTarget)
            .ToList();

        if (targets.Count == 0)
        {
            Smithbox.LogError<AssignCollisionBelowAction>("No part with six Part Names is selected.");
            return;
        }

        var collisions = new Dictionary<MapContainer, FirstPersonCollisionSet>();
        var actions = new List<ViewportAction>();
        var missing = new List<string>();

        foreach (var part in targets)
        {
            if (part.Container is not MapContainer map)
            {
                missing.Add(part.Name);
                continue;
            }

            if (!collisions.TryGetValue(map, out var set))
            {
                set = ReadMapCollision(map);
                collisions[map] = set;
            }

            var origin = part.GetWorldMatrix().Translation + Vector3.UnitY * RayStartHeight;

            if (!set.RayCast(origin, -Vector3.UnitY, RayMaxDistance, out var hit) || string.IsNullOrEmpty(hit.Mesh?.PartName))
            {
                missing.Add(part.Name);
                continue;
            }

            var prop = GetPartNamesProperty(part);
            var names = (string[])prop.GetValue(part.WrappedObject);

            if (TargetSlots.All(i => names[i] == hit.Mesh.PartName))
                continue;

            var action = new PropChangeAction(part, part.WrappedObject);

            foreach (var slot in TargetSlots)
                action.AddPropertyChange(prop, hit.Mesh.PartName, slot);

            actions.Add(action);

            Smithbox.Log<AssignCollisionBelowAction>($"{part.Name}: Part Names [2] and [4] set to {hit.Mesh.PartName}.");
        }

        if (actions.Count > 0)
        {
            View.ViewportActionManager.ExecuteAction(new ViewportCompoundAction(actions));
        }

        if (missing.Count > 0)
        {
            Smithbox.LogError<AssignCollisionBelowAction>(
                $"No collision found below: {string.Join(", ", missing)}. The map's collision may not be loaded.");
        }

        View.DelayPicking();
    }

    /// <summary>
    /// The player collision of a map, placed in the world: the collision bank's document where it has one (it may
    /// hold Collision Editor edits), else the game file; high collision, else low.
    /// </summary>
    private FirstPersonCollisionSet ReadMapCollision(MapContainer map)
    {
        var set = new FirstPersonCollisionSet();
        var game = Project.Descriptor.ProjectType.ToString();
        var bank = View.HavokCollisionBank;
        var readFile = MakeFileReader();
        var binders = new Dictionary<string, FirstPersonCollisionReader.MapBinder>(StringComparer.OrdinalIgnoreCase);

        void Error(string message) => Smithbox.Log<AssignCollisionBelowAction>(message);

        foreach (var obj in map.Objects)
        {
            if (obj is not MsbEntity collision || !collision.HasTransform || !EntityHelper.IsPartCollision(collision))
                continue;

            var mapId = collision.MapID;
            var modelName = collision.GetPropertyValue("ModelName") as string;

            if (string.IsNullOrEmpty(mapId) || string.IsNullOrEmpty(modelName) || modelName.Length < 2)
                continue;

            if (!IsPlayerCollision(collision, game))
                continue;

            var bankNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var name in bank.GetMapCollisionNames(mapId))
                bankNames.TryAdd(FirstPersonCollisionReader.NormalizeName(name), name);

            List<Vector3> local = null;

            foreach (var type in new[] { "h", "l" })
            {
                local = ReadTriangles(game, mapId, modelName, type, bankNames, binders, readFile, Error);

                if (local is { Count: > 0 })
                    break;
            }

            if (local is not { Count: > 0 })
                continue;

            var world = collision.GetWorldMatrix();

            set.Add(new FirstPersonMesh
            {
                Kind = FirstPersonMeshKind.Map,
                MapId = mapId,
                PartName = collision.Name,
                Source = $"collisionBelow|{mapId}|{collision.Name}",
                World = world,
                Tree = new FirstPersonTriangleTree(FirstPersonCollisionReader.Place(local, world))
            });
        }

        return set;
    }

    private List<Vector3> ReadTriangles(string game, string mapId, string modelName, string type,
        Dictionary<string, string> bankNames, Dictionary<string, FirstPersonCollisionReader.MapBinder> binders,
        Func<string, byte[]> readFile, Action<string> error)
    {
        try
        {
            var (path, entryName) = FirstPersonCollisionReader.MapCollisionSource(game, mapId, modelName, type);
            var fileName = FirstPersonCollisionReader.NormalizeName(entryName ?? path);

            // The bank's document, with any Collision Editor edits
            if (bankNames.TryGetValue(fileName, out var bankName)
                && View.HavokCollisionBank.PeekEditableDocument(bankName) is { } document)
            {
                return FirstPersonCollisionReader.TrianglesOf(document, fileName, error);
            }

            // DES and DS1 keep each map collision file loose
            if (entryName == null)
                return FirstPersonCollisionReader.ReadCollisionFile(readFile, game, path, Array.Empty<string>(), error);

            if (!binders.TryGetValue(path, out var binder))
            {
                binder = FirstPersonCollisionReader.MapBinder.ReadAt(readFile, game, path);
                binders[path] = binder;
            }

            return binder?.ReadTriangles(fileName, error);
        }
        catch (Exception e)
        {
            error($"{mapId} {modelName} ({type}): {e.Message}");
            return null;
        }
    }

    /// <summary>Whether a collision part is the one the player stands on. A part without the field counts.</summary>
    private static bool IsPlayerCollision(MsbEntity entity, string game)
    {
        try
        {
            var value = entity.GetPropertyValue("HitFilterID");

            return value == null || FirstPersonCollisionReader.IsPlayerHitFilter(game, Convert.ToInt32(value));
        }
        catch
        {
            return true;
        }
    }

    /// <summary>Reads project files through the VFS, the mod's copy first.</summary>
    private Func<string, byte[]> MakeFileReader()
    {
        var vfs = Project.VFS;

        return path =>
        {
            try
            {
                if (vfs.ProjectFS.FileExists(path))
                    return vfs.ProjectFS.ReadFile(path)?.ToArray();

                return vfs.FS.FileExists(path) ? vfs.FS.ReadFile(path)?.ToArray() : null;
            }
            catch
            {
                return null;
            }
        };
    }
}
