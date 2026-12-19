using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using Veldrid.Utilities;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// The camera and image options every viewport capture takes, and running one (MCP Analysis.md §11.4, V3–V6).
/// </summary>
internal static class McpViewportCapture
{
    public const string WidthText = "Image width in pixels (64–2048). Default 768.";
    public const string HeightText = "Image height in pixels (64–2048). Default 512.";
    public const string YawText = "Camera yaw in degrees (turns around the vertical axis). Default: 35 when framing something; otherwise the current view's, turning around the point the view looks at.";
    public const string PitchText = "Camera pitch in degrees, positive looks down. Default: 20 when framing something, else the current view's.";
    public const string DistanceText = "Camera distance from what is framed. Default: fitted so it fills the view.";
    public const string PositionText = "Optional: camera position 'x, y, z'. With 'target', places the camera exactly (yaw, pitch and distance are then ignored).";
    public const string TargetText = "Optional: the point 'x, y, z' to look at.";
    public const string HideText = "Hide editor helpers (regions, collision, navmesh, lights, dummies, bones, grid). Default true.";
    public const string NameText = "Optional: keep the image under this name, for compare_captures (e.g. 'before').";

    private static readonly TimeSpan Timeout = TimeSpan.FromMinutes(3);

    public static Vector3? ParseVector(string text, string what)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var parts = text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 3
            && float.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var x)
            && float.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var y)
            && float.TryParse(parts[2], NumberStyles.Float, CultureInfo.InvariantCulture, out var z))
            return new Vector3(x, y, z);

        throw Error($"'{text}' is not a valid {what}: give 'x, y, z'.");
    }

    /// <summary>
    /// Places the capture camera: exactly (position + target), around a point (target) or a box at yaw / pitch /
    /// distance, or the current view turned around the point it looks at.
    /// </summary>
    public static Action<VulkanViewport> Camera(Func<BoundingBox?> box, Vector3? position, Vector3? target,
        float? yaw, float? pitch, float? distance)
    {
        return viewport =>
        {
            if (position is { } p && target is { } t)
            {
                ViewportCapture.LookAt(viewport, p, t);
                return;
            }

            var framed = box?.Invoke();
            var framing = framed != null || target != null;

            var current = viewport.ViewportCamera.CameraTransform.EulerRotation;
            var currentYaw = current.Y * 180f / MathF.PI;
            var currentPitch = current.X * 180f / MathF.PI;

            if (!framing)
            {
                // Nothing to frame: turn around what the view looks at, keeping it in view
                if (yaw != null || pitch != null || distance != null)
                    ViewportCapture.Orbit(viewport, yaw ?? currentYaw, pitch ?? currentPitch, distance);

                return;
            }

            ViewportCapture.Orient(viewport, yaw ?? 35f, pitch ?? 20f);

            if (target is { } point)
            {
                viewport.FramePosition(point, distance ?? 10f);
            }
            else if (framed is { } b)
            {
                ViewportCapture.Frame(viewport, b, distance);
            }
        };
    }

    public static Task<CallToolResult> Run(Func<(VulkanViewport Viewport, ViewportCaptureRequest Request, object Info)> start,
        int? maxSide, string saveTo, string name, IProgress<ProgressNotificationValue> progress, CancellationToken ct)
    {
        return McpMainThread.RunUntil<CallToolResult>(() =>
        {
            if (!string.IsNullOrWhiteSpace(saveTo))
                RequireFileAccessAllowed();

            var (viewport, request, info) = start();

            var done = false;
            SnapshotPixels pixels = null;
            var settled = false;
            string error = null;

            var full = new ViewportCaptureRequest
            {
                Width = request.Width,
                Height = request.Height,
                Ready = request.Ready,
                PlaceCamera = request.PlaceCamera,
                HideHelpers = request.HideHelpers,
                Stable = request.Stable,
                OnDone = (px, ok, err) =>
                {
                    pixels = px;
                    settled = ok;
                    error = err;
                    done = true;
                }
            };

            if (ViewportCapture.Start(viewport, full) is { } refused)
                throw Error(refused);

            return () =>
            {
                if (!done)
                    return McpPoll<CallToolResult>.Wait("Rendering");

                if (pixels == null)
                    throw Error(error ?? "The capture failed.");

                return McpPoll<CallToolResult>.Done(McpImages.Result(pixels, new
                {
                    target = info,
                    // Unsettled: something was still loading, or auto exposure still adjusting, after 20 s
                    settled
                }, maxSide, saveTo, name));
            };
        }, Timeout, "The capture took too long (something may still be loading). Try again.", progress, ct);
    }

    /// <summary>
    /// Material edits reach the Model and Map viewports through the Material Editor's live preview once the user stops
    /// editing; a capture right after an edit would miss them, so they are applied now (only with live preview on, as
    /// the user chose otherwise to see them after a save).
    /// </summary>
    public static void RefreshMaterials(ProjectEntry project)
    {
        if (CFG.Current.MaterialEditor.MaterialEditor_Live_Preview)
            StudioCore.Editors.MaterialEditor.MaterialPreview.Flush(project);
    }

    public static (int Width, int Height) Size(int width, int height) =>
        (Math.Clamp(width, 64, 2048), Math.Clamp(height, 64, 2048));
}

