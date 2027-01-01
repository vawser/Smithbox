using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.CutsceneEditor;
using StudioCore.Editors.FxEditor;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ProjectileEditor;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;
using Veldrid;
using Veldrid.Sdl2;
using Veldrid.Utilities;

namespace StudioCore.Editors.Viewport;

/// <summary>
/// A viewport is a virtual (i.e. render to texture/render target) view of a scene. It can receive input events to
/// transform the view within a virtual canvas, or it can be manually configured for say rendering thumbnails
/// </summary>
public class VulkanViewport : IViewport
{
    public IUniverse Owner;

    public readonly string ID = "";

    public ViewportActionManager ActionManager;
    public GraphicsDevice Device;

    public Gizmos Gizmos;

    public ViewportGrid PrimaryGrid;
    public ViewportGrid SecondaryGrid;
    public ViewportGrid TertiaryGrid;

    /// <summary>
    /// Gizmo target for grid movement mode, see <see cref="ViewportGridMovement" />.
    /// </summary>
    private ViewportGridGizmoTarget GridGizmoTarget;

    public RenderScene RenderScene;
    public ViewportSelection ViewportSelection;
    public SceneRenderPipeline ViewPipeline;

    public Veldrid.Viewport RenderViewport;

    public ViewportMenu ViewportMenu;
    public ViewportOverlay ViewportOverlay;
    public ResourceLoadWindow ResourceLoadWindow;

    public ClickSelection ClickSelection;
    public BoxSelection BoxSelection;

    /// <summary>
    /// If true, the user can interact with the viewport.
    /// </summary>
    private bool CanInteract;

    /// <summary>
    /// X coordinate of the user's cursor
    /// </summary>
    private int CursorX;

    /// <summary>
    /// Y coordinate of the user's cursor
    /// </summary>
    private int CursorY;

    /// <summary>
    /// If true, the viewport is visible.
    /// </summary>
    private bool IsViewportVisible;

    /// <summary>
    /// If true, the viewport window has been selected.
    /// </summary>
    public bool IsViewportSelected { get; set; }

    /// <summary>
    /// The dock node this viewport was last displayed in.
    /// </summary>
    public uint LastDockId { get; private set; }

    /// <summary>
    /// Viewport window position: X coordinate
    /// </summary>
    public int X;

    /// <summary>
    /// Viewport window position: Y coordinate
    /// </summary>
    public int Y;

    /// <summary>
    /// The viewport camera
    /// </summary>
    public ViewportCamera ViewportCamera { get; }

    /// <summary>
    /// The width of the viewport window.
    /// </summary>
    public int Width { get; private set; }

    /// <summary>
    /// The height of the viewport window.
    /// </summary>
    public int Height { get; private set; }

    // X, Y, Width and Height are in ImGui's coordinates, as InputManager.MousePosition is, for the mouse tests. With
    // multi-viewports those are desktop coordinates, so the scene is composited at RenderViewport instead: the same
    // rectangle, in the pixels of the framebuffer of the OS window the viewport's ImGui window is on. With one window
    // the two are the same (UI Flexibility Plan.md, section 8, split view).

    /// <summary>The ImGui viewport (OS window) this viewport's window was on when last displayed</summary>
    public uint ImGuiViewportId { get; private set; }

    /// <summary>A point in ImGui's coordinates (as X and Y are) in the coordinates of this viewport's OS window</summary>
    public Vector2 ToWindowPoint(Vector2 point) => point - PlatformViewports.GetOrigin(ImGuiViewportId);

    /// <summary>The OS window this viewport is on, for grabbing, hiding and warping the mouse</summary>
    public Sdl2Window OsWindow => PlatformViewports.GetWindow(ImGuiViewportId, Smithbox.Instance._context.Window);

    /// <summary>Takes this viewport's tone mapped scene off the GPU, for the render snapshots</summary>
    public ViewportSnapshot Snapshot { get; } = new();

    /// <summary>
    ///     While set, the scene is drawn at this size whatever the window's, so render snapshots are the same size on
    ///     every run. The scene may run past the window's edge meanwhile. Overlays such as the grid are hidden too.
    /// </summary>
    public (int Width, int Height)? CaptureSize { get; set; }

    /// <summary>
    ///     While set, the scene is rendered (and can be snapshot) even when the window isn't shown this frame: an
    ///     offscreen capture (<see cref="ViewportCapture" />) drives it. Nothing goes to the screen unless the window is shown.
    /// </summary>
    public bool OffscreenCapture { get; set; }

    /// <summary>The <see cref="ViewportCapture.FrameIndex" /> of the last frame this viewport was drawn in</summary>
    public long LastDrawFrame { get; private set; } = -1;

    private bool Instantiated = false;

    public bool Visible = false;

    public bool IsActiveViewport = false;

    /// <summary>
    ///     While set, the camera ignores the user's fly and orbit input, as something else places it every frame.
    /// </summary>
    public bool CameraInputLocked;

