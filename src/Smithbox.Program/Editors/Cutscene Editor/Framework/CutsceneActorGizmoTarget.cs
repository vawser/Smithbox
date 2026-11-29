#nullable enable
using SoulsFormats;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// The viewport gizmo on the selected Model event's actor: it sits on the actor's root (bone 0) at the playhead, turned
/// like it, and moves or turns the whole actor. An actor's place in the cut is its bone 0 in the cut's Havok clip (its
/// MQB event's own key stays at the origin, as in the game's files), so the drag is shown live as an offset on the
/// actor, and when it ends the actor's clip is written again with bone 0 moved by it at every frame
/// (<see cref="CutsceneActorBuilder.MoveRoot" />), in the background, then applied as one undo step
/// (<see cref="CutsceneActorOps.Move" />). Not shown while looking through the camera, or while a move is being written.
/// </summary>
public class CutsceneActorGizmoTarget : IGizmoTarget
{
    private readonly CutsceneEditorView Editor;

    // A move being written: what for, and the bytes when done
    private Task<(byte[]? Havok, byte[]? Base, string? Error)>? Writing;
    private (CutsceneFile File, MQB.Resource Hkt, CutsceneActor Actor, string Name)? WritingFor;

    public CutsceneActorGizmoTarget(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    public bool IsWriting => Writing != null;

    private (CutsceneScene Scene, CutsceneActor Actor)? Target
    {
        get
        {
            if (Writing != null || CFG.Current.CutsceneEditor.CutsceneEditor_Look_Through_Camera ||
                Editor.Scene is not { } scene || Editor.SelectedEvent is not { } e || Editor.SelectedFile?.Mqb is not { } mqb ||
                e.ResourceIndex < 0 || e.ResourceIndex >= mqb.Resources.Count ||
                mqb.Resources[e.ResourceIndex].Type != CutsceneResourceTypes.Model)
                return null;

            var actor = scene.Actors.FirstOrDefault(a => a.ResourceIndex == e.ResourceIndex);
            return actor is { Skeleton: not null, Clip: not null } ? (scene, actor) : null;
        }
    }

    public bool HasTarget => Target != null;

    public bool AllowScale => false;

    private float Frame => Editor.Playback.Frame;

    /// <summary>The actor's root in the world at the playhead, as the clip has it (without the drag's offset)</summary>
    private static Matrix4x4 RootWorld(CutsceneScene scene, CutsceneActor actor, float frame) =>
        actor.RootWorld(frame, scene.RootOf(actor.Resource, frame));

    public Transform GetTransform()
    {
        if (Target is not var (scene, actor))
            return Transform.Default;

        Matrix4x4.Decompose(RootWorld(scene, actor, Frame), out _, out var rotation, out var translation);
        return new Transform(translation, Quaternion.Normalize(rotation), Vector3.One);
    }

    /// <summary>
    /// The drag as a change of the actor's bone 0 in the HKT's space (row vectors: bone0 · delta): the world move or turn
    /// (about the actor's root) brought into the HKT's space through the cut's placement at the playhead
    /// </summary>
    private Matrix4x4 Delta(CutsceneScene scene, CutsceneActor actor, Transform original, Transform current, GizmoState.GizmosMode mode)
    {
        Matrix4x4 world;
        if (mode == GizmoState.GizmosMode.Rotate)
        {
            var pivot = original.Position;
            world = Matrix4x4.CreateTranslation(-pivot) *
                    Matrix4x4.CreateFromQuaternion(Quaternion.Inverse(Quaternion.Normalize(original.Rotation))) *
                    Matrix4x4.CreateFromQuaternion(Quaternion.Normalize(current.Rotation)) *
                    Matrix4x4.CreateTranslation(pivot);
        }
        else
        {
            world = Matrix4x4.CreateTranslation(current.Position - original.Position);
        }

        var placement = scene.RootOf(actor.Resource, Frame);
        return Matrix4x4.Invert(placement, out var inverse) ? placement * world * inverse : world;
    }

    public void Preview(Transform original, Transform current, GizmoState.GizmosMode mode)
    {
        if (Target is not var (scene, actor))
            return;

        actor.PreviewOffset = Delta(scene, actor, original, current, mode);
        Editor.ViewportWindow.InvalidateLines();
    }

    public void Commit(Transform original, Transform current, GizmoState.GizmosMode mode)
    {
        if (Target is not var (scene, actor) || Editor.SelectedFile is not { Mqb: { } mqb } file)
            return;

        var delta = Delta(scene, actor, original, current, mode);
        if (IsIdentity(delta))
        {
            actor.PreviewOffset = Matrix4x4.Identity;
            return;
        }

        var hktIndex = actor.Resource.ParentIndex;
        if (hktIndex < 0 || hktIndex >= mqb.Resources.Count || mqb.Resources[hktIndex].Type != CutsceneResourceTypes.Animation)
        {
            actor.PreviewOffset = Matrix4x4.Identity;
            return;
        }

        var hkt = mqb.Resources[hktIndex];
        var project = Editor.Project;
        var havok = file.GetHavokFile(hkt);
        var baseHavok = file.GetBaseHavokFile(project, hkt) ?? havok;
        if (havok == null || baseHavok == null)
        {
            actor.PreviewOffset = Matrix4x4.Identity;
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Add_No_Havok", hkt.Path ?? hkt.Name));
            return;
        }

        // Shown where it was dropped while the clip is written
        actor.PreviewOffset = delta;

        var game = project.Descriptor.ProjectType;
        var name = actor.Name;
        WritingFor = (file, hkt, actor, name);
        Writing = Task.Run(() =>
        {
            try
            {
                var moved = CutsceneActorBuilder.MoveRoot(game, havok, name, delta, out _);
                var movedBase = ReferenceEquals(baseHavok, havok) || baseHavok.AsSpan().SequenceEqual(havok)
                    ? moved
                    : HasSkeleton(game, baseHavok, name) ? CutsceneActorBuilder.MoveRoot(game, baseHavok, name, delta, out _) : baseHavok;
                return ((byte[]?)moved, (byte[]?)movedBase, (string?)null);
            }
            catch (Exception e)
            {
                return (null, null, e.Message);
            }
        });
    }

    private static bool HasSkeleton(ProjectType game, byte[] hkx, string name) =>
        HavokAnimationReader.ReadScene(game, hkx, null).Any(t => string.Equals(t.Skeleton.Name, name, StringComparison.OrdinalIgnoreCase));

    private static bool IsIdentity(Matrix4x4 m) =>
        Matrix4x4.Decompose(m, out _, out var r, out var t) && t.Length() < 1e-5f && MathF.Abs(MathF.Abs(r.W) - 1) < 1e-6f;

    /// <summary>Applies a finished move (once a frame, from the view)</summary>
    public void Update()
    {
        if (Writing is not { IsCompleted: true } task || WritingFor is not var (file, hkt, actor, name))
            return;

        Writing = null;
        WritingFor = null;

        var (havok, baseHavok, error) = task.IsCompletedSuccessfully ? task.Result : (null, null, task.Exception?.GetBaseException().Message);
        if (havok == null || baseHavok == null)
        {
            actor.PreviewOffset = Matrix4x4.Identity;
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Move_Failed", name, error ?? ""));
            return;
        }

        // The cutscene may have been let go or its HKT removed meanwhile
        if (file.Mqb is not { } mqb || !mqb.Resources.Contains(hkt))
        {
            actor.PreviewOffset = Matrix4x4.Identity;
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Move_Changed", name));
            return;
        }

        Editor.Execute(CutsceneActorOps.Move(Editor.Project, file, hkt, havok, baseHavok));
        actor.PreviewOffset = Matrix4x4.Identity;
    }
}
