#nullable enable
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Puts a cut where its player should stand: every offset.sib of the cut is turned about the player's start position
/// and moved, so the player's root (bone 0) is at a target position at the player's first frame, facing a target
/// direction. The rest of the cut (camera, keyed camera, other actors) moves with it.
/// <para>Facing is a yaw in degrees as an MSB part's Rotation.Y gives it: forward is +Z turned about +Y, so a facing
/// read from an MSB point or part can be used as it is. The transform turns X, then Z, then Y
/// (<see cref="CutscenePlacement.ToMatrix" />), so turning a key about the world's up is adding to its Y rotation.</para>
/// </summary>
public static class CutscenePlayerPlacement
{
    /// <summary>The cut's player: c0000_0000, else a c0000 with no map part</summary>
    public static CutsceneActor? Player(CutsceneScene scene) =>
        scene.Actors.FirstOrDefault(a => CutsceneStarter.IsPlayer(a.Resource)) ?? scene.Actors.FirstOrDefault(a => a.IsPlayer);

    /// <summary>The first frame the player is shown (0 if it has no events)</summary>
    public static int StartFrame(CutsceneActor player) => player.Events.Count > 0 ? player.Events.Min(e => e.StartFrame) : 0;

    /// <summary>Where the player's root is at its first frame, and its facing (degrees)</summary>
    public static (Vector3 Position, float Facing) Pose(CutsceneScene scene, CutsceneActor player)
    {
        var frame = StartFrame(player);
        var world = player.RootWorld(frame, scene.RootOf(player.Resource, frame));
        return (world.Translation, FacingOf(world));
    }

    /// <summary>The yaw (degrees) of a matrix's +Z on the ground plane, as an MSB Rotation.Y</summary>
    public static float FacingOf(Matrix4x4 world)
    {
        var f = Vector3.TransformNormal(Vector3.UnitZ, world);
        return MathF.Abs(f.X) + MathF.Abs(f.Z) < 1e-6f ? 0 : MathF.Atan2(f.X, f.Z) * (180f / MathF.PI);
    }

    /// <summary>The placements the cut moves by: each HKT's offset.sib with keys, once each</summary>
    public static List<CutscenePlacement> Movable(CutsceneScene scene) =>
        scene.Placements.Values.Where(p => p.OffsetEvent != null && p.Keys.Count > 0)
            .GroupBy(p => p.OffsetEvent).Select(g => g.First()).ToList();

    /// <summary>Whether some HKT of the cut has no offset.sib, so stays at the origin when the rest moves</summary>
    public static bool HasFixedPlacement(CutsceneScene scene) => scene.Placements.Values.Any(p => p.OffsetEvent == null || p.Keys.Count == 0);

    /// <summary>
    /// An undoable move of the whole cut that puts the player at <paramref name="target" /> facing
    /// <paramref name="facing" /> (degrees) at its first frame. Null when there is no player or nothing can move.
    /// </summary>
    public static CutsceneEditAction? MoveTo(CutsceneFile file, CutsceneScene scene, Vector3 target, float facing)
    {
        if (Player(scene) is not { } player)
            return null;

        var placements = Movable(scene);
        if (placements.Count == 0)
            return null;

        var (from, fromFacing) = Pose(scene, player);
        // Facing is in degrees, as an MSB's; the offset.sib keys are in radians
        var turn = NormalizeDegrees(facing - fromFacing) * (MathF.PI / 180f);
        var rotate = CutscenePlacement.ToMatrix(Vector3.Zero, new Vector3(0, turn, 0), Vector3.One);

        var moves = placements.Select(p =>
        {
            var before = CutscenePlacementAction.Snapshot(p.Keys);

            // Kept within ±π by whole turns, the same for every key, so keys that turn over the cut still turn the
            // short way between them
            var y0 = before[0].Item2.Y + turn;
            var wrap = WrapRadians(y0) - y0;
            var after = before.Select(k => (Vector3.Transform(k.Item1 - from, rotate) + target,
                k.Item2 with { Y = k.Item2.Y + turn + wrap })).ToArray();
            return (p.Keys, before, after);
        }).ToList();

        return new CutsceneEditAction(file,
            () => { foreach (var (keys, _, after) in moves) CutscenePlacementAction.Apply(keys, after); },
            () => { foreach (var (keys, before, _) in moves) CutscenePlacementAction.Apply(keys, before); });
    }

    /// <summary>An angle in radians, turned into -π..π: the same turn, kept within the range the game's files use</summary>
    public static float WrapRadians(float radians)
    {
        radians %= MathF.Tau;
        if (radians > MathF.PI) radians -= MathF.Tau;
        if (radians < -MathF.PI) radians += MathF.Tau;
        return radians;
    }

    /// <summary>An angle in degrees, turned into -180..180</summary>
    public static float NormalizeDegrees(float degrees)
    {
        degrees %= 360f;
        if (degrees > 180f) degrees -= 360f;
        if (degrees < -180f) degrees += 360f;
        return degrees;
    }

    /// <summary>A place in the map drawn behind the cut: an MSB point, region or part</summary>
    public sealed record MapPlace(string Name, string Kind, Vector3 Position, float Facing);

    /// <summary>The map's points, regions and parts, regions first, by name</summary>
    public static List<MapPlace> PlacesIn(IMsb msb)
    {
        var places = new List<MapPlace>();
        foreach (var r in msb.Regions.GetEntries())
            places.Add(new MapPlace(r.Name, KindOf(r), r.Position, r.Rotation.Y));
        foreach (var p in msb.Parts.GetEntries())
            places.Add(new MapPlace(p.Name, KindOf(p), p.Position, p.Rotation.Y));
        return places;
    }

    // The entry's class name: "Spawnpoint", "Enemy", "Player"...
    private static string KindOf(object entry) => entry.GetType().Name;
}