    public VulkanViewport(IUniverse owner, string id, int width, int height, RenderScene scene)
    {
        Owner = owner;

        ID = id;

        ViewportMenu = new(this);
        ViewportOverlay = new(this);
        ResourceLoadWindow = new();

        Width = width;
        Height = height;
        Device = Smithbox.Instance._context.Device;

        float depth = Device.IsDepthRangeZeroToOne ? 1 : 0;

        RenderViewport = new Veldrid.Viewport(0, 0, Width, Height, depth, 1.0f - depth);
        ViewportCamera = new ViewportCamera(this, new Rectangle(0, 0, Width, Height));

        if (owner is MapUniverse mapUniverse)
        {
            RenderScene = scene;
            ViewportSelection = mapUniverse.View.ViewportSelection;
            ActionManager = mapUniverse.View.ViewportActionManager;
        }

        if (owner is ModelUniverse modelUniverse)
        {
            RenderScene = modelUniverse.View.RenderScene;
            ViewportSelection = modelUniverse.View.ViewportSelection;
            ActionManager = modelUniverse.View.ViewportActionManager;
        }

        if (owner is TimeActUniverse timeActUniverse)
        {
            RenderScene = timeActUniverse.View.RenderScene;
            ViewportSelection = timeActUniverse.View.ViewportSelection;
            ActionManager = timeActUniverse.View.ViewportActionManager;
        }

        if (owner is GparamUniverse gparamUniverse)
        {
            RenderScene = gparamUniverse.View.RenderScene;
            ViewportSelection = gparamUniverse.View.ViewportSelection;
            ActionManager = gparamUniverse.View.ViewportActionManager;
        }

        if (owner is FxUniverse fxUniverse)
        {
            RenderScene = fxUniverse.RenderScene;
            ViewportSelection = fxUniverse.ViewportSelection;
            ActionManager = fxUniverse.ViewportActionManager;
        }

        if (owner is CutsceneUniverse cutsceneUniverse)
        {
            RenderScene = cutsceneUniverse.RenderScene;
            ViewportSelection = cutsceneUniverse.ViewportSelection;
            ActionManager = cutsceneUniverse.ViewportActionManager;
        }

        if (owner is ProjectileUniverse projectileUniverse)
        {
            RenderScene = projectileUniverse.RenderScene;
            ViewportSelection = projectileUniverse.ViewportSelection;
            ActionManager = projectileUniverse.ViewportActionManager;
        }

        if (owner is StudioCore.Editors.FaceGenEditor.FaceGenUniverse faceGenUniverse)
        {
            RenderScene = faceGenUniverse.RenderScene;
            ViewportSelection = faceGenUniverse.ViewportSelection;
            ActionManager = faceGenUniverse.ViewportActionManager;
        }

        if (owner is StudioCore.Editors.AnimationEditor.AnimationUniverse animationUniverse)
        {
            RenderScene = animationUniverse.RenderScene;
            ViewportSelection = animationUniverse.ViewportSelection;
            ActionManager = animationUniverse.ViewportActionManager;
        }

        if (owner is StudioCore.Editors.LuaEditor.LuaUniverse luaUniverse)
        {
            RenderScene = luaUniverse.RenderScene;
            ViewportSelection = luaUniverse.ViewportSelection;
            ActionManager = luaUniverse.ViewportActionManager;
        }

        if (owner is StudioCore.Editors.BehaviorEditor.BehaviorUniverse behaviorUniverse)
        {
            RenderScene = behaviorUniverse.RenderScene;
            ViewportSelection = behaviorUniverse.ViewportSelection;
            ActionManager = behaviorUniverse.ViewportActionManager;
        }

        if (RenderScene != null && Device != null)
        {
            ViewPipeline = new SceneRenderPipeline(RenderScene, Device, width, height);

            // The screen effects run here, TAA among them, which the scene is jittered for
            ViewPipeline.AllowTaa = true;

            // The irradiance volume table holds the Map Editor's loaded maps
            ViewPipeline.UseIrradianceVolumes = Owner is MapUniverse;

            // So is the lighting of their GPARAMs, and their BTL lights
            ViewPipeline.UseMapLighting = Owner is MapUniverse;
            ViewPipeline.UseMapLights = Owner is MapUniverse;

            // Game mode lights its maps with their BTL lights alone for a game whose profile asks for it (DS3)
            ViewPipeline.CanReduceToMapLights = Owner is MapUniverse;

            // The Model, Time Act and FX Editors have no map, so they borrow the lighting and a volume of one
            var environmentProject = owner switch
            {
                ModelUniverse model => model.Project,
                TimeActUniverse timeAct => timeAct.Project,
                FxUniverse fx => fx.Project,
                CutsceneUniverse cutscene => cutscene.Project,
                ProjectileUniverse projectile => projectile.Project,
                StudioCore.Editors.FaceGenEditor.FaceGenUniverse faceGen => faceGen.Project,
                StudioCore.Editors.AnimationEditor.AnimationUniverse animation => animation.Project,
                StudioCore.Editors.LuaEditor.LuaUniverse lua => lua.Project,
                StudioCore.Editors.BehaviorEditor.BehaviorUniverse behavior => behavior.Project,
                _ => null
            };

            if (environmentProject?.Handler.ViewportEnvironment is { } environment && environment.CanUse())
            {
                ViewPipeline.UseMapLighting = true;
                ViewPipeline.MapLightingSource = () => environment.ActiveLighting;

                if (environment.Table != null)
                {
                    ViewPipeline.UseIrradianceVolumes = true;
                    ViewPipeline.VolumeTable = environment.Table;
                }
            }

            // The Gparam Editor shows a map of its own, lit by the GPARAM it has selected, unsaved edits and all.
            // The viewport is made while its window is, so the window is looked up when the lighting is drawn.
            if (owner is GparamUniverse gparamOwner &&
                GparamProfile.For(gparamOwner.Project.Descriptor.ProjectType).Supported)
            {
                var gparamView = gparamOwner.View;

                ViewPipeline.UseMapLighting = true;
                ViewPipeline.MapLightingSource = () => gparamView.ViewportWindow?.Lighting;
            }

            // Its map's volumes go in a table of its own, and its BTL lights in the shared one, which the editor in
            // focus fills (see GparamMapEnvironment)
            if (owner is GparamUniverse gparamMap)
            {
                ViewPipeline.UseMapLights = true;

                if (gparamMap.Environment.VolumeTable != null)
                {
                    ViewPipeline.UseIrradianceVolumes = true;
                    ViewPipeline.VolumeTable = gparamMap.Environment.VolumeTable;
                }
            }

            ViewportCamera.UpdateProjectionMatrix();

            // The scene is drawn into the pipeline's HDR target, which is the size of the viewport, on the
            // offscreen list. Something has to be bound for its draws, so a hidden viewport keeps a 1x1 target.
            ViewPipeline.SetViewportSetupAction((d, cl) =>
            {
                ViewPipeline.Target.EnsureSize(d, (uint)Math.Max(Width, 1), (uint)Math.Max(Height, 1));
                ViewPipeline.Target.BeginScene(cl, ViewPipeline.BackgroundColor);
            });

            // The overlays are drawn on the swapchain, once the scene has been tone mapped onto it, so their colors
            // are kept as they are
            ViewPipeline.SetOverlayViewportSetupAction((d, cl) =>
            {
                // A snapshot taken frames ago is read once they are done
                Snapshot.Update(d);
                ViewPipeline.Oracle.Update(d);

                // The scene is processed when the window is shown, or for an offscreen capture
                var sceneShown = IsViewportVisible || OffscreenCapture;

                // The Map Editor's region icons are tested against this frame's scene depth
                if (IsViewportVisible)
                {
                    ViewPipeline.IconOcclusion?.Run(d, cl);
                }

                // The screen effects run on the scene first, binding their own targets
                var frameLighting = ViewPipeline.ActiveMapLighting;
                var toneMapSource = sceneShown
                    ? ViewPipeline.PostProcess.Run(d, cl, ViewPipeline.Target, frameLighting, ViewPipeline.PostEffects)
                    : null;

                // A debug view of display values is shown as it is, and so is Editor mode's fullbright albedo, which
                // no exposure or curve should change; Game mode reduced to the map's lights keeps Editor mode's base,
                // so it is shown the same way
                var passThrough = ViewPipeline.SurfaceView.ShowsDisplayValues || !RenderMode.IsGame ||
                                  ViewPipeline.MapLightsOnly;

                // With FXAA the tone map goes into its image first, and FXAA takes that to the screen
                var fxaa = sceneShown && ViewPipeline.PostEffects && ViewPipeline.Fxaa.IsActive(frameLighting);

                if (fxaa)
                {
                    ViewPipeline.Fxaa.BeginImage(d, cl, ViewPipeline.Target);
                    ViewPipeline.ToneMap.Draw(d, cl, toneMapSource, FxaaPass.ImageOutputs, Vector2.Zero,
                        frameLighting, ViewPipeline.AutoExposure, passThrough);
                }

                // A requested snapshot draws the same image into a target of its own, before the overlays
                if (sceneShown && Snapshot.Pending)
                {
                    Snapshot.Record(d, cl, ViewPipeline, toneMapSource, frameLighting, passThrough, fxaa);
                }

                // The image and the overlays after it go to the OS window the viewport's ImGui window is on: the main
                // window's swapchain, or a popped-out window's. Every window's swapchain has the same formats, so the
                // overlays' pipelines, made for the main one, suit them all.
                var output = PlatformViewports.GetFramebuffer(d, ImGuiViewportId);

                // A window that has just left the main one has no OS window for a frame or two, while the backend
                // makes it: the image isn't drawn into the main window at the wrong place meanwhile
                var hasOutput = !PlatformViewports.IsBackendRunning || ImGuiViewportId == PlatformViewports.MainViewportId ||
                                output != d.SwapchainFramebuffer;

                cl.SetFramebuffer(output);
                cl.SetViewport(0, RenderViewport);

                // The overlays that follow are clipped away then too (SetFramebuffer resets the clip for the next)
                if (!hasOutput)
                {
                    cl.SetScissorRect(0, 0, 0, 0, 0);
                }

                if (IsViewportVisible && hasOutput)
                {
                    var offset = new Vector2(RenderViewport.X, RenderViewport.Y);

                    if (fxaa)
                    {
                        ViewPipeline.Fxaa.Draw(d, cl, output.OutputDescription, offset, frameLighting);
                    }
                    else
                    {
                        ViewPipeline.ToneMap.Draw(d, cl, toneMapSource, output.OutputDescription,
                            offset, frameLighting, ViewPipeline.AutoExposure, passThrough);
                    }
                }
                IsViewportVisible = false;
                cl.ClearDepthStencil(0);
            });

            if (owner is MapUniverse || owner is ModelUniverse || owner is TimeActUniverse || owner is GparamUniverse || owner is FxUniverse || owner is CutsceneUniverse || owner is ProjectileUniverse ||
                owner is StudioCore.Editors.FaceGenEditor.FaceGenUniverse || owner is StudioCore.Editors.LuaEditor.LuaUniverse ||
                owner is StudioCore.Editors.AnimationEditor.AnimationUniverse ||
                owner is StudioCore.Editors.BehaviorEditor.BehaviorUniverse)
            {
                Gizmos = new Gizmos(this, RenderScene.OverlayRenderables);

                PrimaryGrid = new ViewportGrid(RenderScene.OpaqueRenderables);
                SecondaryGrid = new ViewportGrid(RenderScene.OpaqueRenderables);
                TertiaryGrid = new ViewportGrid(RenderScene.OpaqueRenderables);
            }

            ClickSelection = new(this);
            BoxSelection = new(this);
        }

        Instantiated = true;
    }

