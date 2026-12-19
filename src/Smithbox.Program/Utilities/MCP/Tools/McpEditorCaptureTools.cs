using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Veldrid.Utilities;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// What an editor capture needs from one editor (MCP Analysis.md §11.4, V6). Built on the main thread once the editor
/// is in front and its target has been asked for.
/// </summary>
internal sealed class EditorCaptureTarget
{
    /// <summary>The editor's viewport; null until the editor has made it (some make it when first shown)</summary>
    public Func<VulkanViewport> Viewport;

    /// <summary>Whether what is to be shown has loaded</summary>
    public Func<bool> Ready;

    /// <summary>A reason the target can't be shown (a load that failed); null while all is well</summary>
    public Func<string> Failure;

    /// <summary>Once ready: pause playback, set the time. Undone by <see cref="Restore" /></summary>
    public Action Prepare;

    /// <summary>Puts back what <see cref="Prepare" /> (or the target's setup) changed for the capture</summary>
    public Action Restore;

    /// <summary>What a camera with yaw / pitch frames; null to turn around what the view looks at</summary>
    public Func<BoundingBox?> Bounds;

    /// <summary>The editor's own framing, used when no camera is given; null keeps the view as the editor has it</summary>
    public Action<VulkanViewport> DefaultCamera;

    /// <summary>What was captured, for the result</summary>
    public Func<object> Info;

    /// <summary>Shown when the target doesn't become ready in time</summary>
    public Func<string> NotReady;
}

/// <summary>
/// Runs a capture of an editor's viewport. Editors load, play and frame their content in their own Update and OnGUI,
/// which only the editor in front gets, so the editor is brought to the front for the capture (as opening it would)
/// and the editor that was in front is shown again afterwards, unless the user switched meanwhile.
/// </summary>
internal static class McpEditorCapture
{
    public const string TimeText = "Optional: the playback time in seconds to show; playback is paused there for the capture and resumed afterwards if it was playing.";

    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(3);
    private static readonly TimeSpan ReadyTimeout = TimeSpan.FromSeconds(60);

    public static Task<CallToolResult> Run(string editorId, string editorName, Func<ProjectEntry, EditorCaptureTarget> open,
        float? yaw, float? pitch, float? distance, string position, string target, int width, int height, bool hideHelpers,
        string name, int? maxSide, string saveTo, IProgress<ProgressNotificationValue> progress, CancellationToken ct)
    {
        return McpMainThread.RunUntil<CallToolResult>(() =>
        {
            var project = RequireProject();

            if (!string.IsNullOrWhiteSpace(saveTo))
                RequireFileAccessAllowed();

            var pos = McpViewportCapture.ParseVector(position, "position");
            var tgt = McpViewportCapture.ParseVector(target, "target");
            var (w, h) = McpViewportCapture.Size(width, height);
            var cameraGiven = yaw != null || pitch != null || distance != null || pos != null || tgt != null;

            var orchestrator = Smithbox.Orchestrator;
            var previousEditor = orchestrator.ActiveEditorId;

            if (!orchestrator.ActivateEditor(editorId))
                throw Error($"This project has no {editorName}.");

            void ShowPrevious()
            {
                // Unless the user has gone to another editor meanwhile
                if (orchestrator.ActiveEditorId == editorId && previousEditor != editorId)
                    orchestrator.ActivateEditor(previousEditor);
            }

            EditorCaptureTarget capture;

            try
            {
                capture = open(project);
            }
            catch
            {
                ShowPrevious();
                throw;
            }

            var waiting = System.Diagnostics.Stopwatch.StartNew();
            var started = false;
            var done = false;
            SnapshotPixels pixels = null;
            var settled = false;
            string error = null;

            CallToolResult Fail(string message)
            {
                ShowPrevious();
                throw Error(message);
            }

            return () =>
            {
                if (!started)
                {
                    if (capture.Failure?.Invoke() is { } failure)
                        return McpPoll<CallToolResult>.Done(Fail(failure));

                    var viewport = capture.Viewport();

                    if (viewport == null || capture.Ready != null && !capture.Ready())
                    {
                        if (waiting.Elapsed > ReadyTimeout)
                            return McpPoll<CallToolResult>.Done(Fail(capture.NotReady?.Invoke()
                                ?? $"What the {editorName} was to show didn't load in time. Check get_recent_logs."));

                        return McpPoll<CallToolResult>.Wait(viewport == null ? $"Opening the {editorName}" : "Loading");
                    }

                    var request = new ViewportCaptureRequest
                    {
                        Width = w,
                        Height = h,
                        HideHelpers = hideHelpers,
                        Ready = capture.Ready,
                        Prepare = _ => capture.Prepare?.Invoke(),
                        PlaceCamera = cameraGiven
                            ? McpViewportCapture.Camera(capture.Bounds, pos, tgt, yaw, pitch, distance)
                            : capture.DefaultCamera,
                        OnDone = (px, ok, err) =>
                        {
                            try
                            {
                                capture.Restore?.Invoke();
                            }
                            catch (Exception e)
                            {
                                Smithbox.LogError(typeof(McpEditorCapture), "Failed to restore an editor after a capture", e);
                            }

                            ShowPrevious();
                            pixels = px;
                            settled = ok;
                            error = err;
                            done = true;
                        }
                    };

                    if (ViewportCapture.Start(viewport, request) is { } refused)
                        return McpPoll<CallToolResult>.Done(Fail(refused));

                    started = true;
                }

                if (!done)
                    return McpPoll<CallToolResult>.Wait("Rendering");

                if (pixels == null)
                    throw Error(error ?? "The capture failed.");

                return McpPoll<CallToolResult>.Done(McpImages.Result(pixels, new
                {
                    target = capture.Info?.Invoke(),
                    settled
                }, maxSide, saveTo, name));
            };
        }, Timeout, "The capture took too long (something may still be loading). Try again.", progress, ct);
    }

