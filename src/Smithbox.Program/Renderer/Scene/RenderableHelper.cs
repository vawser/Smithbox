using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;

namespace StudioCore.Renderer;

public static class RenderableHelper
{
    private static DbgPrimWireBox _regionBox;
    private static DbgPrimSolidBox _regionSolidBox;

    private static DbgPrimSolidBox _regionSolidBox_Enemy;
    private static DbgPrimSolidBox _regionSolidBox_Player;
    private static DbgPrimSolidBox _regionSolidBox_Default;
    private static DbgPrimWireBox _placeholderBox;

    // Fog volumes are centered on their position, unlike region boxes
    private static DbgPrimWireBox _fogVolumeBox;
    private static DbgPrimSolidBox _fogVolumeSolidBox;
    private static DbgPrimFogBox _fogVolumeFogBox;

    private static DbgPrimWireCylinder _regionCylinder;
    private static DbgPrimSolidCylinder _regionSolidCylinder;

    private static DbgPrimWireSphere _regionSphere;
    private static DbgPrimSolidSphere _regionSolidSphere;

    private static DbgPrimSolidSphere _regionSolidSphere_Interactable;

    private static DbgPrimWirePoint _regionPoint;
    private static DbgPrimSolidPoint _regionSolidPoint;

    private static DbgPrimWireSpheroidWithArrow _modelMarkerChr;
    private static DbgPrimWireWallBox _modelMarkerObj;
    private static DbgPrimWireSpheroidWithArrow _modelMarkerPlayer;
    private static DbgPrimWireWallBox _modelMarkerOther;

    private static DbgPrimWireSphere _dmyPoint;
    private static DbgPrimWireSphereForwardUp _dmySphereFwdUp;
    private static DbgPrimWireSphere _jointSphere;

    private static DbgPrimTree _modelMarkerTree;
    private static DbgPrimTree _modelMarkerBush;

    private static DbgPrimWireSphere _autoInvadeSphere;
    private static DbgPrimWireSphere _lightProbe;

    // Unit shapes, sized to each light by the proxy's LocalShape
    private static DbgPrimWireSphere _lightSphere;
    private static DbgPrimWireLightCone _lightCone;

    public static DbgPrimSolidSphere _placementOrb;

    public static DbgPrimSolidSphere _edgePoint_Start;
    public static DbgPrimSolidSphere _edgePoint_End;
    public static DbgPrimSolidSphere _edgePoint_Pull;