    /// <summary>
    ///     Releases the viewport's render pipeline (its targets, passes and queues), gizmos and grids, for a viewport
    ///     that is being closed. GPU resources are released once frames in flight are done with them. The viewport
    ///     must not be displayed, updated or drawn afterwards. The render scene isn't touched, as it can be shared.
    /// </summary>
    public void Dispose()
    {
        Snapshot.Dispose();
        Gizmos?.Dispose();
        PrimaryGrid?.Dispose();
        SecondaryGrid?.Dispose();
        TertiaryGrid?.Dispose();
        ViewPipeline?.Dispose();

        Visible = false;
        IsActiveViewport = false;
    }

    public void Display()
    {
        // The resource load panel ends at the very bottom of the window, which would otherwise make it scrollable
        var flags = ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoNav | ImGuiWindowFlags.MenuBar
            | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse
            | EditorHost.AppearingFlags;

        ImGui.PushStyleColor(ImGuiCol.WindowBg, new Vector4(0, 0, 0, 0)); // Transparent

        if (ImGui.Begin($@"{LOC.Get("VIEWPORT_Window_Name")}###{ID}", flags))
        {
            Visible = true;

            LastDockId = ImGui.GetWindowDockID();

            HandleMapEditorFocus();
            HandleModelEditorFocus();
            HandleTimeActEditorFocus();
            HandleGparamEditorFocus();
            HandleFxEditorFocus();
            HandleCutsceneEditorFocus();
            HandleProjectileEditorFocus();
            HandleFaceGenEditorFocus();
            HandleAnimationEditorFocus();
            HandleLuaEditorFocus();
            HandleBehaviorEditorFocus();

            HandleCompass();

            ViewportMenu.Draw();
            ViewportOverlay.Draw();

            // The OS window the scene is composited into this frame; a popped-out editor's is a window of its own
            ImGuiViewportId = ImGui.GetWindowViewport().ID;

            Vector2 p = ImGui.GetWindowPos();
            Vector2 s = ImGui.GetWindowSize();

            // The viewport gives up the space that the resource load panel needs
            var loadPanelHeight = (int)(IsFocusedViewport() ? ResourceLoadWindow.GetHeight(s) : 0);

            Rectangle newViewportSize = new((int)p.X, (int)p.Y + 3, (int)s.X, (int)s.Y - 3 - loadPanelHeight);

            // Render snapshots are drawn at their own size, so every run's images match
            if (CaptureSize is { } captureSize)
            {
                newViewportSize = new Rectangle(newViewportSize.X, newViewportSize.Y, captureSize.Width, captureSize.Height);
            }

            ResizeViewport(Device, newViewportSize);

            // Inputs
            if (Owner is MapUniverse walkUniverse && walkUniverse.View.FirstPersonTool.TakeViewportFocus(this) ||
                Owner is IViewportWalkerHost { Walker: { } walker } && walker.TakeViewportFocus(this))
            {
                // Starting to walk: the keys go to the viewport, not to the button that started it
                ImGui.SetWindowFocus();
            }

            if (InputManager.IsMouseDown(MousebindID.Viewport_Enable_Viewport_Movement) && MouseInViewport())
            {
                ImGui.SetWindowFocus();
                IsViewportSelected = true;
            }
            else if (!InputManager.IsMouseDown(MousebindID.Viewport_Enable_Viewport_Movement))
            {
                IsViewportSelected = false;
            }

            // While edits are paused (maps loading in the Map Editor, whose scene isn't drawn then anyway), the gizmo,
            // painting and the tools' drags don't start; the camera still moves
            CanInteract = ImGui.IsWindowFocused() && ActionManager?.IsEditLocked != true;

            ClickSelection.Update();

            // Dragging paints while walls are being painted, so it mustn't start a box selection
            if (!IsWallPainting())
            {
                BoxSelection.Update();
            }

            if (loadPanelHeight > 0)
            {
                ResourceLoadWindow.Display(p, s, loadPanelHeight);
            }

            IsViewportVisible = true;
        }
        else
        {
            Visible = false;
        }

        ImGui.End();
        ImGui.PopStyleColor();
    }