    public static VulkanViewport Vulkan(IViewport viewport) => viewport as VulkanViewport;

    public static BoundingBox? Combine(BoundingBox? a, BoundingBox? b) =>
        a is { } x ? b is { } y ? BoundingBox.Combine(x, y) : x : b;
}

/// <summary>
/// render_fx, render_cutscene, render_animation, render_facegen and render_projectile (the "views" group), and
/// render_gparam, render_time_act, render_behavior and render_lua in their editors' groups (V6).
/// </summary>
[McpServerToolType]
public static class McpEditorViewTools
{
    [McpServerTool(Name = "render_fx", Title = "Render an effect", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders an effect (FXR) in the FX Editor's viewport, paused at a time, and returns the image. Opens the " +
                 "effect in the FX Editor (as the user would) and brings the FX Editor to the front for the capture; the " +
                 "editor that was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderFx(
        [Description("Optional: the effect ID. Default: the effect open in the FX Editor.")] int? id = null,
        [Description("The playback time in seconds (particles need time to appear). Default 1, or the effect's length if shorter.")] float? time = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 512,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("fx", "FX Editor", project =>
        {
            var editor = project.Handler.FxEditor;
            var view = editor.ActiveView ?? throw Error("The FX Editor has no view open.");

            var bank = project.Handler.FxData?.Bank ?? throw Error("The FX Editor has no effects for this project.");
            var playing = view.Playback.Playing;
            var jumped = id == null;
            string failure = null;

            // The effects are indexed once the FX Editor is first shown, so the jump waits for that
            bool Jump()
            {
                if (jumped)
                    return true;

                if (!bank.IsIndexed)
                    return false;

                jumped = true;
                var wanted = id.Value;

                if (view.Selection.Entry?.Id == wanted || view.Selection.PendingEntry?.Id == wanted || view.JumpTo(wanted))
                    return true;

                var ids = bank.Entries.Keys.OrderBy(k => Math.Abs((long)k - wanted)).Take(8).OrderBy(k => k).ToList();
                failure = $"No effect {wanted}." + (ids.Count > 0 ? $" Nearby IDs: {string.Join(", ", ids)}." : "");
                return false;
            }

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(view.ViewportWindow?.Viewport),
                Ready = () => Jump() && view.Selection.PendingEntry == null && view.Selection.Entry != null
                              && (id == null || view.Selection.Entry.Id == id),
                Failure = () => failure,
                NotReady = () => !bank.IsIndexed ? "The FX Editor didn't finish indexing the effects."
                    : view.Selection.Entry == null ? "No effect is open in the FX Editor: give 'id'." : null,
                Prepare = () =>
                {
                    view.Playback.Playing = false;
                    var length = view.Playback.Length;
                    view.Playback.Seek(time ?? (length > 0 ? MathF.Min(1f, length) : 1f));
                },
                Restore = () => view.Playback.Playing = playing,
                // The selected part of the effect, else the space around where it plays
                Bounds = () =>
                {
                    if (view.ViewportWindow.SelectedBounds is { } selected)
                        return selected;

                    var origin = view.ViewportWindow.Runtime?.EffectWorld.Translation ?? Vector3.Zero;
                    return new BoundingBox(origin - Vector3.One, origin + Vector3.One);
                },
                // The editor frames an effect only with its auto-frame setting on, so the capture always does, as the
                // Frame button would (the debug shapes and the origin), from above at an angle
                DefaultCamera = vp =>
                {
                    ViewportCapture.Orient(vp, 35f, 20f);
                    view.ViewportWindow.Frame();
                },
                Info = () => new
                {
                    id = view.Selection.Entry?.Id,
                    time = view.Playback.Time,
                    // None at this time can mean the effect hasn't started, or shows only lights, sounds or models
                    particles = view.ViewportWindow.Runtime?.Instance?.Context.ParticleCount,
                    previewError = view.ViewportWindow.Runtime?.Error
                }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }

    [McpServerTool(Name = "render_cutscene", Title = "Render a cutscene frame", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a frame of a cutscene in the Cutscene Editor's viewport and returns the image. Without a camera it " +
                 "shows the view through the cutscene's own camera. Opens the cutscene and cut in the Cutscene Editor (as " +
                 "the user would) and brings it to the front for the capture; the editor that was in front is shown again " +
                 "afterwards.")]
    public static Task<CallToolResult> RenderCutscene(
        [Description("Optional: the cutscene file name. Default: the one open in the Cutscene Editor.")] string file = null,
        [Description("Optional: the cut index in the file. Default: the open cut, or 0 for another file.")] int? cut = null,
        [Description("Optional: the frame of the cut to show. Default: the current frame.")] float? frame = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 432,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        var cameraGiven = yaw != null || pitch != null || distance != null || position != null || target != null;

        return McpEditorCapture.Run("cutscene", "Cutscene Editor", project =>
        {
            var editor = project.Handler.CutsceneEditor;
            var view = editor.ActiveView ?? throw Error("The Cutscene Editor has no view open.");

            if (!string.IsNullOrWhiteSpace(file))
            {
                var wanted = project.Handler.CutsceneData?.Files.FirstOrDefault(f => f.Name.Equals(file.Trim(), StringComparison.OrdinalIgnoreCase))
                             ?? throw Error($"No cutscene '{file}'. Some cutscenes: " +
                                            string.Join(", ", (project.Handler.CutsceneData?.Files ?? new()).Select(f => f.Name)
                                                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase).Take(12)) + ".");
                var wantedCut = cut ?? (view.SelectedFile == wanted ? view.SelectedCut : 0);

                if (view.SelectedFile != wanted || view.SelectedCut != wantedCut)
                    view.Select(wanted, wantedCut);
            }
            else if (view.SelectedFile == null)
            {
                throw Error("No cutscene is open in the Cutscene Editor: give 'file'.");
            }
            else if (cut is { } c && c != view.SelectedCut)
            {
                view.Select(view.SelectedFile, c);
            }

            var playing = view.Playback.Playing;
            var lookThrough = CFG.Current.CutsceneEditor.CutsceneEditor_Look_Through_Camera;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(view.ViewportWindow?.Viewport),
                Ready = () => view.Scene != null && !view.IsBuilding && !view.Effects.IsLoading
                              && view.Backdrop?.LoadingMapId == null,
                Failure = () => view.BuildError,
                Prepare = () =>
                {
                    view.Playback.Playing = false;

                    if (frame is { } f)
                        view.Playback.Frame = MathF.Max(0, f);

                    // A camera of the assistant's own needs the free camera; otherwise the cutscene's camera
                    CFG.Current.CutsceneEditor.CutsceneEditor_Look_Through_Camera = !cameraGiven;
                },
                Restore = () =>
                {
                    view.Playback.Playing = playing;
                    CFG.Current.CutsceneEditor.CutsceneEditor_Look_Through_Camera = lookThrough;
                },
                Info = () => new { file = view.SelectedFile?.Name, cut = view.SelectedCut, frame = view.Playback.Frame, throughCutsceneCamera = !cameraGiven }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }

    [McpServerTool(Name = "render_animation", Title = "Render an animation frame", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a character in the Animation Editor's viewport, posed at a frame of an animation, and returns the " +
                 "image. Opens the character and animation in the Animation Editor (as the user would; refused while it " +
                 "has unsaved changes to another character) and brings it to the front for the capture; the editor that " +
                 "was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderAnimation(
        [Description("Optional: the character, e.g. c1000. Default: the one open in the Animation Editor.")] string character = null,
        [Description("Optional: the animation ID, e.g. 3000. Default: the open animation.")] long? animation = null,
        [Description("Optional: the frame of the animation to show. Default: the current frame.")] int? frame = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 768,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("animation", "Animation Editor", project =>
        {
            var view = project.Handler.AnimationEditor.View;
            var current = view.Bank?.Character?.Name;
            var wantedName = string.IsNullOrWhiteSpace(character) ? current : character.Trim();

            if (wantedName == null)
                throw Error("No character is open in the Animation Editor: give 'character'.");

            var other = !wantedName.Equals(current, StringComparison.OrdinalIgnoreCase);

            if (other && view.Bank?.HasUnsavedChanges == true)
                throw Error($"The Animation Editor has unsaved changes to {current}; ask the user to save or discard them first.");

            if (other || animation != null)
                view.ShowCharacter(wantedName, animation);

            var window = view.ViewportWindow;
            var playing = window.Animator?.Playing ?? false;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(window?.Viewport),
                Ready = () =>
                {
                    if (view.IsLoading || view.Bank?.Character is not { } loaded
                        || !loaded.Name.Equals(wantedName, StringComparison.OrdinalIgnoreCase) || !window.HasMesh)
                        return false;

                    // Without an animation open, the first one, rather than the bind pose
                    if (!window.HasClip && view.SelectedClip == null && loaded.Clips.Count > 0)
                    {
                        view.SelectClip(loaded.Clips[0]);
                        return false;
                    }

                    return window.HasClip || loaded.Clips.Count == 0;
                },
                Failure = () => view.OpenError,
                NotReady = () => window.Status is { } status
                    ? $"The character didn't finish loading: {status}"
                    : null,
                Prepare = () =>
                {
                    window.SetPlaying(false);

                    if (frame is { } f)
                        window.SeekFrame(f);
                },
                Restore = () => window.SetPlaying(playing),
                Info = () => new
                {
                    character = view.Bank?.Character?.Name,
                    animation = view.SelectedClip?.Name,
                    animationId = view.SelectedClip?.AnimationId,
                    frame = window.CurrentWholeFrame,
                    frames = window.ClipFrameCount
                }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }

    [McpServerTool(Name = "render_facegen", Title = "Render a FaceGen character", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a face param row's character in the FaceGen Editor's viewport and returns the image: the face or " +
                 "the whole body, from the front unless a camera is given. Selects the row in the FaceGen Editor (as the " +
                 "user would) and brings it to the front for the capture; the editor that was in front is shown again " +
                 "afterwards.")]
    public static Task<CallToolResult> RenderFaceGen(
        [Description("Optional: the face param (e.g. CharaInitParam, FaceParam). Default: the one open.")] string param = null,
        [Description("Optional: the row ID. Default: the row open in the FaceGen Editor.")] int? id = null,
        [Description("'face' or 'body'. Default 'face'.")] string shot = "face",
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 768,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        var shotName = string.IsNullOrWhiteSpace(shot) ? "face" : shot.Trim().ToLowerInvariant();

        if (shotName is not ("face" or "body"))
            throw Error($"Unknown shot '{shot}': use 'face' or 'body'.");

        var face = shotName == "face";

        return McpEditorCapture.Run("facegen", "FaceGen Editor", project =>
        {
            var view = project.Handler.FaceGenEditor.View;

            if (id is { } rowId)
            {
                var paramName = string.IsNullOrWhiteSpace(param) ? view.ParamName : param.Trim();

                if (paramName == null)
                    throw Error("Give 'param' with 'id'.");

                if (!paramName.Equals(view.ParamName, StringComparison.OrdinalIgnoreCase) || view.ActiveRow?.ID != rowId)
                {
                    if (!view.Select(paramName, rowId))
                        throw Error($"No row {rowId} in the face param '{paramName}'. Face params: " +
                                    string.Join(", ", StudioCore.Editors.FaceGenEditor.FaceGenParams.GetFaceParams(project)) + " (list_rows shows their rows).");
                }
            }
            else if (view.ActiveRow == null)
            {
                throw Error("No row is open in the FaceGen Editor: give 'param' and 'id'.");
            }

            var window = view.ViewportWindow;
            var turntable = window.Turntable;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(window?.Viewport),
                Ready = () => window.HasMesh,
                Prepare = () => window.Turntable = false,
                Restore = () => window.Turntable = turntable,
                // The editor's own framing first, then turned around it when a yaw or pitch is given
                Bounds = null,
                DefaultCamera = _ =>
                {
                    window.SetCameraAngle(StudioCore.Editors.FaceGenEditor.FaceViewportWindow.CameraAngle.Front);

                    if (face)
                        window.FrameFace();
                    else
                        window.FrameBody();
                },
                Info = () => new { param = view.ParamName, id = view.ActiveRow?.ID, shot = face ? "face" : "body" }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }

    [McpServerTool(Name = "render_projectile", Title = "Render a projectile simulation", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a bullet or spell row's simulation in the Projectile Editor's viewport, paused at a time, and " +
                 "returns the image. Selects the row in the Projectile Editor (as the user would) and brings it to the " +
                 "front for the capture; the editor that was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderProjectile(
        [Description("Optional: the param (e.g. Bullet). Default: the one open.")] string param = null,
        [Description("Optional: the row ID. Default: the row open in the Projectile Editor.")] int? id = null,
        [Description("Optional: the simulation time in seconds. Default: the current time.")] float? time = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 512,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("projectile", "Projectile Editor", project =>
        {
            var view = project.Handler.ProjectileEditor.View;
            var simulator = view.Simulator;

            if (id is { } rowId)
            {
                var paramName = string.IsNullOrWhiteSpace(param) ? simulator.ParamName : param.Trim();

                if (paramName == null)
                    throw Error("Give 'param' with 'id'.");

                if (!paramName.Equals(simulator.ParamName, StringComparison.OrdinalIgnoreCase) || simulator.Row?.ID != rowId)
                {
                    if (!view.Select(paramName, rowId))
                        throw Error($"No row {rowId} in '{paramName}' that the Projectile Editor can simulate.");
                }
            }
            else if (simulator.Row == null)
            {
                throw Error("No row is open in the Projectile Editor: give 'param' and 'id'.");
            }

            var playing = simulator.Playing;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(view.ViewportWindow?.Viewport),
                Ready = () => simulator.Result != null && !view.Effects.IsLoading,
                Prepare = () =>
                {
                    simulator.Playing = false;

                    if (time is { } t)
                        simulator.Time = Math.Clamp(t, 0, simulator.Result?.Duration ?? t);
                },
                Restore = () => simulator.Playing = playing,
                Bounds = () => simulator.Result is { } r ? new BoundingBox(r.BoundsMin, r.BoundsMax) : null,
                DefaultCamera = _ => view.ViewportWindow.FrameSimulation(),
                Info = () => new { param = simulator.ParamName, id = simulator.Row?.ID, time = simulator.Time, duration = simulator.Result?.Duration }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }
}

[McpServerToolType]
public static class McpGparamRenderTools
{
    [McpServerTool(Name = "render_gparam", Title = "Render a graphics param's lighting", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders the Graphics Param Editor's viewport (a map lit by the selected graphics param, unsaved edits " +
                 "included) and returns the image. Loads the param's map there when it isn't loaded, and frames the " +
                 "whole map unless a camera is given. Brings the editor to the front for the capture; " +
                 "the editor that was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderGparam(
        [Description("Optional: the graphics param file (from list_gparams) to select first. Default: the selected one.")] string file = null,
        [Description("Optional: the map to show it on. Default: the file's own map.")] string map = null,
        [Description("Optional: the time of day in hours (0–24) for the lighting.")] float? hours = null,
        [Description("'game' (the lighting, shadows and fog, as the graphics param sets them) or 'editor' (fullbright, as the viewport's Editor render mode). Default 'game'; the user's setting is put back afterwards.")] string mode = "game",
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 512,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        var modeName = string.IsNullOrWhiteSpace(mode) ? "game" : mode.Trim().ToLowerInvariant();

        if (modeName is not ("game" or "editor"))
            throw Error($"Unknown mode '{mode}': use 'game' or 'editor'.");

        return McpEditorCapture.Run("gparam", "Graphics Param Editor", project =>
        {
            var (_, bank, view) = McpGparamTools.RequireGparamEditor(project);

            if (!string.IsNullOrWhiteSpace(file))
            {
                var (entry, _) = McpGparamTools.RequireFile(bank, file);
                view.Selection.SetFileSelection(entry);
            }

            var selected = view.ViewportWindow.GetSelectedFile();

            if (string.IsNullOrWhiteSpace(selected))
                throw Error("No graphics param is selected: give 'file'.");

            var universe = view.Universe;
            var mapId = string.IsNullOrWhiteSpace(map) ? universe.FindMapForFile(selected) : map.Trim();

            if (string.IsNullOrWhiteSpace(mapId))
                throw Error($"No map is known for {selected}: give 'map'.");

            if (universe.LoadedMapId != mapId && universe.LoadingMapId != mapId)
            {
                if (!universe.CanLoadMaps())
                    throw Error("The Graphics Param Editor can't load maps for this project.");

                universe.LoadMap(mapId);
            }

            var lightingHours = CFG.Current.Viewport.Viewport_Map_Lighting_Hours;
            var renderMode = CFG.Current.Viewport.Viewport_Render_Mode;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(view.ViewportWindow?.Viewport),
                Ready = () => universe.LoadingMapId == null && universe.LoadedMapId == mapId,
                NotReady = () => universe.LoadingMapId == null && universe.LoadedMapId != mapId
                    ? $"The map {mapId} didn't load. Check get_recent_logs."
                    : null,
                Prepare = () =>
                {
                    if (hours is { } h)
                        CFG.Current.Viewport.Viewport_Map_Lighting_Hours = Math.Clamp(h, 0f, 24f);

                    // The Editor render mode is fullbright, which shows none of the graphics param's lighting
                    CFG.Current.Viewport.Viewport_Render_Mode = modeName == "game" ? 1 : 0;
                },
                Restore = () =>
                {
                    CFG.Current.Viewport.Viewport_Map_Lighting_Hours = lightingHours;
                    CFG.Current.Viewport.Viewport_Render_Mode = renderMode;
                },
                // The loaded part of the map, as the editor frames it once it loads, so every capture has the same view
                Bounds = () => universe.TryGetLoadedBounds(out var b) ? b : null,
                DefaultCamera = vp =>
                {
                    if (universe.TryGetLoadedBounds(out var b))
                        vp.FitBox(b);
                },
                Info = () => new
                {
                    file = view.ViewportWindow.GetSelectedFile(),
                    map = mapId,
                    hours = hours ?? lightingHours,
                    mode = modeName,
                    // Without a lighting profile for the game the map is drawn unlit, and the time of day changes nothing
                    lit = view.ViewportWindow.Lighting != null,
                    note = view.ViewportWindow.Lighting == null ? "The graphics param lighting isn't supported for this game: the map is shown with the default lighting." : null
                }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }
}

[McpServerToolType]
public static class McpTimeActRenderTools
{
    [McpServerTool(Name = "render_time_act", Title = "Render a time act frame", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders the Time Act Editor's viewport (the character playing the selected animation; select it with " +
                 "select_time_act_animation) paused at a time, and returns the image. Brings the editor to the front for " +
                 "the capture; the editor that was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderTimeAct(
        [Description(McpEditorCapture.TimeText)] float? time = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 768,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("tae", "Time Act Editor", project =>
        {
            var (_, _, view) = McpTimeActTools.RequireTimeActEditor(project);

            if (view.Selection.SelectedAnimation == null)
                throw Error("No animation is selected in the Time Act Editor: use select_time_act_animation first.");

            var playback = view.Playback;
            var playing = playback.Playing;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(view.ViewportWindow?.Viewport),
                Ready = () => view.Universe.HasLoadedModel && !playback.IsClipLoading,
                Prepare = () =>
                {
                    playback.Pause();

                    if (time is { } t)
                        playback.Seek(MathF.Max(0, t));
                },
                Restore = () =>
                {
                    if (playing)
                        playback.Play();
                },
                Bounds = () => view.Selection.SelectedTimeActModelWrapper?.Container is { } c && c.TryGetMeshBounds(out var b) ? b : null,
                Info = () => new
                {
                    source = view.Selection.SelectedTimeActContainerWrapper?.Name,
                    animation = view.Selection.SelectedTimeActContainerWrapper?.GetAnimationName(view.Selection.SelectedTimeAct, view.Selection.SelectedAnimation),
                    time = playback.Time
                }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }
}

[McpServerToolType]
public static class McpBehaviorRenderTools
{
    [McpServerTool(Name = "render_behavior", Title = "Render a behavior character", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders the Behavior Editor's viewport (a character, optionally playing an animation paused at a time) and " +
                 "returns the image. Brings the editor to the front for the capture; the editor that was in front is shown " +
                 "again afterwards.")]
    public static Task<CallToolResult> RenderBehavior(
        [Description("Optional: the character, e.g. c1000. Default: the one shown.")] string character = null,
        [Description("Optional: the animation to play, e.g. a000_003000.")] string animation = null,
        [Description(McpEditorCapture.TimeText)] float? time = null,
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 768,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("behavior", "Behavior Editor", project =>
        {
            var viewer = project.Handler.BehaviorEditor?.HavokBehaviors?.Viewer
                         ?? throw Error("The Behavior Editor has no viewport for this game.");

            if (!string.IsNullOrWhiteSpace(character))
            {
                var wanted = character.Trim();

                if (!viewer.Characters.Contains(wanted, StringComparer.OrdinalIgnoreCase))
                    throw Error($"No character '{wanted}' with behaviors.");

                if (!wanted.Equals(viewer.Character?.Name, StringComparison.OrdinalIgnoreCase))
                    viewer.SetCharacter(wanted);
            }

            bool? playing = null;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(viewer.Viewport),
                // The animations load with the first one played, so without one the mesh is what is waited for
                Ready = () => viewer.Character is { } c && c.TryGetBounds(out _)
                              && (string.IsNullOrWhiteSpace(animation) && c.RequestedAnimation == null || !c.IsLoading),
                NotReady = () => viewer.Viewport == null
                    ? "The Behavior Editor's viewport isn't open (Settings > Interface, or open a character there)."
                    : viewer.Character == null ? "No character is shown in the Behavior Editor: give 'character'." : null,
                Prepare = () =>
                {
                    var c = viewer.Character;
                    playing = c.Animator?.Playing;

                    if (!string.IsNullOrWhiteSpace(animation))
                    {
                        c.Play(animation.Trim(), MathF.Max(0, time ?? 0), false);
                    }
                    else
                    {
                        c.Animator?.SetPlaying(false);

                        if (time is { } t)
                            c.Animator?.Seek(MathF.Max(0, t));
                    }
                },
                Restore = () =>
                {
                    if (playing == true)
                        viewer.Character?.Animator?.SetPlaying(true);
                },
                Bounds = () => viewer.Character is { } c && c.TryGetBounds(out var b) ? b : null,
                Info = () => new { character = viewer.Character?.Name, animation, time = viewer.Character?.Animator?.Time }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }
}

[McpServerToolType]
public static class McpLuaRenderTools
{
    [McpServerTool(Name = "render_lua", Title = "Render the Lua Editor's characters", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders the Lua Editor's viewport (the character of the selected AI script, and its target; select a " +
                 "script with select_lua_script) with their animations paused, and returns the image. Brings the editor " +
                 "to the front for the capture; the editor that was in front is shown again afterwards.")]
    public static Task<CallToolResult> RenderLua(
        [Description(McpViewportCapture.YawText)] float? yaw = null,
        [Description(McpViewportCapture.PitchText)] float? pitch = null,
        [Description(McpViewportCapture.DistanceText)] float? distance = null,
        [Description(McpViewportCapture.PositionText)] string position = null,
        [Description(McpViewportCapture.TargetText)] string target = null,
        [Description(McpViewportCapture.WidthText)] int width = 768,
        [Description(McpViewportCapture.HeightText)] int height = 512,
        [Description(McpViewportCapture.HideText)] bool hideHelpers = true,
        [Description(McpViewportCapture.NameText)] string name = null,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        [Description(McpRenderCommon.SaveToText)] string saveTo = null,
        IProgress<ProgressNotificationValue> progress = null,
        CancellationToken cancellationToken = default)
    {
        return McpEditorCapture.Run("lua", "Lua Editor", project =>
        {
            var lua = project.Handler.LuaEditor ?? throw Error("This project has no Lua Editor.");
            var viewer = lua.Viewer;

            if (lua.SelectedScript == null)
                throw Error("No script is selected in the Lua Editor: use select_lua_script first.");

            var shown = System.Diagnostics.Stopwatch.StartNew();
            bool? selfPlaying = null, targetPlaying = null;

            return new EditorCaptureTarget
            {
                Viewport = () => McpEditorCapture.Vulkan(viewer.Viewport),
                Ready = () => viewer.Self != null && !viewer.Self.IsLoading && (viewer.Target == null || !viewer.Target.IsLoading),
                // The character follows the script once the editor is shown; a script with none shows nothing
                Failure = () => viewer.Viewport != null && viewer.Self == null && shown.Elapsed > TimeSpan.FromSeconds(15)
                    ? "The Lua Editor shows no character for this script (it names none the editor can find)."
                    : null,
                Prepare = () =>
                {
                    selfPlaying = viewer.Self?.Animator?.Playing;
                    targetPlaying = viewer.Target?.Animator?.Playing;
                    viewer.Self?.Animator?.SetPlaying(false);
                    viewer.Target?.Animator?.SetPlaying(false);
                },
                Restore = () =>
                {
                    if (selfPlaying == true)
                        viewer.Self?.Animator?.SetPlaying(true);
                    if (targetPlaying == true)
                        viewer.Target?.Animator?.SetPlaying(true);
                },
                Bounds = () => McpEditorCapture.Combine(viewer.Self?.Mesh?.GetBounds(), viewer.Target?.Mesh?.GetBounds()),
                Info = () => new { script = lua.SelectedScript?.ToString(), self = viewer.Self?.ToString(), target = viewer.Target?.ToString() }
            };
        }, yaw, pitch, distance, position, target, width, height, hideHelpers, name, maxSide, saveTo, progress, cancellationToken);
    }
}
