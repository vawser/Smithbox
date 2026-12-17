#nullable enable
using StudioCore.Editors.Common;
using StudioCore.Renderer;
using System;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Turns a camera clip recorded in the Map Editor (<see cref="CameraClip" />) into a camera's keys: Keyed mode, one
/// key every few frames, each the recorded view taken into the cut's own space (as From View does) at that frame.
/// Saving the cutscene then bakes the keys into the cut's Havok file in the project's format
/// (<see cref="CutsceneCameraEdit" />), as for keys made by hand.
/// <para>The clip's positions are in the space of the map it was recorded over, which is the space the cutscene's map
/// backdrop draws in, so the clip lands where it was recorded when the cutscene is shown over the same map.</para>
/// </summary>
public static class CutsceneCameraClipImport
{
    public sealed record Result(CutsceneCameraKeys Keys, int FirstFrame, int LastFrame, bool Truncated);

    /// <summary>The frame step that gives about one key per recorded sample</summary>
    public static int DefaultKeyStep(CameraClip clip, float framerate) =>
        Math.Max(1, (int)MathF.Round(framerate / Math.Max(1f, clip.CaptureRate)));

    /// <summary>
    /// The camera's keys made from a clip, starting at <paramref name="startFrame" />. With <paramref name="fit" />
    /// the clip is sped up or slowed down to end on the cut's last frame; otherwise it plays at the speed it was
    /// recorded, and what runs past the cut's end is left out. The camera's other settings (format) are kept.
    /// </summary>
    public static Result Build(CameraClip clip, CutsceneScene scene, CutsceneCamera camera, CutsceneCameraKeys? current,
        int startFrame, bool fit, int keyStep)
    {
        var framerate = scene.Framerate > 0 ? scene.Framerate : 30f;
        var last = Math.Max(0, camera.FrameCount - 1);
        startFrame = Math.Clamp(startFrame, 0, last);
        keyStep = Math.Max(1, keyStep);

        var duration = clip.Duration;
        var recordedEnd = startFrame + duration * framerate;
        var endFrame = fit ? last : Math.Min(last, (int)MathF.Ceiling(recordedEnd));
        var truncated = !fit && recordedEnd > last + 0.5f;

        // Seconds into the clip at a frame
        float TimeAt(int frame)
        {
            if (!fit)
                return (frame - startFrame) / framerate;

            var span = endFrame - startFrame;
            return span > 0 ? (frame - startFrame) / (float)span * duration : 0;
        }

        var keys = current?.Clone() ?? new CutsceneCameraKeys();
        keys.Mode = CutsceneCameraMode.Keyed;
        keys.Keys.Clear();

        var fov = CutsceneCamera.FileFovRadians(clip.FovDegrees * MathF.PI / 180f, clip.Aspect);

        for (var f = startFrame; ; f = Math.Min(f + keyStep, endFrame))
        {
            var sample = clip.Sample(TimeAt(f));

            // The view in the cut's own space, where the camera bone is
            Matrix4x4.Invert(scene.RootOf(camera.Resource, f), out var toCut);
            var bone = camera.Pose(f).Bone;
            bone.Translation = Vector3.Transform(sample.Position, toCut);
            bone.Rotation = CutsceneCameraRotation.FromView(
                Vector3.Normalize(Vector3.TransformNormal(sample.Forward, toCut)),
                Vector3.Normalize(Vector3.TransformNormal(sample.Up, toCut)));

            var key = keys.KeyFor(f, bone, fov, camera.BaseBone(f), camera.BaseFov(f),
                keys.Keys.Count > 0 ? keys.Keys[^1] : null);
            key.Interpolation = CutsceneKeyInterpolation.Smooth;
            keys.Keys.Add(key);

            if (f >= endFrame)
                break;
        }

        keys.Sort();
        return new Result(keys, startFrame, endFrame, truncated);
    }
}
