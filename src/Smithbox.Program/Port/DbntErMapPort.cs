using SoulsFormats;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;

namespace StudioCore.Port;

/// <summary>
/// A whole DB_NT (The Duskbloods network test) map into an existing ER map: the NR -> ER port's stages
/// (<see cref="NrErMapPort"/>) with DB_NT as the source game (<see cref="ErNrGame.DB_NT"/>: its own Havok layout,
/// Switch 2 textures, relative asset entry names, params in gameparam_nt). DB_NT maps are almost all assets, many of
/// them placed by prefab assets (AEP): a prefab part stands for the asset parts of its own MSB
/// (asset/aep/mapstudio/aepXXX_XXX_000.msb.dcx), so each becomes those assets at the prefab's transform, composed as
/// the Map Editor shows them (<c>PrefabAssetBank</c>). The prefab's own geombnd (one merged mesh with its own
/// textures, not an AET) isn't ported. Enemies, regions and events are not ported.
/// </summary>
public sealed class DbntErMapPort : NrErMapPort
{
    protected override ErNrGame Src => ErNrGame.DB_NT;

    protected override SourceMap ReadSource(string source)
    {
        var msb = MSB_DB_NT.Read(Input.Read($"/map/mapstudio/{source}.msb.dcx") ?? throw new InvalidOperationException($"{source}.msb.dcx not found in the DB_NT project"));
        static SourcePart P(MSB_DB_NT.Part p) => new(p.Name, p.ModelName, p.Position, p.Rotation, p.Scale);
        var map = new SourceMap
        {
            MapPieces = msb.Parts.MapPieces.Select(P).ToList(),
            Collisions = msb.Parts.Collisions.Select(c => P(c) with { HitFilter = c.HitFilterID }).ToList(),
            Assets = msb.Parts.Assets.Select(P).ToList()
        };

        // Prefab assets: their members, placed in the map
        var members = new Dictionary<string, List<MSB_DB_NT.Part>>(StringComparer.OrdinalIgnoreCase);
        int prefabs = 0, placed = 0, missing = 0;
        foreach (var prefab in msb.Parts.PrefabAssets)
        {
            if (!members.TryGetValue(prefab.ModelName, out var list))
            {
                var bytes = Input.Read($"/asset/aep/mapstudio/{prefab.ModelName.ToLowerInvariant()}_000.msb.dcx");
                list = members[prefab.ModelName] = bytes == null ? new() : MSB_DB_NT.Read(bytes).Parts.Assets.Cast<MSB_DB_NT.Part>().ToList();
                if (bytes == null) { Log.Warn($"{prefab.ModelName}: prefab MSB not found; its parts are left out"); missing++; }
            }
            var world = Matrix(prefab.Position, prefab.Rotation, prefab.Scale);
            foreach (var m in list)
            {
                var (position, rotation, scale) = Decompose(Matrix(m.Position, m.Rotation, m.Scale) * world);
                map.Assets.Add(new SourcePart($"{prefab.Name}/{m.Name}", m.ModelName, position, rotation, scale));
                placed++;
            }
            prefabs++;
        }
        if (prefabs > 0)
            Log.Line($"Prefab assets: {prefabs} parts of {members.Count} prefabs placed as {placed} asset parts" + (missing > 0 ? $" ({missing} prefab MSBs missing)" : ""));
        return map;
    }

    /// <summary>A part's world matrix, built as the Map Editor builds a part entity's (Euler degrees, scale).</summary>
    private static Matrix4x4 Matrix(Vector3 position, Vector3 rotation, Vector3 scale)
    {
        var t = Transform.Default;
        t.Position = position;
        t.EulerRotation = new Vector3(Utils.DegToRadians(rotation.X), Utils.DegToRadians(rotation.Y), Utils.DegToRadians(rotation.Z));
        t.Scale = scale;
        return t.WorldMatrix;
    }

    /// <summary>The MSB position, Euler rotation (degrees) and scale of a world matrix, as the Map Editor writes them.</summary>
    private static (Vector3 Position, Vector3 Rotation, Vector3 Scale) Decompose(Matrix4x4 world)
    {
        if (!Matrix4x4.Decompose(world, out var scale, out var rotation, out var position))
            return (world.Translation, Vector3.Zero, Vector3.One);
        var t = Transform.Default;
        t.Rotation = Quaternion.Normalize(rotation);
        var e = t.EulerRotation;
        return (position, new Vector3(Utils.RadiansToDeg(e.X), Utils.RadiansToDeg(e.Y), Utils.RadiansToDeg(e.Z)), scale);
    }
}
