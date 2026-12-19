using StudioCore.Application;
using StudioCore.Editors.ModelEditor;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using Veldrid;
using Veldrid.Utilities;

namespace StudioCore.Editors.Viewport;

/// <summary>
/// What a capture asks of a viewport. See <see cref="ViewportCapture" />.
/// </summary>
public sealed class ViewportCaptureRequest
{
    /// <summary>The image size; the scene is drawn at this size for the capture</summary>
    public int Width { get; init; } = 768;
    public int Height { get; init; } = 512;

    /// <summary>
    /// Whether what is to be shown is ready (a model loaded, say). Asked every frame until true, before the camera is
    /// placed. Null means ready at once.
    /// </summary>
    public Func<bool> Ready { get; init; }

    /// <summary>
    /// Called once when ready, before the camera is placed: to pause playback or set a time, say. Whatever it changes
    /// is for the caller to put back (in <see cref="OnDone" />).
    /// </summary>
    public Action<VulkanViewport> Prepare { get; init; }

    /// <summary>
    /// Places the capture camera, once ready, and again every frame while the view settles, so an editor that frames
    /// its content on its own (when a load finishes) doesn't move it. The user's camera is put back afterwards.
    /// </summary>
    public Action<VulkanViewport> PlaceCamera { get; init; }

    /// <summary>Hide the editor helpers: regions, collision, navmesh, lights, dummies and bones, labels, the grid</summary>
    public bool HideHelpers { get; init; } = true;

    /// <summary>Draw without TAA, whose jitter and history make every capture slightly different</summary>
    public bool Stable { get; init; } = true;

    /// <summary>How long to wait for <see cref="Ready" /></summary>
    public TimeSpan ReadyTimeout { get; init; } = TimeSpan.FromSeconds(120);

    /// <summary>
    /// Called on the main thread with the pixels, whether the view had settled (resources idle and exposure steady),
    /// or with null pixels and the reason the capture failed.
    /// </summary>
    public Action<SnapshotPixels, bool, string> OnDone { get; init; }
}

/// <summary>
/// Offscreen viewport captures (MCP Analysis.md §11.4, V3–V5). A capture takes over a viewport for a moment: it draws
/// the scene at the requested size from a capture camera, even while the viewport's window isn't shown or its
/// editor isn't in front, waits for the view to settle (no resource loads for <see cref="SettleFrames" /> frames and
/// auto exposure steady), takes a snapshot, and puts the viewport's size, camera and display settings back. While the
/// window is shown the user sees the capture view for that moment, and can't move the camera.
/// <see cref="Update" /> runs every frame before the editors draw; <see cref="Draw" /> after them, for viewports
/// no editor drew this frame.
/// </summary>
public static class ViewportCapture
{
    // As the render snapshots (ModelRenderSnapshotTool)
    private const int SettleFrames = 20;
    private const float ExposureTolerance = 0.02f;
    private static readonly TimeSpan SettleTimeout = TimeSpan.FromSeconds(20);
    private static readonly TimeSpan SnapshotTimeout = TimeSpan.FromSeconds(10);

    // The helpers hidden for a capture
    private const RenderFilter Helpers = RenderFilter.Debug | RenderFilter.Editor | RenderFilter.Collision |
        RenderFilter.Navmesh | RenderFilter.Region | RenderFilter.Light | RenderFilter.AutoInvade |
        RenderFilter.Dummies | RenderFilter.Nodes | RenderFilter.LightProbe | RenderFilter.ConnectCollision |
        RenderFilter.ObjectCollision;

    private enum Stage { Waiting, Settling, Snapshot, Done }

    private sealed class Job
    {
        public VulkanViewport Viewport;
        public ViewportCaptureRequest Request;
        public Stage Stage;
        public readonly Stopwatch Time = Stopwatch.StartNew();
        public int SettledFrames;
        public bool Settled;
        public bool Applied;

        // What is put back
        public Rectangle SavedRect;
        public (int Width, int Height)? SavedCaptureSize;
        public Transform SavedCamera;
        public float SavedFocus;
        public float SavedOrthoSize;
        public bool SavedInputLock;
        public bool SavedTaa;
        public bool SavedMapGrid;
        public RenderFilter SavedFilter;
        public CaptureDisplay SavedDisplay;

        public SnapshotPixels Pixels;
        public bool PixelsArrived;
    }

    private static readonly List<Job> Jobs = new();

    /// <summary>Counts frames, for <see cref="VulkanViewport.LastDrawFrame" /></summary>
    public static long FrameIndex { get; private set; }

    /// <summary>Whether a capture is under way (the frame rate is kept up meanwhile)</summary>
    public static bool Active => Jobs.Count > 0;

    /// <summary>Whether a viewport has a capture under way</summary>
    public static bool IsBusy(VulkanViewport viewport) => Jobs.Exists(j => j.Viewport == viewport);