    public void Draw(GraphicsDevice device, CommandList cl)
    {
        // A viewport not shown this frame (a tab behind another, a collapsed window) submits no scene, so its queues
        // run empty and its shadows aren't drawn; the post effects already skip it. It keeps drawing while a material
        // capture or a Snap to Floor is under way, as those read its scene. IsViewportVisible is this frame's, set
        // when the window was displayed, before this.
        if (!IsViewportVisible && !OffscreenCapture && !ViewPipeline.Oracle.Pending && ViewPipeline.SnapDepth?.Busy != true)
        {
            ViewPipeline.LightClusters.Skip();
            Gizmos.CameraPosition = ViewportCamera.CameraTransform.Position;
            return;
        }

        LastDrawFrame = ViewportCapture.FrameIndex;

        ViewportCamera.UpdateProjectionMatrix(true);

        // An orthographic view's shadows are centred on the focus
        ViewPipeline.FocusDepth = ViewportCamera.FocusDistance;

        // The scene's pixels start at the viewport's corner, in its own target; the overlays' are the window's
        ViewPipeline.UpdateSceneParameters(ViewportCamera.ProjectionMatrix, ViewportCamera.DrawnViewMatrix,
            ViewportCamera.CameraTransform.Position, CursorX, CursorY, (int)RenderViewport.X, (int)RenderViewport.Y);

        ViewPipeline.RenderScene(ViewportCamera.Frustum);

        Gizmos.CameraPosition = ViewportCamera.CameraTransform.Position;
    }

