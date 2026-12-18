using StudioCore.Application;
using System.Collections.Generic;
using Tracy;
using Veldrid.Utilities;

namespace StudioCore.Renderer;

/// <summary>
///     A scene in the context of rendering. This isn't focused on the heirarchy or properties of an object,
///     but rather is focused on the organization for efficient rendering
/// </summary>
public class RenderScene
{
    private float RCDist = float.PositiveInfinity;

    private object SceneUpdateLock = new();
    //private HashSet<IDrawable> ObjectsSet = new HashSet<IDrawable>();
    //private HashSet<IDrawable> OctreeSet = new HashSet<IDrawable>();
    //private List<IDrawable> Objects = new List<IDrawable>();
    //private Octree<IDrawable> Octree = new Octree<IDrawable>(new BoundingBox(Vector3.One * -500, Vector3.One * 500), 5);

    //private List<IDrawable> CulledObjects = new List<IDrawable>(500);

    public MeshRenderables OpaqueRenderables { get; } = new(0);
    public MeshRenderables OverlayRenderables { get; } = new(1);

    public RenderFilter DrawFilter { get; set; } = RenderFilter.All;

    /// <summary>
    ///     Lights in the scene, in addition to the sun. See <see cref="SceneLight" />.
    /// </summary>
    public SceneLightList Lights { get; } = new();

    public DrawGroup DisplayGroup { get; set; } = new();

    // Statistics
    public int RenderObjectCount { get; private set; } = 0;
    public float OctreeCullTime { get; private set; } = 0.0f;
    public float CPUDrawTime { get; private set; } = 0.0f;

    public void ToggleDrawFilter(RenderFilter toggle)
    {
        if ((DrawFilter & toggle) > 0)
        {
            DrawFilter &= ~toggle;
        }
        else
        {
            DrawFilter |= toggle;
        }
    }

    public void SetDrawFilter(RenderFilter filter, bool enabled)
    {
        DrawFilter = enabled ? DrawFilter | filter : DrawFilter & ~filter;
    }

    private int RayCastFilter(Ray ray, IDrawable d, List<RayCastHit<IDrawable>> hits)
    {
        BoundingBox bb = d.GetBounds();
        //var dist = (ray.Origin - bb.GetCenter()).Length();
        float dist;
        //if (ray.Intersects(bb) && dist < RCDist)
        if ((((d.DrawFilter & DrawFilter) > 0 && d.DrawGroups.IsInDisplayGroup(DisplayGroup) && d.IsVisible) ||
             d.Highlighted)
            && ray.Intersects(bb) && d.RayCast(ray, out dist) && dist < RCDist)
        {
            RCDist = dist;
            hits.Clear();
            hits.Add(new RayCastHit<IDrawable>(d, ray.Origin + (ray.Direction * dist), dist));
            return 1;
        }

        return 0;
    }

    public IDrawable CastRay(Ray ray)
    {
        /*var hits = new List<RayCastHit<IDrawable>>();
        RCDist = float.PositiveInfinity;
        lock (SceneUpdateLock)
        {
            Octree.RayCast(ray, hits, RayCastFilter);
        }
        if (hits.Count() > 0)
        {
            return hits[0].Item;
        }*/
        return null;
    }

    public void SendGPUPickingRequest(
        SceneRenderer.RenderQueue queue,
        SceneRenderer.RenderQueue overlayQueue)
    {
        queue.RequestPicking();
        overlayQueue.RequestPicking();
    }
    public void SendPrimitivePickingRequest(
        SceneRenderer.RenderQueue overlayQueue)
    {
        overlayQueue.RequestPicking();
    }

    public void Render(SceneRenderer.RenderQueue queue, SceneRenderer.RenderQueue overlayQueue, BoundingFrustum frustum,
        SceneRenderPipeline pipeline)
    {
        Profiler.___tracy_c_zone_context ctx = Profiler.TracyCZoneNC(1, "Cull", 0xFF00FF00);
        OpaqueRenderables.CullRenderables(frustum);
        OpaqueRenderables.ProcessSceneVisibility(DrawFilter, DisplayGroup);
        Profiler.TracyCZoneEnd(ctx);

        ctx = Profiler.TracyCZoneN(1, "Submit");
        pipeline.GlowSubmitted |= OpaqueRenderables.SubmitRenderables(queue, pipeline.Eye);
        Profiler.TracyCZoneEnd(ctx);

        // The wireframe view swaps in the meshes' _wire pipelines; picking keeps the usual ones, so a surface can
        // still be clicked between its lines
        if (!queue.PickingEnabled && RenderSettings.Viewport.Viewport_Wireframe_Enable)
        {
            OpaqueRenderables.BuildWireframePipelines(SceneRenderer.Factory);
            queue.SetDrawParameters(OpaqueRenderables.cDrawParameters, OpaqueRenderables.cPipelines,
                OpaqueRenderables.cWireframePipelines, OpaqueRenderables.cHiddenInWireframe);
        }
        else
        {
            queue.SetDrawParameters(OpaqueRenderables.cDrawParameters,
                queue.PickingEnabled ? OpaqueRenderables.cSelectionPipelines : OpaqueRenderables.cPipelines);
        }

        ctx = Profiler.TracyCZoneN(1, "Overlays");
        OverlayRenderables.CullRenderables(frustum);
        OverlayRenderables.ProcessSceneVisibility(DrawFilter, DisplayGroup);
        OverlayRenderables.SubmitRenderables(overlayQueue, pipeline.Eye);
        overlayQueue.SetDrawParameters(OverlayRenderables.cDrawParameters,
            overlayQueue.PickingEnabled ? OverlayRenderables.cSelectionPipelines : OverlayRenderables.cPipelines);
        Profiler.TracyCZoneEnd(ctx);

    }
}