    /// <summary>
    /// Starts a capture. Returns why it can't, or null. The result comes to <see cref="ViewportCaptureRequest.OnDone" />.
    /// </summary>
    public static string Start(VulkanViewport viewport, ViewportCaptureRequest request)
    {
        if (viewport?.ViewPipeline == null)
            return "The viewport has no renderer.";

        if (IsBusy(viewport))
            return "This viewport is already capturing. Try again in a moment.";

        if (viewport.CaptureSize != null || viewport.Snapshot.Busy)
            return "The viewport is busy with a render snapshot run.";

        Jobs.Add(new Job { Viewport = viewport, Request = request, Stage = Stage.Waiting });
        return null;
    }

    /// <summary>Advances the captures. Called every frame, before the editors update and draw.</summary>
    public static void Update()
    {
        FrameIndex++;

        for (var i = Jobs.Count - 1; i >= 0; i--)
        {
            var job = Jobs[i];

            try
            {
                Advance(job);
            }
            catch (Exception e)
            {
                Finish(job, null, $"The capture failed: {e.Message}");
                Smithbox.LogError(typeof(ViewportCapture), "Viewport capture failed", e);
            }

            if (job.Stage == Stage.Done)
                Jobs.RemoveAt(i);
        }
    }

    /// <summary>
    /// Draws the viewports being captured that no editor drew this frame (an editor not in front, a window behind
    /// another tab). Called after the focused editor's draw.
    /// </summary>
    public static void Draw(GraphicsDevice device, CommandList cl)
    {
        foreach (var job in Jobs)
        {
            if (job.Applied && job.Stage is Stage.Settling or Stage.Snapshot && job.Viewport.LastDrawFrame != FrameIndex)
                job.Viewport.Draw(device, cl);
        }
    }

    private static void Advance(Job job)
    {
        var request = job.Request;
        var viewport = job.Viewport;

        switch (job.Stage)
        {
            case Stage.Waiting:
                if (request.Ready != null && !request.Ready())
                {
                    if (job.Time.Elapsed > request.ReadyTimeout)
                        Finish(job, null, "What was to be captured didn't load in time. Check get_recent_logs.");
                    return;
                }

                request.Prepare?.Invoke(viewport);
                Apply(job);
                request.PlaceCamera?.Invoke(viewport);
                job.Stage = Stage.Settling;
                job.Time.Restart();
                return;

            case Stage.Settling:
                KeepSize(job);
                request.PlaceCamera?.Invoke(viewport);

                // Textures can still arrive after the meshes; each one starts the count again
                job.SettledFrames = ResourcesIdle ? job.SettledFrames + 1 : 0;
                job.Settled = job.SettledFrames >= SettleFrames && ExposureSettled(viewport);

                if (!job.Settled && job.Time.Elapsed < SettleTimeout)
                    return;

                viewport.Snapshot.Request(pixels =>
                {
                    job.Pixels = pixels;
                    job.PixelsArrived = true;
                });

                job.Stage = Stage.Snapshot;
                job.Time.Restart();
                return;

            case Stage.Snapshot:
                KeepSize(job);

                if (job.PixelsArrived)
                {
                    Finish(job, job.Pixels, job.Pixels == null ? "The image couldn't be read back." : null);
                    return;
                }

                if (job.Time.Elapsed > SnapshotTimeout)
                {
                    viewport.Snapshot.Cancel();
                    Finish(job, null, "The viewport didn't draw the capture in time.");
                }

                return;
        }
    }

    private static void Apply(Job job)
    {
        var viewport = job.Viewport;
        var request = job.Request;
        var camera = viewport.ViewportCamera;

        job.SavedRect = new Rectangle(viewport.X, viewport.Y, viewport.Width, viewport.Height);
        job.SavedCaptureSize = viewport.CaptureSize;
        job.SavedCamera = camera.CameraTransform;
        job.SavedFocus = camera.FocusDistance;
        job.SavedOrthoSize = camera.OrthographicSize;
        job.SavedInputLock = viewport.CameraInputLocked;
        job.SavedTaa = CFG.Current.Viewport.Viewport_Post_Taa;
        job.SavedMapGrid = CFG.Current.Interface.Interface_MapEditor_Viewport_Grid;
        job.SavedFilter = viewport.RenderScene?.DrawFilter ?? RenderFilter.All;

        viewport.CameraInputLocked = true;
        viewport.OffscreenCapture = true;

        // The window's draw resizes to this; a window not shown is resized here every frame
        viewport.CaptureSize = (Math.Max(1, request.Width), Math.Max(1, request.Height));
        KeepSize(job);

        if (request.Stable)
            CFG.Current.Viewport.Viewport_Post_Taa = false;

        if (request.HideHelpers)
        {
            job.SavedDisplay = CaptureDisplay.Hide(viewport.RenderScene, hideGrid: true);
            CFG.Current.Interface.Interface_MapEditor_Viewport_Grid = false;

            if (viewport.RenderScene != null)
                viewport.RenderScene.DrawFilter &= ~Helpers;
        }

        job.Applied = true;
    }

    private static void KeepSize(Job job)
    {
        var viewport = job.Viewport;
        var size = viewport.CaptureSize ?? (job.Request.Width, job.Request.Height);

        if (viewport.Width != size.Width || viewport.Height != size.Height)
            viewport.ResizeViewport(viewport.Device, new Rectangle(viewport.X, viewport.Y, size.Width, size.Height));
    }