    public bool Update(Sdl2Window window, float dt)
    {
        if (!Instantiated)
            return false;

        // Callers pass the main window; the mouse is grabbed, warped and read in the window the viewport is on
        window = PlatformViewports.GetWindow(ImGuiViewportId, window);

        // Walking in first person takes all of this viewport's input: no gizmo, picking or camera keys
        if (Owner is MapUniverse walkUniverse && walkUniverse.View.FirstPersonTool.UpdateWalking(this, window, dt))
            return true;

        // Another editor's first person mode (the Lua Editor's)
        if (Owner is IViewportWalkerHost { Walker: { } walker } && walker.UpdateWalking(this, window, dt))
            return true;

        // The ray is from the cursor's place in the viewport, both in ImGui's coordinates. The scene's picking takes
        // the cursor in the pixels of the framebuffer the viewport is composited to, as RenderViewport is.
        Vector2 pos = InputManager.MousePosition;
        Ray ray = GetRay(pos.X - X, pos.Y - Y);
        var framebufferCursor = ToWindowPoint(pos);
        CursorX = (int)framebufferCursor.X;
        CursorY = (int)framebufferCursor.Y;

        UpdateGizmoTarget();

        Gizmos.Update(ray, CanInteract && MouseInViewport(), IsActiveViewport);

        UpdateGrids();

        bool kbbusy = false;

        var canPick = !Gizmos.IsMouseBusy() && !BoxSelection.IsBoxSelecting() && CanInteract && MouseInViewport();

        // Only the active viewport is updated, so it is the one that paints
        var painting = Owner is MapUniverse mapUniverse &&
                       mapUniverse.View.WallPaintTool.HandleViewportInput(ray, canPick);

        // Dragging a collision vertex takes the clicks too
        if (Owner is MapUniverse collisionUniverse &&
            collisionUniverse.View.CollisionEditorTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // So does placing or picking a point of the Light Shell tool's shape
        if (Owner is MapUniverse lightShellUniverse &&
            lightShellUniverse.View.LightShellTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // So does picking a navmesh face in the Navigation tool
        if (Owner is MapUniverse navigationUniverse &&
            navigationUniverse.View.NavigationTool.HandleViewportInput(ray, canPick))
        {
            painting = true;
        }

        // And placing or picking a ruler point
        if (Owner is MapUniverse rulerUniverse &&
            rulerUniverse.View.RulerTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // The Map List's tile outlines (takes no clicks)
        if (Owner is MapUniverse tileUniverse)
        {
            tileUniverse.View.TileOutlineTool.Update(this);
            tileUniverse.View.ForbiddenRegionTool.Update(this);
        }

        // And placing a point in the Create tool's Create at Point tab
        if (Owner is MapUniverse createUniverse &&
            createUniverse.View.CreateAction.CreateAtPoint.HandleViewportInput(this, canPick))
        {
            painting = true;
        }

        // And picking and dragging EDGE points in the EDGE Editor
        if (Owner is MapUniverse edgeUniverse &&
            edgeUniverse.View.EdgeEditorTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And picking and placing forbidden region boxes in the Forbidden Region Editor
        if (Owner is MapUniverse mfrUniverse &&
            mfrUniverse.View.MfrEditorTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And picking, moving and placing EDGE points in the Model Editor's EDGE Editor
        if (Owner is ModelUniverse modelEdgeUniverse &&
            modelEdgeUniverse.View.EdgeEditorTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And brushing or painting collision in the Model Editor's Collision tool
        if (Owner is ModelUniverse modelCollisionUniverse &&
            modelCollisionUniverse.View.CollisionTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And clicking a region's icon, with the Region Icons viewport filter on
        if (!painting && Owner is MapUniverse regionIconUniverse &&
            regionIconUniverse.View.RegionIconTool.HandleViewportInput(this, canPick))
        {
            painting = true;
        }

        // And clicking a bone's joint in the Animation Editor
        if (Owner is StudioCore.Editors.AnimationEditor.AnimationUniverse animationPickUniverse &&
            animationPickUniverse.View.ViewportWindow.HandleViewportInput(this, canPick))
        {
            painting = true;
        }

        // And clicking an event's shape (a hitbox, a bullet, an effect or sound marker) in the Time Act Editor
        if (!painting && Owner is TimeActUniverse timeActPickUniverse &&
            timeActPickUniverse.View.ViewportWindow.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And placing the cut's player in the Cutscene Editor (Place Player > Pick in Viewport)
        if (Owner is CutsceneUniverse cutsceneUniverse &&
            cutsceneUniverse.View.ViewportPick.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        // And picking the First Person tool's spawn
        if (Owner is MapUniverse firstPersonUniverse &&
            firstPersonUniverse.View.FirstPersonTool.HandleViewportInput(this, ray, canPick))
        {
            painting = true;
        }

        if (canPick)
        {
            // Another source drives the camera (looking through a cutscene camera): no fly or orbit input
            if (!CameraInputLocked)
                kbbusy = ViewportCamera.UpdateInput(window, dt);

            if (!painting)
            {
                ClickSelection.HandlePickingRequest();
            }
        }

        //Gizmos.DebugGui();
        return kbbusy;
    }

    /// <summary>
    /// True if this is the viewport the user last used, out of the viewports in all of the editor's views.
    /// Unlike <see cref="IsActiveViewport"/>, this stays true when the mouse leaves the viewport.
    /// </summary>
    private bool IsFocusedViewport()
    {
        if (Owner is MapUniverse mapUniverse)
        {
            var view = mapUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportHandler.ActiveViewport?.Viewport == this;
        }

        if (Owner is ModelUniverse modelUniverse)
        {
            var view = modelUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportWindow.Viewport == this;
        }

        if (Owner is TimeActUniverse timeActUniverse)
        {
            var view = timeActUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportWindow.Viewport == this;
        }

        if (Owner is GparamUniverse gparamUniverse)
        {
            var view = gparamUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportWindow.Viewport == this;
        }

        if (Owner is FxUniverse fxUniverse)
        {
            var view = fxUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportWindow?.Viewport == this;
        }

        if (Owner is CutsceneUniverse cutsceneUniverse)
        {
            var view = cutsceneUniverse.View;

            return view.Editor.ViewHandler.ActiveView == view
                && view.ViewportWindow?.Viewport == this;
        }

        if (Owner is ProjectileUniverse projectileUniverse)
        {
            return projectileUniverse.View.ViewportWindow?.Viewport == this;
        }

        if (Owner is StudioCore.Editors.FaceGenEditor.FaceGenUniverse faceGenUniverse)
        {
            return faceGenUniverse.View.ViewportWindow?.Viewport == this;
        }

        if (Owner is StudioCore.Editors.AnimationEditor.AnimationUniverse animationUniverse)
        {
            return animationUniverse.View.ViewportWindow?.Viewport == this;
        }

        if (Owner is StudioCore.Editors.LuaEditor.LuaUniverse luaUniverse)
        {
            return luaUniverse.Viewport == this;
        }

        if (Owner is StudioCore.Editors.BehaviorEditor.BehaviorUniverse behaviorUniverse)
        {
            return behaviorUniverse.Viewport == this;
        }

        return false;
    }

    private bool IsWallPainting()
    {
        return Owner is MapUniverse mapUniverse && mapUniverse.View.WallPaintTool.IsPainting;
    }

    public void HandleCompass()
    {
        if (Owner is MapUniverse mapUniverse)
        {
            mapUniverse.View.CompassTool.DisplayCompass();
        }
    }

    public void HandleMapEditorFocus()
    {
        if (Owner is MapUniverse mapUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.MapEditor_Viewport);

                // Only the active view's viewport is updated (MapEditorScreen.Update), so hovering a viewport
                // makes its view the active one, as hovering its other panels does
                mapUniverse.View.Editor.ViewHandler.ActiveView = mapUniverse.View;

                // Need to loop through since we can't easily pass in the wrapper since this is a shared class with the Model Editor
                foreach (var wrapper in mapUniverse.View.ViewportHandler.Viewports)
                {
                    if (wrapper == null)
                        continue;

                    if (wrapper.Viewport == this)
                    {
                        mapUniverse.View.ViewportHandler.ActiveViewport = wrapper;
                        IsActiveViewport = true;
                    }
                }
            }
            else
            {
                IsActiveViewport = false;
            }

            if (CFG.Current.MapEditor.QuickView_DisplayTooltip)
            {
                mapUniverse.View.AutomaticPreviewTool.HandleQuickViewTooltip();
            }
        }
    }
    public void HandleModelEditorFocus()
    {
        if (Owner is ModelUniverse modelUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ModelEditor_Viewport);

                foreach (var wrapper in modelUniverse.View.Editor.ViewHandler.Views)
                {
                    if (wrapper == null)
                        continue;

                    if (wrapper.ViewportWindow.Viewport == this)
                    {
                        modelUniverse.View.Editor.ViewHandler.ActiveView = wrapper;
                        IsActiveViewport = true;
                    }
                }
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }
    public void HandleTimeActEditorFocus()
    {
        if (Owner is TimeActUniverse timeActUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.TimeActEditor_Viewport);

                foreach (var wrapper in timeActUniverse.View.Editor.ViewHandler.Views)
                {
                    if (wrapper == null)
                        continue;

                    if (wrapper.ViewportWindow.Viewport == this)
                    {
                        timeActUniverse.View.Editor.ViewHandler.ActiveView = wrapper;
                        IsActiveViewport = true;
                    }
                }
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleGparamEditorFocus()
    {
        if (Owner is GparamUniverse gparamUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.GparamEditor_Viewport);

                foreach (var view in gparamUniverse.View.Editor.ViewHandler.TexViews)
                {
                    if (view == null)
                        continue;

                    if (view.ViewportWindow.Viewport == this)
                    {
                        gparamUniverse.View.Editor.ViewHandler.ActiveView = view;
                        IsActiveViewport = true;
                    }
                }
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleCutsceneEditorFocus()
    {
        if (Owner is CutsceneUniverse cutsceneUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.CutsceneEditor_Viewport);

                // Only the active view's viewport is updated (CutsceneEditorScreen.Update), so hovering a viewport
                // makes its view the active one
                cutsceneUniverse.View.Editor.ViewHandler.ActiveView = cutsceneUniverse.View;
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleLuaEditorFocus()
    {
        if (Owner is StudioCore.Editors.LuaEditor.LuaUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.LuaEditor_Viewport);
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleBehaviorEditorFocus()
    {
        if (Owner is StudioCore.Editors.BehaviorEditor.BehaviorUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.BehaviorEditor_Viewport);
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleAnimationEditorFocus()
    {
        if (Owner is StudioCore.Editors.AnimationEditor.AnimationUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.AnimationEditor_Viewport);
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleFaceGenEditorFocus()
    {
        if (Owner is StudioCore.Editors.FaceGenEditor.FaceGenUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.FaceGenEditor_Viewport);
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleProjectileEditorFocus()
    {
        if (Owner is ProjectileUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.ProjectileEditor_Viewport);
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void HandleFxEditorFocus()
    {
        if (Owner is FxUniverse fxUniverse)
        {
            if (ImGui.IsWindowHovered(ImGuiHoveredFlags.ChildWindows))
            {
                FocusManager.SetFocus(EditorFocusContext.FxEditor_Viewport);

                // Only the active view's viewport is updated (FxEditorScreen.Update), so hovering a viewport makes its
                // view the active one
                fxUniverse.View.Editor.ViewHandler.ActiveView = fxUniverse.View;
                IsActiveViewport = true;
            }
            else
            {
                IsActiveViewport = false;
            }
        }
    }

    public void ResizeViewport(GraphicsDevice device, Rectangle newViewportSize)
    {
        Width = newViewportSize.Width;
        Height = newViewportSize.Height;
        X = newViewportSize.X;
        Y = newViewportSize.Y;

        ViewportCamera.UpdateBounds(newViewportSize);

        float depth = device.IsDepthRangeZeroToOne ? 0 : 1;

        // The rectangle is in ImGui's coordinates; the composite goes in the pixels of the OS window it is on. It
        // isn't clamped to that window: squeezing the viewport would squash the image, and the draw is clipped to
        // the framebuffer anyway (a render snapshot's size may run past the window's edge on purpose).
        var origin = PlatformViewports.GetOrigin(ImGuiViewportId);

        RenderViewport = new Veldrid.Viewport(
            newViewportSize.X - origin.X,
            newViewportSize.Y - origin.Y,
            Width,
            Height, 
            depth, 1.0f - depth);
    }


    public void SetEnvMap(uint index)
    {
        ViewPipeline.EnvMapTexture = index;
    }

    /// <summary>
    ///     Moves the camera position such that it is directly looking at the center of a
    ///     bounding box. Camera will face the same direction as before.
    /// </summary>
    /// <param name="box">The bounding box to frame</param>
    public void FrameBox(BoundingBox box, Vector3 offset, float distance = 5)
    {
        Vector3 pos = box.GetCenter();
        float radius = Vector3.Distance(box.Max, box.Min);

        // 5 here is a offset so entities with 0 radius have a decent framing
        FramePosition(pos, radius + distance);

        ViewportCamera.CameraTransform.Position += offset;
    }

    /// <summary>
    ///     Moves the camera such that the whole bounding box is visible, whichever way the camera
    ///     is facing. Camera will face the same direction as before.
    /// </summary>
    /// <param name="box">The bounding box to fit into the view</param>
    public void FitBox(BoundingBox box)
    {
        // Slightly larger than the box so the model doesn't touch the viewport edges
        float radius = Vector3.Distance(box.Max, box.Min) * 0.5f * 1.05f;

        if (radius <= 0 || Width <= 0 || Height <= 0)
        {
            return;
        }

        float aspectRatio = Width / (float)Height;
        float dist = radius;

        if (ViewportCamera.ViewMode is ViewMode.Perspective)
        {
            float halfFovY = CFG.Current.Viewport.Viewport_Camera_FOV * (float)Math.PI / 360.0f;
            float halfFovX = (float)Math.Atan(Math.Tan(halfFovY) * aspectRatio);

            // The near clip is added so that small models aren't cut by it
            dist = radius / (float)Math.Sin(Math.Min(halfFovX, halfFovY)) + CFG.Current.Viewport.Viewport_Perspective_Near_Clip;
        }
        else
        {
            // FramePosition sizes the view as a perspective would see it from this far, which fits the box
            float size = radius * 2.0f / Math.Min(aspectRatio, 1.0f);
            dist = size / (2.0f * Math.Max(ViewportCamera.HalfFovTangent, 1e-4f));
        }

        FramePosition(box.GetCenter(), dist);
    }

    /// <summary>
    ///     Moves the camera position such that it is directly looking at a position from a distance. An orthographic
    ///     or oblique view is also zoomed to show what a perspective one would from there, and the position becomes the
    ///     focus, where an oblique view is unsheared.
    /// </summary>
    public void FramePosition(Vector3 pos, float dist)
    {
        var camera = ViewportCamera;
        Vector3 camdir = Vector3.Transform(Vector3.UnitZ, camera.CameraTransform.RotationMatrix);
        camera.CameraTransform.Position = pos - camdir * dist;
        camera.FocusDistance = dist;

        if (camera.ViewMode is not ViewMode.Perspective)
        {
            camera.OrthographicSize = Math.Clamp(2.0f * dist * ViewportCamera.HalfFovTangent,
                camera.OrthographicMinSize, camera.OrthographicMaxSize);
        }

        // Drawing remakes it every frame; this is so picking before the next draw sees the new view
        if (Width > 0 && Height > 0)
        {
            camera.UpdateProjectionMatrix();
        }
    }

    /// <summary>
    /// Converts a world position to screen space, relative to the viewport's top-left corner
    /// Works correctly for perspective, orthographic, and oblique projections
    /// Returns whether the point is in front of the camera
    /// </summary>
    public Vector2 WorldToScreen(Vector3 worldPos, out bool inFront)
    {
        Vector4 world = new(worldPos, 1.0f);

        // Get the view-projection matrix
        Matrix4x4 viewProjection = ViewportCamera.CameraTransform.CameraViewMatrixLH * ViewportCamera.ProjectionMatrix;
        Vector4 clip = Vector4.Transform(world, viewProjection);

        bool isOrthographic = ViewportCamera.ViewMode is ViewMode.Orthographic or ViewMode.Oblique;

        if (isOrthographic)
        {
            // In orthographic projection, check if Z is within valid range (0..1, reversed). Lenient so objects
            // near the clipping planes are caught, except while slicing, where the slab is the point: box selection
            // then only takes what is in the slice
            var margin = ViewportCamera.IsSlicing ? 0.001f : 0.5f;
            inFront = clip.Z >= -margin && clip.Z <= 1.0f + margin;

            // No perspective divide needed for orthographic
            Vector2 ndc = new Vector2(clip.X, clip.Y);

            return new Vector2(
                (ndc.X + 1f) / 2f * Width,
                (1f - ndc.Y) / 2f * Height
            );
        }
        else
        {
            // Perspective projection
            // Point is in front if W > 0
            inFront = clip.W > 0.001f; // Small epsilon to avoid division issues

            if (!inFront)
            {
                // Return position far off-screen
                return new Vector2(-100000, -100000);
            }

            // Perspective divide
            Vector3 ndc = new(clip.X / clip.W, clip.Y / clip.W, clip.Z / clip.W);

            if (ndc.X < -1f || ndc.X > 1f ||
                ndc.Y < -1f || ndc.Y > 1f ||
                ndc.Z < 0f || ndc.Z > 1f)
            {
                // Return position far off-screen
                return new Vector2(-100000, -100000);
            }

            return new Vector2(
                (ndc.X + 1f) / 2f * Width,
                (1f - ndc.Y) / 2f * Height
            );
        }
    }

    public Ray GetRay(float sx, float sy)
    {
        float x = 2.0f * sx / Width - 1.0f;
        float y = 1.0f - 2.0f * sy / Height;

        // Different ray calculation based on projection type
        if (ViewportCamera.ViewMode == ViewMode.Perspective)
        {
            return GetRayPerspective(x, y);
        }
        else
        {
            // For orthographic and oblique, rays are parallel
            return GetRayOrthographic(x, y);
        }
    }
    private Ray GetRayPerspective(float x, float y)
    {
        float z = 1.0f;
        Vector3 deviceCoords = new(x, y, z);

        // Clip Coordinates
        Vector4 clipCoords = new(deviceCoords.X, deviceCoords.Y, -1.0f, 1.0f);

        // View Coordinates
        Matrix4x4 invProj;
        Matrix4x4.Invert(ViewportCamera.ProjectionMatrix, out invProj);
        Vector4 viewCoords = Vector4.Transform(clipCoords, invProj);
        viewCoords.Z = 1.0f;
        viewCoords.W = 0.0f;
        Matrix4x4 invView;
        Matrix4x4.Invert(ViewportCamera.CameraTransform.CameraViewMatrixLH, out invView);
        Vector3 worldCoords = Vector4.Transform(viewCoords, invView).XYZ();
        worldCoords = Vector3.Normalize(worldCoords);
        return new Ray(ViewportCamera.CameraTransform.Position, worldCoords);
    }

    /// <summary>
    ///     The ray under a screen point for an orthographic or oblique camera. The rays are parallel, but an oblique's
    ///     are sheared away from the camera's forward, so the ray runs between the point's spots on the near and far
    ///     planes. Depth is reversed (near is 1, far is 0), and the near plane is usually behind the camera, so the ray
    ///     starts there to reach everything that is drawn.
    /// </summary>
    private Ray GetRayOrthographic(float x, float y)
    {
        Matrix4x4 viewProjection = ViewportCamera.CameraTransform.CameraViewMatrixLH * ViewportCamera.ProjectionMatrix;

        if (!Matrix4x4.Invert(viewProjection, out Matrix4x4 inverse))
        {
            Vector3 forward = Vector3.Transform(Vector3.UnitZ, ViewportCamera.CameraTransform.RotationMatrix);
            return new Ray(ViewportCamera.CameraTransform.Position, Vector3.Normalize(forward));
        }

        Vector3 nearPoint = Unproject(new Vector4(x, y, 1.0f, 1.0f), inverse);
        Vector3 farPoint = Unproject(new Vector4(x, y, 0.0f, 1.0f), inverse);

        return new Ray(nearPoint, Vector3.Normalize(farPoint - nearPoint));
    }

    private static Vector3 Unproject(Vector4 clip, Matrix4x4 inverseViewProjection)
    {
        Vector4 world = Vector4.Transform(clip, inverseViewProjection);
        return world.XYZ() / (MathF.Abs(world.W) > 1e-12f ? world.W : 1.0f);
    }

    public bool MouseInViewport()
    {
        Vector2 mp = InputManager.MousePosition;
        if ((int)mp.X < X || (int)mp.X >= X + Width)
        {
            return false;
        }
        if ((int)mp.Y < Y || (int)mp.Y >= Y + Height)
        {
            return false;
        }
        return true;
    }

    /// <summary>
    /// The grid editor this viewport belongs to, and whether that editor is focused. False if it has no grids.
    /// </summary>
    private bool TryGetGridEditor(out ViewportGridEditor editor, out bool isEditorFocused)
    {
        switch (Owner)
        {
            case MapUniverse mapUniverse:
                editor = ViewportGridEditor.Map;
                isEditorFocused = mapUniverse.Project.Handler.ShownEditor<MapEditorScreen>() != null;
                return true;

            case ModelUniverse modelUniverse:
                editor = ViewportGridEditor.Model;
                isEditorFocused = modelUniverse.Project.Handler.ShownEditor<ModelEditorScreen>() != null;
                return true;

            case TimeActUniverse timeActUniverse:
                editor = ViewportGridEditor.TimeAct;
                isEditorFocused = timeActUniverse.Project.Handler.ShownEditor<TimeActEditorScreen>() != null;
                return true;

            case GparamUniverse gparamUniverse:
                editor = ViewportGridEditor.Gparam;
                isEditorFocused = gparamUniverse.Project.Handler.ShownEditor<GparamEditorScreen>() != null;
                return true;

            case FxUniverse fxUniverse:
                editor = ViewportGridEditor.Fx;
                isEditorFocused = fxUniverse.Project.Handler.ShownEditor<FxEditorScreen>() != null;
                return true;

            case StudioCore.Editors.LuaEditor.LuaUniverse luaUniverse:
                editor = ViewportGridEditor.Lua;
                isEditorFocused = luaUniverse.Project.Handler.ShownEditor<StudioCore.Editors.LuaEditor.LuaEditorScreen>() != null;
                return true;

            case StudioCore.Editors.AnimationEditor.AnimationUniverse animationUniverse:
                editor = ViewportGridEditor.Animation;
                isEditorFocused = animationUniverse.Project.Handler.ShownEditor<StudioCore.Editors.AnimationEditor.AnimationEditorScreen>() != null;
                return true;
        }

        editor = default;
        isEditorFocused = false;
        return false;
    }

    /// <summary>
    /// Points the gizmo at the moving grid while grid movement mode is on, otherwise at the selection.
    /// </summary>
    private void UpdateGizmoTarget()
    {
        if (Gizmos == null)
        {
            return;
        }

        Gizmos.SnapGrid = null;

        if (TryGetGridEditor(out var editor, out var isEditorFocused))
        {
            GridGizmoTarget ??= new ViewportGridGizmoTarget(editor);

            // Snap to the grid shown in the grid tool, while it is drawn
            var snapGrid = ViewportGridConfig.Get(editor, ViewportGridConfig.GetCurrentGrid(editor));
            if (isEditorFocused && snapGrid.Display)
            {
                Gizmos.SnapGrid = snapGrid;
            }

            // The grids are only drawn while their editor is focused, see ViewportGrid.Update
            if (isEditorFocused && GridGizmoTarget.HasTarget)
            {
                Gizmos.Target = GridGizmoTarget;
                return;
            }
        }

        // A picked ruler point in the Map Editor
        if (Owner is MapUniverse mapUniverse && mapUniverse.View.RulerTool.GizmoTarget.HasTarget)
        {
            Gizmos.Target = mapUniverse.View.RulerTool.GizmoTarget;
            return;
        }

        // A picked handle of the EDGE Editor
        if (Owner is MapUniverse edgeUniverse && edgeUniverse.View.EdgeEditorTool.GizmoTarget.HasTarget)
        {
            Gizmos.Target = edgeUniverse.View.EdgeEditorTool.GizmoTarget;
            return;
        }

        // The Forbidden Region Editor's selected box
        if (Owner is MapUniverse mfrUniverse && mfrUniverse.View.MfrEditorTool.GizmoTarget.HasTarget)
        {
            Gizmos.Target = mfrUniverse.View.MfrEditorTool.GizmoTarget;
            return;
        }

        // A picked handle of the Model Editor's EDGE Editor
        if (Owner is ModelUniverse modelEdgeUniverse && modelEdgeUniverse.View.EdgeEditorTool.GizmoTarget.HasTarget)
        {
            Gizmos.Target = modelEdgeUniverse.View.EdgeEditorTool.GizmoTarget;
            return;
        }

        // The Cutscene Editor's selected camera key
        if (Owner is CutsceneUniverse cutsceneKeyUniverse && cutsceneKeyUniverse.View.CameraKeyGizmo.HasTarget)
        {
            Gizmos.Target = cutsceneKeyUniverse.View.CameraKeyGizmo;
            return;
        }

        // The Cutscene Editor's selected Model event: its actor
        if (Owner is CutsceneUniverse cutsceneActorUniverse && cutsceneActorUniverse.View.ActorGizmo.HasTarget)
        {
            Gizmos.Target = cutsceneActorUniverse.View.ActorGizmo;
            return;
        }

        // The Cutscene Editor's selected cut placement (offset.sib)
        if (Owner is CutsceneUniverse cutsceneUniverse && cutsceneUniverse.View.PlacementGizmo.HasTarget)
        {
            Gizmos.Target = cutsceneUniverse.View.PlacementGizmo;
            return;
        }

        // The Animation Editor's selected bone, keyed at the playing frame
        if (Owner is StudioCore.Editors.AnimationEditor.AnimationUniverse animationUniverse && animationUniverse.View.BoneGizmo.HasTarget)
        {
            Gizmos.Target = animationUniverse.View.BoneGizmo;
            return;
        }

        // The Lua Editor's AI simulation target character
        if (Owner is StudioCore.Editors.LuaEditor.LuaUniverse luaUniverse && luaUniverse.GizmoTarget?.HasTarget == true)
        {
            Gizmos.Target = luaUniverse.GizmoTarget;
            return;
        }

        // A picked User-Defined point of the Collision Editor's Create tab
        if (Owner is MapUniverse collisionUniverse && collisionUniverse.View.CollisionEditorTool.PointGizmoTarget.HasTarget)
        {
            Gizmos.Target = collisionUniverse.View.CollisionEditorTool.PointGizmoTarget;
            return;
        }

        // A picked point of the Light Shell tool's shape
        if (Owner is MapUniverse lightShellGizmoUniverse && lightShellGizmoUniverse.View.LightShellTool.GizmoTarget.HasTarget)
        {
            Gizmos.Target = lightShellGizmoUniverse.View.LightShellTool.GizmoTarget;
            return;
        }

        // The box of the Collision Editor's Subtract tab
        if (Owner is MapUniverse subtractUniverse && subtractUniverse.View.CollisionEditorTool.SubtractGizmoTarget.HasTarget)
        {
            Gizmos.Target = subtractUniverse.View.CollisionEditorTool.SubtractGizmoTarget;
            return;
        }

        Gizmos.Target = null;
    }

    public void UpdateGrids()
    {
        if (TryGetGridEditor(out var editor, out var isEditorFocused))
        {
            UpdateGrids(editor, isEditorFocused);
        }
    }

    private void UpdateGrids(ViewportGridEditor editor, bool isEditorFocused)
    {
        // Render snapshots show the model alone
        if (CaptureSize != null)
        {
            isEditorFocused = false;
        }

        PrimaryGrid.Update(isEditorFocused, ViewportGridConfig.Get(editor, ViewportGridType.Primary), ViewportCamera.CameraTransform.Position);
        SecondaryGrid.Update(isEditorFocused, ViewportGridConfig.Get(editor, ViewportGridType.Secondary), ViewportCamera.CameraTransform.Position);
        TertiaryGrid.Update(isEditorFocused, ViewportGridConfig.Get(editor, ViewportGridType.Tertiary), ViewportCamera.CameraTransform.Position);
    }

    public void DelayPicking()
    {
        ClickSelection.TriggerCooldown();
    }
}