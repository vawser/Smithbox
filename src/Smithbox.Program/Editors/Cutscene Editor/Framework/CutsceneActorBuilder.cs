#nullable enable
using Havok.Shared;
using SoulsFormats;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>A character and one of its own clips, to add to a cut as a new actor.</summary>
/// <param name="Name">The actor's name, as the MQB resource and the cut skeleton have it: cXXXX_NNNN</param>
/// <param name="Loop">Play the clip over and over to fill the cut, rather than holding its last frame</param>
public sealed record CutsceneNewActor(string Name, string Character, HavokSkeletonData Skeleton, HavokClip Clip,
    string AnimationName, bool Loop);

/// <summary>
/// Builds a new actor into a cut's Havok file from a character's own skeleton and clip
/// (Claude/Tools/CutsceneActorSkeletonProbe, ER s10_00_0010 cut0050 against c2130):
/// <list type="bullet">
/// <item>A cut's actor skeleton is the character's skeleton renamed: bone 0 (Master) takes the actor's name and every
/// other bone gets "&lt;actor&gt;_" in front; bone order, parents and reference pose are the character's. The binding is
/// named after the actor, with a track per bone in bone order, and the clip one annotation track per bone.</item>
/// <item>Bone 0 carries the actor's place in the cut (HKT space): here the character's Master at each frame, after
/// its root motion (when the clip has one), then the placement.</item>
/// </list>
/// The player (c0000_0000) is the exception: its cut skeleton has fewer bones than c0000's, so a c0000 built this way
/// has more than the game's own cuts give it.
/// </summary>
public static class CutsceneActorBuilder
{
    /// <summary>The cut skeleton's bone names: the actor's name for bone 0, &lt;actor&gt;_&lt;bone&gt; for the rest</summary>
    public static List<string> CutBoneNames(HavokSkeletonData skeleton, string actor) =>
        skeleton.Names.Select((n, i) => i == 0 ? actor : $"{actor}_{n}").ToList();

    /// <summary>Where in the character's clip a frame of the cut is (in the clip's frames): looped, or held at its end</summary>
    public static float ClipFrame(CutsceneNewActor actor, int frame, float frameDuration)
    {
        var clip = actor.Clip;
        var length = (clip.FrameCount - 1) * clip.FrameDuration;
        if (length <= 0 || clip.FrameDuration <= 0)
            return 0;

        var time = frame * frameDuration;
        time = actor.Loop ? time % length : Math.Min(time, length);
        return time / clip.FrameDuration;
    }

    private static HavokTransformData Local(CutsceneNewActor actor, int bone, float clipFrame)
    {
        var clip = actor.Clip;
        var track = bone < clip.BoneToTrack.Length ? clip.BoneToTrack[bone] : -1;
        if (track >= 0)
        {
            var x = clip.Sample(track, clipFrame);
            return new HavokTransformData { Translation = x.Translation, Rotation = Quaternion.Normalize(x.Rotation), Scale = x.Scale };
        }

        return actor.Skeleton.ReferencePose[bone];
    }