/// <summary>
/// render_map: a loaded map in the Map Editor's viewport, from a capture camera (V6).
/// </summary>
[McpServerToolType]
public static class McpMapRenderTools
{
    [McpServerTool(Name = "render_map", Title = "Render a map view", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders the Map Editor's scene (every loaded map, unsaved edits included) from a capture camera and " +
                 "returns the image. Frames an object when 'entity' is given; otherwise looks at 'target', or uses " +
                 "the current view. The user's camera is not moved (the viewport shows the capture for a moment). " +
                 "Waits for loading to finish and exposure to settle. Load the map first (load_map).")]
    public static Task<CallToolResult> RenderMap(
        [Description("Map ID of a loaded map.")] string map,
        [Description("Optional: an object's name to frame.")] string entity = null,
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
        return McpViewportCapture.Run(() =>
        {
            var project = RequireProject();
            var (_, view) = McpMapTools.RequireMapEditor(project);
            McpViewportCapture.RefreshMaterials(project);
            var container = McpMapTools.RequireLoadedMap(project, view, map);

            var viewport = (view.ViewportHandler.ActiveViewport?.Viewport ?? view.ViewportHandler.Viewports.FirstOrDefault()?.Viewport)
                as VulkanViewport ?? throw Error("The Map Editor has no 3D viewport (the Vulkan renderer is needed).");

            Func<BoundingBox?> box = null;
            Func<bool> ready = null;
            string framed = null;

            if (!string.IsNullOrWhiteSpace(entity))
            {
                var ent = McpMapTools.Entities(container, "all")
                    .FirstOrDefault(e => string.Equals(e.Entity.Name, entity.Trim(), StringComparison.OrdinalIgnoreCase)).Entity
                    ?? throw Error($"{container.Name} has no object '{entity}'. Use list_map_entities.");

                framed = ent.Name;

                // Read when the camera is placed. A mesh still loading has a box of no size at the object's position,
                // so wait for its real bounds; one without a mesh (a region) is framed by its position after a while.
                var waited = System.Diagnostics.Stopwatch.StartNew();
                box = () => ent.RenderSceneMesh?.GetBounds();
                ready = () => ent.RenderSceneMesh == null || HasSize(ent.RenderSceneMesh.GetBounds())
                              || waited.Elapsed > TimeSpan.FromSeconds(20);
            }

            var pos = McpViewportCapture.ParseVector(position, "position");
            var tgt = McpViewportCapture.ParseVector(target, "target");
            var (w, h) = McpViewportCapture.Size(width, height);

            var request = new ViewportCaptureRequest
            {
                Width = w,
                Height = h,
                HideHelpers = hideHelpers,
                Ready = ready,
                PlaceCamera = McpViewportCapture.Camera(box, pos, tgt, yaw, pitch, distance)
            };

            return (viewport, request, new { map = container.Name, entity = framed });
        }, maxSide, saveTo, name, progress, cancellationToken);
    }

    private static bool HasSize(BoundingBox box)
    {
        var size = box.Max - box.Min;
        return size.X > 0.001f || size.Y > 0.001f || size.Z > 0.001f;
    }
}