    private static void Restore(Job job)
    {
        if (!job.Applied)
            return;

        job.Applied = false;

        var viewport = job.Viewport;
        var camera = viewport.ViewportCamera;

        viewport.OffscreenCapture = false;
        viewport.CaptureSize = job.SavedCaptureSize;
        viewport.CameraInputLocked = job.SavedInputLock;
        viewport.ResizeViewport(viewport.Device, job.SavedRect);

        camera.CameraTransform = job.SavedCamera;
        camera.FocusDistance = job.SavedFocus;
        camera.OrthographicSize = job.SavedOrthoSize;

        if (job.Request.Stable)
            CFG.Current.Viewport.Viewport_Post_Taa = job.SavedTaa;

        if (job.Request.HideHelpers)
        {
            job.SavedDisplay?.Restore();
            CFG.Current.Interface.Interface_MapEditor_Viewport_Grid = job.SavedMapGrid;

            if (viewport.RenderScene != null)
                viewport.RenderScene.DrawFilter = job.SavedFilter;
        }
    }

    private static void Finish(Job job, SnapshotPixels pixels, string error)
    {
        if (job.Stage == Stage.Done)
            return;

        job.Stage = Stage.Done;
        Restore(job);

        if (pixels != null)
        {
            // The tone map leaves alpha as it comes, which isn't part of the look
            for (var i = 3; i < pixels.Rgba.Length; i += 4)
                pixels.Rgba[i] = 255;
        }

        job.Request.OnDone?.Invoke(pixels, job.Settled, error);
    }

    private static bool ResourcesIdle =>
        ResourceManager.ActiveJobProgress.IsEmpty && !ResourceLoadTracker.HasActiveSession && !StaticResourceCache.PipelinesBuilding;

    private static bool ExposureSettled(VulkanViewport viewport)
    {
        var exposure = viewport.ViewPipeline.AutoExposure;

        if (!exposure.Applied)
            return true;

        var state = exposure.LastState;
        return state.Valid > 0 && MathF.Abs(state.Ev - state.TargetEv) < ExposureTolerance;
    }

    /// <summary>
    /// Points the camera from <paramref name="position" /> at <paramref name="target" />, in the viewport camera's
    /// own Euler convention (pitch about X, positive looking down; yaw about Y).
    /// </summary>
    public static void LookAt(VulkanViewport viewport, Vector3 position, Vector3 target)
    {
        var direction = target - position;
        var length = direction.Length();

        if (length < 1e-4f)
            return;

        direction /= length;

        var camera = viewport.ViewportCamera;
        var yaw = MathF.Atan2(direction.X, direction.Z);
        var pitch = MathF.Asin(Math.Clamp(direction.Y, -1f, 1f));

        // The signs follow the camera's rotation order; the pair that points the camera's forward (+Z) closest to the
        // direction is kept
        var best = Vector3.Zero;
        var bestDot = float.MinValue;

        foreach (var candidate in new[] { new Vector3(pitch, yaw, 0), new Vector3(-pitch, yaw, 0),
                     new Vector3(pitch, -yaw, 0), new Vector3(-pitch, -yaw, 0) })
        {
            var t = camera.CameraTransform;
            t.EulerRotation = candidate;
            var dot = Vector3.Dot(Vector3.Transform(Vector3.UnitZ, t.RotationMatrix), direction);

            if (dot > bestDot)
            {
                bestDot = dot;
                best = candidate;
            }
        }

        camera.CameraTransform.EulerRotation = best;
        viewport.FramePosition(target, length);
    }

    /// <summary>Turns the camera to a yaw and pitch in degrees (positive pitch looks down)</summary>
    public static void Orient(VulkanViewport viewport, float yawDegrees, float pitchDegrees)
    {
        viewport.ViewportCamera.CameraTransform.EulerRotation =
            new Vector3(pitchDegrees * MathF.PI / 180f, yawDegrees * MathF.PI / 180f, 0f);
    }

    /// <summary>
    /// Turns the camera around the point it is looking at (its focus distance ahead), to yaw / pitch in degrees, and
    /// optionally moves it to a distance from that point. For views with nothing known to frame.
    /// </summary>
    public static void Orbit(VulkanViewport viewport, float yawDegrees, float pitchDegrees, float? distance)
    {
        var camera = viewport.ViewportCamera;
        var focus = camera.FocusDistance > 0.01f ? camera.FocusDistance : 10f;
        var forward = Vector3.Transform(Vector3.UnitZ, camera.CameraTransform.RotationMatrix);
        var pivot = camera.CameraTransform.Position + forward * focus;

        Orient(viewport, yawDegrees, pitchDegrees);
        viewport.FramePosition(pivot, distance is > 0 ? distance.Value : focus);
    }

    /// <summary>Frames a box: at a distance along the camera's direction, or fitted to the view when none is given</summary>
    public static void Frame(VulkanViewport viewport, BoundingBox box, float? distance)
    {
        if (distance is { } d && d > 0)
            viewport.FramePosition(box.GetCenter(), d);
        else
            viewport.FitBox(box);
    }
}