    /// <summary>
    /// These are initialized explicitly to ensure these meshes are created at startup time so that they don't share
    /// vertex buffer memory with dynamically allocated resources and cause the megabuffers to not be freed.
    /// </summary>
    public static void InitializeDebugMeshes()
    {
        // BOX
        _regionSolidBox = new DbgPrimSolidBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 1.0f, 0.5f),
            Color.Blue);

        _regionSolidBox_Default = new DbgPrimSolidBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 2.0f, 0.5f),
            Color.Cyan);

        _regionSolidBox_Enemy = new DbgPrimSolidBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 2.0f, 0.5f),
            Color.IndianRed);

        _regionSolidBox_Player = new DbgPrimSolidBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 2.0f, 0.5f),
            Color.DarkBlue);

        _placeholderBox = new DbgPrimWireBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 2.0f, 0.5f),
            Color.Blue);

        _regionBox = new DbgPrimWireBox(
            Transform.Default,
            new Vector3(-0.5f, 0.0f, -0.5f),
            new Vector3(0.5f, 1.0f, 0.5f),
            Color.Blue);

        _fogVolumeBox = new DbgPrimWireBox(
            Transform.Default,
            new Vector3(-0.5f),
            new Vector3(0.5f),
            Color.Gray);

        _fogVolumeSolidBox = new DbgPrimSolidBox(
            Transform.Default,
            new Vector3(-0.5f),
            new Vector3(0.5f),
            Color.Gray);

        _fogVolumeFogBox = new DbgPrimFogBox();

        // CYLINDER
        _regionSolidCylinder = new DbgPrimSolidCylinder(
            Transform.Default,
            1.0f,
            1.0f,
            12,
            Color.Blue);

        _regionCylinder = new DbgPrimWireCylinder(
            Transform.Default,
            1.0f,
            1.0f,
            12,
            Color.Blue);

        // SPHERE
        _regionSolidSphere = new DbgPrimSolidSphere(
            Transform.Default,
            1.0f,
            Color.Blue);

        _regionSolidSphere_Interactable = new DbgPrimSolidSphere(
            Transform.Default,
            1.0f,
            Color.AliceBlue);

        _regionSphere = new DbgPrimWireSphere(
            Transform.Default,
            1.0f,
            Color.Blue);

        // POINT
        _regionPoint = new DbgPrimWirePoint(
            Transform.Default,
            1.0f,
            Color.Yellow,
            1,
            4);

        _regionSolidPoint = new DbgPrimSolidPoint(
            Transform.Default,
            1.0f,
            Color.Blue);

        // DUMMY POLYGON
        _dmyPoint = CreateDummyMarker();

        _dmySphereFwdUp = new DbgPrimWireSphereForwardUp(
            Transform.Default,
            RenderSettings.Viewport.DummyMeshSize,
            Color.Yellow,
            Color.Blue,
            Color.White,
            1,
            4);

        // BONE
        _jointSphere = CreateBoneMarker();

        // MODEL MARKER
        _modelMarkerChr = new DbgPrimWireSpheroidWithArrow(
            Transform.Default,
            0.9f,
            Color.Firebrick,
            4,
            10,
            true);

        _modelMarkerObj = new DbgPrimWireWallBox(
            Transform.Default,
            new Vector3(-1.5f, 0.0f, -0.75f),
            new Vector3(1.5f, 2.5f, 0.75f),
            Color.Firebrick);

        _modelMarkerPlayer = new DbgPrimWireSpheroidWithArrow(
            Transform.Default,
            0.75f,
            Color.Firebrick,
            1,
            6,
            true);

        _modelMarkerOther = new DbgPrimWireWallBox(
            Transform.Default,
            new Vector3(-0.3f, 0.0f, -0.3f),
            new Vector3(0.3f, 1.8f, 0.3f),
            Color.Firebrick);

        _modelMarkerTree = new DbgPrimTree(
            Transform.Default,
            6f,    // Trunk height
            0.5f,  // Trunk width
            3f,    // Cluster radius
            Color.Brown,
            Color.Green);

        _modelMarkerBush = new DbgPrimTree(
            Transform.Default,
            0f,    // Trunk height
            0f,  // Trunk width
            1f,    // Cluster radius
            Color.Brown,
            Color.Green);

        _autoInvadeSphere = new DbgPrimWireSphere(
            Transform.Default,
            1.0f,
            Color.Red);

        // PLACEMENT
        _placementOrb = new DbgPrimSolidSphere(
            Transform.Default,
            0.1f,
            Color.Blue);

        // LIGHT
        _lightSphere = new DbgPrimWireSphere(
            Transform.Default,
            1.0f,
            Color.Yellow);

        _lightCone = new DbgPrimWireLightCone(Color.Yellow);

        // LIGHT PROBE
        _lightProbe = new DbgPrimWireSphere(
            Transform.Default,
            0.1f,
            Color.Yellow,
            2,
            2);

        // Edge Points
        _edgePoint_Start = new DbgPrimSolidSphere(
            Transform.Default,
            0.1f,
            Color.Blue);

        _edgePoint_End = new DbgPrimSolidSphere(
            Transform.Default,
            0.1f,
            Color.Red);

        _edgePoint_Pull = new DbgPrimSolidSphere(
            Transform.Default,
            0.1f,
            Color.Yellow);
    }

    public static void UpdateProxySizes()
    {
        // DUMMY POLYGON
        _dmyPoint = CreateDummyMarker();

        // BONE
        _jointSphere = CreateBoneMarker();
    }

    /// <summary>
    /// A dummy faces along its Forward vector, the marker's +Z, with its Upward vector, +Y, as up: the long arrow
    /// shows where it faces and the short one which way is up
    /// </summary>
    private static DbgPrimWireSphere CreateDummyMarker()
    {
        return new DbgPrimWireSphereWithArrows(
            Transform.Default,
            RenderSettings.Viewport.DummyMeshSize,
            Color.Blue,
            6,
            6,
            new DbgPrimWireSphereWithArrows.Arrow(Vector3.UnitZ, 3.5f, 0.9f),
            new DbgPrimWireSphereWithArrows.Arrow(Vector3.UnitY, 2.2f, 0.6f));
    }

    /// <summary>
    /// A bone points along its local +X, towards its children: four in five child bones lie along it in ER and DS3
    /// characters (Tools/BoneAxisSurvey)
    /// </summary>
    private static DbgPrimWireSphere CreateBoneMarker()
    {
        return new DbgPrimWireSphereWithArrows(
            Transform.Default,
            RenderSettings.Viewport.NodeMeshSize,
            Color.Blue,
            6,
            6,
            new DbgPrimWireSphereWithArrows.Arrow(Vector3.UnitX, 3.5f, 0.9f));
    }

    // BOX REGION
    public static DebugPrimitiveRenderableProxy GetBoxRegionProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Box_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Box_Region_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionBox);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // PLACEHOLDER
    public static DebugPrimitiveRenderableProxy GetDefaultBoxProxy(RenderScene scene)
    {
        return GetPlaceholderWireProxy(scene, _placeholderBox, Color.DarkCyan, Color.Cyan);
    }

    public static DebugPrimitiveRenderableProxy GetDefaultBoxFillProxy(RenderScene scene)
    {
        return GetPlaceholderFillProxy(scene, _regionSolidBox_Default, Color.DarkCyan, Color.Cyan);
    }

    public static DebugPrimitiveRenderableProxy GetPlayerBoxProxy(RenderScene scene)
    {
        return GetPlaceholderWireProxy(scene, _placeholderBox, Color.DarkBlue, Color.Blue);
    }

    public static DebugPrimitiveRenderableProxy GetPlayerBoxFillProxy(RenderScene scene)
    {
        return GetPlaceholderFillProxy(scene, _regionSolidBox_Player, Color.DarkBlue, Color.Blue);
    }

    public static DebugPrimitiveRenderableProxy GetEnemyBoxProxy(RenderScene scene)
    {
        return GetPlaceholderWireProxy(scene, _placeholderBox, Color.DarkRed, Color.Red);
    }

    public static DebugPrimitiveRenderableProxy GetEnemyBoxFillProxy(RenderScene scene)
    {
        return GetPlaceholderFillProxy(scene, _regionSolidBox_Enemy, Color.DarkRed, Color.Red);
    }

    public static DebugPrimitiveRenderableProxy GetInteractableSphereProxy(RenderScene scene)
    {
        return GetPlaceholderWireProxy(scene, _regionSphere, Color.Blue, Color.LightBlue);
    }

    public static DebugPrimitiveRenderableProxy GetInteractableSphereFillProxy(RenderScene scene)
    {
        return GetPlaceholderFillProxy(scene, _regionSolidSphere_Interactable, Color.Blue, Color.LightBlue);
    }

    private static DebugPrimitiveRenderableProxy GetPlaceholderWireProxy(RenderScene scene, IDbgPrim prim, Color baseColor, Color highlightColor)
    {
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, prim);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);

        return r;
    }

    private static DebugPrimitiveRenderableProxy GetPlaceholderFillProxy(RenderScene scene, IDbgPrim prim, Color baseColor, Color highlightColor)
    {
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, prim, Utils.GetDecimalColor(baseColor));

        // Placeholders are small, so unlike a region volume the fill stays clickable
        r.Pickable = true;
        r.Visible = true;
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, RenderSettings.Viewport.Viewport_Region_Selection_Fill_Alpha);

        return r;
    }

    // CYLINDER REGION
    public static DebugPrimitiveRenderableProxy GetCylinderRegionProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Cylinder_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Cylinder_Region_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionCylinder);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }


    // SPHERE REGION
    public static DebugPrimitiveRenderableProxy GetSphereRegionProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Sphere_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Sphere_Region_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionSphere);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // POINT REGION
    public static DebugPrimitiveRenderableProxy GetPointRegionProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Point_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Point_Region_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionPoint);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // EDGE POINT
    public static DebugPrimitiveRenderableProxy GetEdgePointProxy(RenderScene scene)
    {
        return GetEdgeWireProxy(scene, _regionPoint);
    }

    public static DebugPrimitiveRenderableProxy GetEdgePointFillProxy(RenderScene scene)
    {
        return GetEdgeFillProxy(scene, _regionSolidPoint);
    }

    public static DebugPrimitiveRenderableProxy GetEdgeSegmentProxy(RenderScene scene)
    {
        return GetEdgeWireProxy(scene, _regionCylinder);
    }

    public static DebugPrimitiveRenderableProxy GetEdgeSegmentFillProxy(RenderScene scene)
    {
        return GetEdgeFillProxy(scene, _regionSolidCylinder);
    }

    /// <summary>
    /// The wireframe of an EDGE marker in a colour (0-255 per channel): a sphere, or a cylinder for ledges, walls and
    /// pull lines. Drawn over the geometry when <paramref name="overlay"/> is set (the EDGE Editor's selected entry).
    /// </summary>
    public static DebugPrimitiveRenderableProxy GetEdgeMarkerWireProxy(RenderScene scene, bool cylinder, Vector3 color, bool overlay)
    {
        var tint = ColorHelper.GetTransparencyColor(color / 255.0f, RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha);

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, cylinder ? _regionCylinder : _regionPoint);

        r.Pickable = false;
        r.BaseColor = tint;
        r.HighlightedColor = tint;

        if (overlay)
        {
            r.RenderOverlay = true;
        }

        return r;
    }

    /// <summary>The translucent fill of an EDGE marker, see <see cref="GetEdgeMarkerWireProxy"/>.</summary>
    public static DebugPrimitiveRenderableProxy GetEdgeMarkerFillProxy(RenderScene scene, bool cylinder, Vector3 color)
    {
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, cylinder ? _regionSolidCylinder : _regionSolidPoint, color / 255.0f);

        r.Visible = true;

        return r;
    }

    private static DebugPrimitiveRenderableProxy GetEdgeWireProxy(RenderScene scene, IDbgPrim prim)
    {
        var color = ColorHelper.GetTransparencyColor(Color.Cyan, RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha);

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, prim);

        r.Pickable = false;
        r.BaseColor = color;
        r.HighlightedColor = color;

        return r;
    }

    private static DebugPrimitiveRenderableProxy GetEdgeFillProxy(RenderScene scene, IDbgPrim prim)
    {
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, prim, Utils.GetDecimalColor(Color.Cyan));

        r.Visible = true;

        return r;
    }

    // REGION SELECTION FILL
    public static DebugPrimitiveRenderableProxy GetBoxRegionFillProxy(RenderScene scene)
    {
        return GetRegionFillProxy(scene, _regionSolidBox, RenderSettings.Viewport.Viewport_Box_Region_Highlight_Color);
    }

    public static DebugPrimitiveRenderableProxy GetCylinderRegionFillProxy(RenderScene scene)
    {
        return GetRegionFillProxy(scene, _regionSolidCylinder, RenderSettings.Viewport.Viewport_Cylinder_Region_Highlight_Color);
    }

    public static DebugPrimitiveRenderableProxy GetSphereRegionFillProxy(RenderScene scene)
    {
        return GetRegionFillProxy(scene, _regionSolidSphere, RenderSettings.Viewport.Viewport_Sphere_Region_Highlight_Color);
    }

    public static DebugPrimitiveRenderableProxy GetPointRegionFillProxy(RenderScene scene)
    {
        return GetRegionFillProxy(scene, _regionSolidPoint, RenderSettings.Viewport.Viewport_Point_Region_Highlight_Color);
    }

    public static DebugPrimitiveRenderableProxy GetLightFillProxy(RenderScene scene)
    {
        return GetRegionFillProxy(scene, _regionSolidPoint, Utils.GetDecimalColor(Color.Yellow));
    }

    private static DebugPrimitiveRenderableProxy GetRegionFillProxy(RenderScene scene, IDbgPrim prim, Vector3 color)
    {
        var fillColor = ColorHelper.GetTransparencyColor(color, RenderSettings.Viewport.Viewport_Region_Selection_Fill_Alpha);

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, prim);

        r.RenderTranslucent = true;
        r.Pickable = false;
        r.Visible = false;
        r.BaseColor = fillColor;
        r.HighlightedColor = fillColor;

        return r;
    }

    // ENEMY AI DETECTION
    public static DebugPrimitiveRenderableProxy GetDetectionSphereProxy(RenderScene scene, Color color)
    {
        var wireColor = ColorHelper.GetTransparencyColor(color, RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha);

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionSphere);

        r.Pickable = false;
        r.BaseColor = wireColor;
        r.HighlightedColor = wireColor;

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetDetectionSphereFillProxy(RenderScene scene, Color color)
    {
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, _regionSolidSphere, Utils.GetDecimalColor(color));

        r.Visible = true;

        return r;
    }

    // LIGHT

    // Directional lights have no range or width, so their cone is a fixed size that only shows the direction
    private const float DirectionalLightConeLength = 2.0f;
    private const float DirectionalLightConeHalfAngle = 20.0f;

    // Keeps a cone's base finite: a spot light's FoV can reach 180 degrees
    private const float MaxLightConeHalfAngle = 85.0f;
    private const float MinLightConeHalfAngle = 0.5f;

    private const float MinLightRange = 0.1f;

    /// <summary>
    /// A unit sphere, sized to the light by <see cref="GetLightShape"/>.
    /// </summary>
    public static DebugPrimitiveRenderableProxy GetPointLightProxy(RenderScene scene)
    {
        return GetLightShapeProxy(scene, _lightSphere, RenderSettings.Viewport.Viewport_Point_Light_Highlight_Color);
    }

    /// <summary>
    /// A unit cone, sized to the light by <see cref="GetLightShape"/>.
    /// </summary>
    public static DebugPrimitiveRenderableProxy GetSpotLightProxy(RenderScene scene)
    {
        return GetLightShapeProxy(scene, _lightCone, RenderSettings.Viewport.Viewport_Spot_Light_Highlight_Color);
    }

    /// <summary>
    /// A unit cone, sized by <see cref="GetLightShape"/>.
    /// </summary>
    public static DebugPrimitiveRenderableProxy GetDirectionalLightProxy(RenderScene scene)
    {
        return GetLightShapeProxy(scene, _lightCone, RenderSettings.Viewport.Viewport_Directional_Light_Highlight_Color);
    }

    /// <summary>
    /// A plain diamond marker for any light type, used in Game mode where the light itself is drawn, so its shape
    /// would only hide it.
    /// </summary>
    public static DebugPrimitiveRenderableProxy GetLightMarkerProxy(RenderScene scene, BTL.LightType type)
    {
        var highlightColor = type switch
        {
            BTL.LightType.Spot => RenderSettings.Viewport.Viewport_Spot_Light_Highlight_Color,
            BTL.LightType.Directional => RenderSettings.Viewport.Viewport_Directional_Light_Highlight_Color,
            _ => RenderSettings.Viewport.Viewport_Point_Light_Highlight_Color
        };

        return GetLightShapeProxy(scene, _regionPoint, highlightColor);
    }

    /// <summary>
    /// The <see cref="DebugPrimitiveRenderableProxy.LocalShape"/> of a light's wireframe:
    /// a point light is a sphere of its radius;
    /// a spot light is a cone along its local Z, as long as its radius and as wide as its FoVs (the horizontal one
    /// across local X, the vertical one across local Y, each the same as the other when 0, as MapLightCollector
    /// shines it);
    /// a directional light, which has no range or width, is a fixed size cone along its local Z.
    /// </summary>
    public static Matrix4x4 GetLightShape(BTL.Light light)
    {
        var range = Math.Max(light.Radius, MinLightRange);

        switch (light.Type)
        {
            case BTL.LightType.Spot:
                var verticalFov = light.VerticalFov != 0.0f ? light.VerticalFov : light.HorizontalFov;
                var horizontalFov = light.HorizontalFov != 0.0f ? light.HorizontalFov : verticalFov;
                return GetLightConeShape(range, horizontalFov / 2.0f, verticalFov / 2.0f);

            case BTL.LightType.Directional:
                return GetLightConeShape(DirectionalLightConeLength, DirectionalLightConeHalfAngle, DirectionalLightConeHalfAngle);

            default:
                return Matrix4x4.CreateScale(range);
        }
    }

    /// <summary>
    /// Scales the unit cone of <see cref="DbgPrimWireLightCone"/> to a length and half angles in degrees.
    /// </summary>
    private static Matrix4x4 GetLightConeShape(float length, float horizontalHalfAngle, float verticalHalfAngle)
    {
        static float Spread(float halfAngle)
        {
            var clamped = Math.Clamp(Math.Abs(halfAngle), MinLightConeHalfAngle, MaxLightConeHalfAngle);
            return MathF.Tan(clamped * MathF.PI / 180.0f);
        }

        return Matrix4x4.CreateScale(length * Spread(horizontalHalfAngle), length * Spread(verticalHalfAngle), length);
    }

    private static DebugPrimitiveRenderableProxy GetLightShapeProxy(RenderScene scene, IDbgPrim prim, Vector3 highlightColor)
    {
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, prim);

        r.BaseColor = ColorHelper.GetTransparencyColor(Color.Yellow, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);

        return r;
    }

    // MODEL EDITOR
    public static DebugPrimitiveRenderableProxy GetDummyPolyRegionProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Dummy_Polygon_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Dummy_Polygon_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OverlayRenderables, _dmyPoint);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetDummyPolyForwardUpProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Dummy_Polygon_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Dummy_Polygon_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _dmySphereFwdUp);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetBonePointProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Bone_Marker_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Bone_Marker_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OverlayRenderables, _jointSphere);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // Tree
    public static DebugPrimitiveRenderableProxy GetTreeProxy(MeshRenderables renderables)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Box_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Box_Region_Highlight_Color;
        var transparency = 50.0f;

        DebugPrimitiveRenderableProxy r = new(renderables, _modelMarkerTree, false);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetSpeedTreeProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Box_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Box_Region_Highlight_Color;
        var transparency = 50.0f;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _modelMarkerTree);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);

        return r;
    }

    // Asset
    public static DebugPrimitiveRenderableProxy GetPartProxy(MeshRenderables renderables)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Sphere_Region_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Sphere_Region_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(renderables, _regionSphere);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetPlacementOrbProxy(RenderScene scene)
    {
        var baseColor = Utils.GetDecimalColor(Color.Purple);
        var highlightColor = Utils.GetDecimalColor(Color.Purple);
        var transparency = 25.0f;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _placementOrb);

        r.RenderOverlay = true;
        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // AUTO INVADE SPHERE REGION
    public static DebugPrimitiveRenderableProxy GetAutoInvadeSphereProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Auto_Invade_Marker_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Auto_Invade_Marker_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionSphere);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // MULTIPLAYER WALL PANEL
    // The unit boxes stand on the origin, so a panel scaled to its size rises from its position
    public static DebugPrimitiveRenderableProxy GetMultiPlayerWallProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_MultiPlayer_Wall_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_MultiPlayer_Wall_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionBox);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetMultiPlayerWallFillProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_MultiPlayer_Wall_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_MultiPlayer_Wall_Highlight_Color;

        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, _regionSolidBox, baseColor);

        // Like a placeholder, the fill is the panel, so it is always displayed and clickable
        r.Pickable = true;
        r.Visible = true;
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, RenderSettings.Viewport.Viewport_Region_Selection_Fill_Alpha);

        return r;
    }

    // FOG VOLUME
    // The fog itself, which is always displayed. The box around it is only displayed while it is selected.
    public static FogVolumeRenderableProxy GetFogVolumeProxy(RenderScene scene)
    {
        return new FogVolumeRenderableProxy(scene.OpaqueRenderables, _fogVolumeFogBox);
    }

    public static DebugPrimitiveRenderableProxy GetFogVolumeWireProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Fog_Volume_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Fog_Volume_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _fogVolumeBox);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        r.Visible = false;

        return r;
    }

    /// <summary>A wire box from -0.5 to 0.5, not pickable, placed and sized by its world matrix.</summary>
    public static DebugPrimitiveRenderableProxy GetUnitBoxWireProxy(RenderScene scene, Color color)
    {
        var wireColor = ColorHelper.GetTransparencyColor(color, RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha);

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _fogVolumeBox);

        r.Pickable = false;
        r.BaseColor = wireColor;
        r.HighlightedColor = wireColor;

        return r;
    }

    /// <summary>A translucent solid box from -0.5 to 0.5, not pickable, placed and sized by its world matrix.</summary>
    public static DebugPrimitiveRenderableProxy GetUnitBoxFillProxy(RenderScene scene, Color color)
    {
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, _fogVolumeSolidBox, Utils.GetDecimalColor(color));

        r.Visible = true;

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetFogVolumeFillProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Fog_Volume_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Fog_Volume_Highlight_Color;

        // Not clickable, as fog volumes are often bigger than the map pieces in them
        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, _fogVolumeSolidBox, baseColor);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, RenderSettings.Viewport.Viewport_Region_Selection_Fill_Alpha);

        return r;
    }

    // MISSION AREA LIMIT EDGE
    // Built as the multiplayer wall panels are, as both are walls that rise from a line
    public static DebugPrimitiveRenderableProxy GetMapLimitEdgeProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Map_Limit_Wall_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Map_Limit_Wall_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionBox);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);

        return r;
    }

    public static DebugPrimitiveRenderableProxy GetMapLimitEdgeFillProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Map_Limit_Wall_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Map_Limit_Wall_Highlight_Color;

        DebugPrimitiveRenderableProxy r = GetRegionFillProxy(scene, _regionSolidBox, baseColor);

        r.Pickable = true;
        r.Visible = true;
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, RenderSettings.Viewport.Viewport_Region_Selection_Fill_Alpha);

        return r;
    }

    // LIGHT PROBE SPHERE REGION
    public static DebugPrimitiveRenderableProxy GetLightProbeSphereProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Graphics.GFX_Renderable_LightProbeSphere_BaseColor;
        var highlightColor = RenderSettings.Graphics.GFX_Renderable_LightProbeSphere_HighlightColor;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _lightProbe);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }

    // LEVEL CONNECTOR SPHERE REGION
    public static DebugPrimitiveRenderableProxy GetLevelConnectorSphereProxy(RenderScene scene)
    {
        var baseColor = RenderSettings.Viewport.Viewport_Level_Connector_Marker_Base_Color;
        var highlightColor = RenderSettings.Viewport.Viewport_Level_Connector_Marker_Highlight_Color;
        var transparency = RenderSettings.Graphics.GFX_Renderable_Default_Wireframe_Alpha;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _regionSphere);

        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }
    public static DebugPrimitiveRenderableProxy GetEdgePoint_Start(RenderScene scene)
    {
        var baseColor = Utils.GetDecimalColor(Color.Blue);
        var highlightColor = Utils.GetDecimalColor(Color.Blue);
        var transparency = 25.0f;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _edgePoint_Start);

        r.RenderOverlay = true;
        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }
    public static DebugPrimitiveRenderableProxy GetEdgePoint_End(RenderScene scene)
    {
        var baseColor = Utils.GetDecimalColor(Color.Red);
        var highlightColor = Utils.GetDecimalColor(Color.Red);
        var transparency = 25.0f;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _edgePoint_End);

        r.RenderOverlay = true;
        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }
    public static DebugPrimitiveRenderableProxy GetEdgePoint_Pull(RenderScene scene)
    {
        var baseColor = Utils.GetDecimalColor(Color.Yellow);
        var highlightColor = Utils.GetDecimalColor(Color.Yellow);
        var transparency = 25.0f;

        DebugPrimitiveRenderableProxy r = new(scene.OpaqueRenderables, _edgePoint_Pull);

        r.RenderOverlay = true;
        r.BaseColor = ColorHelper.GetTransparencyColor(baseColor, transparency);
        r.HighlightedColor = ColorHelper.GetTransparencyColor(highlightColor, transparency);
        //ColorHelper.ApplyColorVariance(r);

        return r;
    }
}