/// <summary>
/// render_model: a model in the Model Editor's viewport, with its materials and textures (V6).
/// </summary>
[McpServerToolType]
public static class McpModelViewportTools
{
    [McpServerTool(Name = "render_model", Title = "Render a model", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Renders a model in the Model Editor's viewport (full materials and lighting, unsaved edits included) " +
                 "from a capture camera and returns the image. The model is opened in the Model Editor's view when it " +
                 "isn't the one open there, as if the user had opened it. The user's camera is put back afterwards.")]
    public static Task<CallToolResult> RenderModel(
        [Description("Model file (container) name, e.g. c1000 or aeg099_001.")] string file,
        [Description("Optional: the model inside the file. Default: its first model.")] string model = null,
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
        return McpViewportCapture.Run(() =>
        {
            var project = RequireProject();
            var editor = project.Handler?.ModelEditor ?? throw Error("This project has no Model Editor.");
            McpViewportCapture.RefreshMaterials(project);
            var view = editor.ViewHandler?.ActiveView ?? throw Error("The Model Editor has no view open.");
            var bank = project.Handler.ModelData?.PrimaryBank ?? throw Error("The Model Editor's models aren't listed yet.");

            if (string.IsNullOrWhiteSpace(file))
                throw Error("A model file is required (e.g. c1000).");

            var container = bank.Models.FirstOrDefault(e => e.Key.Filename.Equals(file.Trim(), StringComparison.OrdinalIgnoreCase)).Value
                            ?? throw Error($"Model file '{file}' not found.");

            container.PopulateModelList();

            var wrapper = string.IsNullOrWhiteSpace(model)
                ? container.Models?.FirstOrDefault()
                : container.Models?.FirstOrDefault(m => m.Name.Equals(model.Trim(), StringComparison.OrdinalIgnoreCase));

            if (wrapper == null)
                throw Error(string.IsNullOrWhiteSpace(model) ? $"{file} holds no models." : $"{file} has no model '{model}'.");

            var viewport = view.ViewportWindow?.Viewport as VulkanViewport
                           ?? throw Error("The Model Editor has no 3D viewport (the Vulkan renderer is needed).");

            // Loading the same model again would reload it, dropping its unsaved history
            if (view.Selection.SelectedModelWrapper != wrapper)
            {
                view.Selection.SelectedModelContainerWrapper = container;

                if (!view.LoadModel(wrapper))
                    throw Error($"{wrapper.Name} is open in another Model Editor view.");
            }

            BoundingBox bounds = default;

            var pos = McpViewportCapture.ParseVector(position, "position");
            var tgt = McpViewportCapture.ParseVector(target, "target");
            var (w, h) = McpViewportCapture.Size(width, height);

            var request = new ViewportCaptureRequest
            {
                Width = w,
                Height = h,
                HideHelpers = hideHelpers,
                Ready = () => view.Selection.SelectedModelWrapper == wrapper && wrapper.Container != null
                              && wrapper.Container.TryGetMeshBounds(out bounds),
                PlaceCamera = McpViewportCapture.Camera(() => bounds, pos, tgt, yaw, pitch, distance)
            };

            return (viewport, request, new { file = container.Name, model = wrapper.Name });
        }, maxSide, saveTo, name, progress, cancellationToken);
    }
}

/// <summary>
/// compare_captures and list_captures: before / after comparisons of named images (V7).
/// </summary>
[McpServerToolType]
public static class McpCompareTools
{
    [McpServerTool(Name = "compare_captures", Title = "Compare two captures", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Compares two images kept with 'name' by an image tool (render_map, render_model, render_texture, ...): " +
                 "returns them side by side over a difference image, with the share of pixels that changed and where. " +
                 "Use it to check an edit changed what was intended and nothing else: capture with the same camera " +
                 "and size before and after.")]
    public static Task<CallToolResult> CompareCaptures(
        [Description("The first capture's name (e.g. 'before').")] string a,
        [Description("The second capture's name (e.g. 'after').")] string b,
        [Description("A pixel counts as changed when a channel differs by more than this (0–255). Default 8.")] int threshold = 8,
        [Description(McpRenderCommon.MaxSideText)] int? maxSide = null,
        CancellationToken cancellationToken = default)
    {
        // Pure image work: no Smithbox state, so off the UI thread
        return Task.Run(() => McpCaptures.Compare(a, b, threshold, maxSide), cancellationToken);
    }

    [McpServerTool(Name = "list_captures", Title = "List kept captures", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("The images kept by name for compare_captures (the most recent 16).")]
    public static Task<string> ListCaptures(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(ToJson(new { captures = McpCaptures.List() }));
    }
}