    private static Matrix4x4 Matrix(HavokTransformData x) =>
        Matrix4x4.CreateScale(x.Scale == Vector3.Zero ? Vector3.One : x.Scale) *
        Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(x.Rotation)) *
        Matrix4x4.CreateTranslation(x.Translation);

    /// <summary>Bone 0 at a frame of the cut, before placing: the Master, moved by the clip's root motion (whole loops included)</summary>
    public static Matrix4x4 RootUnplaced(CutsceneNewActor actor, int frame, float frameDuration)
    {
        var master = Matrix(Local(actor, 0, ClipFrame(actor, frame, frameDuration)));
        if (actor.Clip.RootMotion is not { } motion)
            return master;

        var clip = actor.Clip;
        var length = (clip.FrameCount - 1) * clip.FrameDuration;
        var time = frame * frameDuration;
        if (length <= 0)
            return master * motion.Sample(0);

        if (!actor.Loop)
            return master * motion.Sample(Math.Min(time, length));

        // Each whole loop carries on from where the last ended
        var loops = (int)MathF.Floor(time / length);
        var result = master * motion.Sample(time - loops * length);
        var whole = motion.Sample(length);
        for (var i = 0; i < loops; i++)
            result *= whole;
        return result;
    }

    /// <summary>
    /// The placement (in the HKT's space) that puts the actor's root at <paramref name="target" /> facing
    /// <paramref name="facing" /> (degrees, as an MSB Rotation.Y) at <paramref name="frame" />, both given in the HKT's
    /// space.
    /// </summary>
    public static Matrix4x4 Solve(CutsceneNewActor actor, int frame, float frameDuration, Vector3 target, float facing)
    {
        var root = RootUnplaced(actor, frame, frameDuration);
        var turn = CutscenePlayerPlacement.NormalizeDegrees(facing - CutscenePlayerPlacement.FacingOf(root)) * (MathF.PI / 180f);
        var turned = root * Matrix4x4.CreateRotationY(turn);
        return Matrix4x4.CreateRotationY(turn) * Matrix4x4.CreateTranslation(target - turned.Translation);
    }

    private static HavokTransformData Decompose(Matrix4x4 m)
    {
        Matrix4x4.Decompose(m, out var scale, out var rotation, out var translation);
        return new HavokTransformData { Translation = translation, Rotation = Quaternion.Normalize(rotation), Scale = scale };
    }

    /// <summary>
    /// The cut's Havok file with the actor added: its skeleton, a binding of its name and a clip of
    /// <paramref name="frameCount" /> frames, bone 0 placed by <paramref name="place" />. Throws if the file already
    /// has a skeleton of that name.
    /// </summary>
    public static byte[] AddToHavok(ProjectType game, byte[] hkx, CutsceneNewActor actor, Matrix4x4 place, int frameCount,
        float frameDuration, out HavokClipWriteResult result)
    {
        var document = Havok.Files.HavokFile.Read(hkx, HavokAnimationReader.ProfileOf(game));
        var container = document.ObjectsOf<IHavokAnimationContainer>().FirstOrDefault()
                        ?? throw new InvalidOperationException("The cut's Havok file has no animation container.");

        if (container.Bindings.Any(b => string.Equals(b.OriginalSkeletonName, actor.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"The cut's Havok file already has {actor.Name}.");

        var skeleton = actor.Skeleton;
        var names = CutBoneNames(skeleton, actor.Name);
        var count = skeleton.BoneCount;

        HavokTransformData Sample(int bone, float frame)
        {
            var f = (int)MathF.Round(frame);
            return bone == 0
                ? Decompose(RootUnplaced(actor, f, frameDuration) * place)
                : Local(actor, bone, ClipFrame(actor, f, frameDuration));
        }

        // The reference pose: the character's, bone 0 where the actor starts (as vanilla cut skeletons have it)
        var reference = Enumerable.Range(0, count).Select(b =>
        {
            var x = b == 0 ? Sample(0, 0) : skeleton.ReferencePose[b];
            return new HavokQsTransform(x.Translation, x.Rotation, x.Scale == Vector3.Zero ? Vector3.One : x.Scale);
        }).ToList();

        var binding = container.AddSkeletonBinding(new HavokNewSkeleton(actor.Name, names,
            skeleton.Parents.ToList(), reference));

        result = HavokClipWriter.ReplaceClip(document, actor.Name, Math.Max(2, frameCount), count, 0, Sample, null,
            frameDuration);

        container.SetTrackNames(binding, names);
        return Havok.Files.HavokFile.Write(document);
    }

    /// <summary>
    /// The cut's Havok file with an actor moved: its bone 0 (its place in the cut) at every frame multiplied by
    /// <paramref name="delta" /> (in the HKT's space, row vectors: bone0 · delta), every other track and every other
    /// binding as it was. The clip is encoded again (a spline when it holds within tolerance, else interleaved).
    /// </summary>
    public static byte[] MoveRoot(ProjectType game, byte[] hkx, string actorName, Matrix4x4 delta, out HavokClipWriteResult result)
    {
        var track = HavokAnimationReader.ReadScene(game, hkx, null)
                        .FirstOrDefault(t => string.Equals(t.Skeleton.Name, actorName, StringComparison.OrdinalIgnoreCase))
                    ?? throw new InvalidOperationException($"The cut's Havok file has no {actorName}.");
        if (track.Clip is not { } clip)
            throw new InvalidOperationException($"{actorName} has no clip in the cut's Havok file.");

        var rootTrack = clip.BoneToTrack.Length > 0 ? clip.BoneToTrack[0] : -1;
        if (rootTrack < 0)
            throw new InvalidOperationException($"{actorName}'s root has no track to move.");

        var trackCount = clip.BoneToTrack.DefaultIfEmpty(-1).Max() + 1;
        var floatCount = clip.SlotToFloatTrack.DefaultIfEmpty(-1).Max() + 1;

        HavokTransformData Sample(int t, float frame)
        {
            var x = clip.Sample(t, frame);
            var data = new HavokTransformData { Translation = x.Translation, Rotation = Quaternion.Normalize(x.Rotation), Scale = x.Scale };
            return t == rootTrack ? Decompose(Matrix(data) * delta) : data;
        }

        float SampleFloat(int t, float frame) => clip.SampleFloat(t, frame) ?? 0;

        var document = Havok.Files.HavokFile.Read(hkx, HavokAnimationReader.ProfileOf(game));
        result = HavokClipWriter.ReplaceClip(document, track.Skeleton.Name, clip.FrameCount, trackCount, floatCount, Sample,
            SampleFloat, clip.FrameDuration);
        return Havok.Files.HavokFile.Write(document);
    }

    /// <summary>A free actor name for a character in a file: cXXXX_9000 and up, unused by its resources and the Havok file's skeletons</summary>
    public static string SuggestName(MQB mqb, IEnumerable<string> skeletonNames, string character)
    {
        var used = mqb.Resources.Select(r => r.Name).Concat(skeletonNames).ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var n = 9000; n < 10000; n++)
            if (!used.Contains($"{character}_{n:D4}"))
                return $"{character}_{n:D4}";
        return $"{character}_0000";
    }
}
