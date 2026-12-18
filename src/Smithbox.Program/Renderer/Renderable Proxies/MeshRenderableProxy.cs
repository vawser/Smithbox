#nullable enable
using StudioCore.Application;
using StudioCore.Editors.Common;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Numerics;
using Veldrid;
using Veldrid.Utilities;
using Vortice.Vulkan;

namespace StudioCore.Renderer;

/// <summary>
///     Render proxy for a single static mesh
/// </summary>
public class MeshRenderableProxy : RenderableProxy, IMeshProviderEventListener
{
    /// <summary>
    ///     Name of the resource this renders, if it came from a pool
    /// </summary>
    public string Name;

    public readonly MeshProvider _meshProvider;

    public readonly ModelMarkerType _placeholderType;
    public readonly MeshRenderables _renderablesSet;

    public readonly List<MeshRenderableProxy> _submeshes = new();

    // Submeshes are created/removed on the resource loader thread while the UI and render
    // threads read them, so every mutation happens under this lock and readers use snapshots.
    private readonly object _submeshLock = new();
    private bool _providerReleased;

    public RenderFilter _drawfilter = RenderFilter.All;

    public DrawGroup _drawgroups = new();
    public Pipeline? _pickingPipeline;

    public Pipeline? _pipeline;

    public int _renderable = -1;

    public bool _renderOutline;

    public bool _renderFocusGhost;

    public WeakReference<ISelectable>? _selectable;
    public Pipeline? _selectedPipeline;
    public int _selectionOutlineRenderable = -1;

    /// <summary>
    ///     The mesh's depth prepass: the same draw with a depth-only pipeline, sorted ahead of the opaque draws, so they
    ///     shade only the pixels left in front (MeshRenderables.cDepthPrepass). -1 for a mesh that has none: only opaque
    ///     flver meshes that write depth, aren't decals and aren't selected, out of focus or fading do, as those
    ///     discard pixels after the alpha test or draw over what is behind them.
    /// </summary>
    public int _depthPrepassRenderable = -1;

    private Pipeline? _prepassPipeline;
    public Shader[]? _shaders;

    public bool _visible = true;

    public Matrix4x4 _world = Matrix4x4.Identity;
    public GPUBufferAllocator.GPUBufferHandle? _worldBuffer;

    private ModelAnimator? _animator;
    private LightmapBinding? _lightmap;

    private Matrix4x4 _attachTransform = Matrix4x4.Identity;

    private Matrix4x4[]? _instanceTransforms;
    private BoundingBox _instanceBounds;

    // Instance count of _worldBuffer, 0 for the single slot of a non-instanced mesh
    private int _worldBufferInstances;

    public event Action<MeshRenderableProxy>? MeshAvailabilityChanged;

    public MeshRenderableProxy(MeshRenderables renderables, MeshProvider provider, ModelMarkerType placeholderType = ModelMarkerType.None, bool autoregister = true, string name = "", int? submeshIndex = null)
    {
        // Must be known before AddEventListener: an already-loaded provider calls OnProviderAvailable
        // from inside this constructor, and only the requested child should be built then.
        if (submeshIndex.HasValue)
        {
            _requestedSubmeshIndex = submeshIndex;
            _restrictToSingleSubmesh = true;
        }

        Name = string.IsNullOrEmpty(name) ? provider.ResourceHandle?.Name ?? "" : name;
        AutoRegister = autoregister;
        _registered = AutoRegister;
        _renderablesSet = renderables;
        _meshProvider = provider;
        _placeholderType = placeholderType;
        _meshProvider.AddEventListener(this);
        _meshProvider.Acquire();

        if (autoregister)
        {
            ScheduleRenderableConstruction();
        }

    }

    public MeshRenderableProxy(MeshRenderableProxy clone) :
        this(clone._renderablesSet, clone._meshProvider, clone._placeholderType)
    {
        DrawFilter = clone._drawfilter;

        if (clone._restrictToSingleSubmesh && clone._requestedSubmeshIndex.HasValue)
        {
            RequestSubmesh(clone._requestedSubmeshIndex.Value);
        }
    }

    public IReadOnlyList<MeshRenderableProxy> Submeshes => _submeshes;

    // Construction makes the renderables with their bounds and fills the world buffer, all an update does
    protected override bool ConstructionCoversUpdate => true;

    public IResourceHandle ResourceHandle => _meshProvider.ResourceHandle;

    public override bool AutoRegister
    {
        get => _autoregister;
        set
        {
            _autoregister = value;
            foreach (MeshRenderableProxy c in SnapshotSubmeshes())
            {
                c.AutoRegister = value;
            }
        }
    }

    public override Matrix4x4 World
    {
        get => _world;
        set
        {
            _world = value;
            ScheduleRenderableUpdate();
            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.World = _world;
            }
        }
    }

    /// <summary>
    ///     Drives this mesh from an animator instead of its static pose. Null returns it to the static pose.
    /// </summary>
    public ModelAnimator? Animator
    {
        get => _animator;
        set
        {
            // Setting the same animator again is how a new pose is pushed (AnimationPreviewPanel), so only
            // null to null, which every new submesh gets from its parent, is skipped
            if (value == null && _animator == null)
                return;

            _animator = value;
            ScheduleRenderableUpdate();
            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.Animator = value;
            }
        }
    }

    /// <summary>
    ///     The lightmap entries of this mesh's materials, DS3's DOL textures of the part (see DolLightmapBank). Null for
    ///     none. Only read for lightmapped materials of static meshes.
    /// </summary>
    public LightmapBinding? Lightmap
    {
        get => _lightmap;
        set
        {
            if (ReferenceEquals(_lightmap, value))
                return;

            _lightmap = value;
            ScheduleRenderableUpdate();
            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.Lightmap = value;
            }
        }
    }

    /// <summary>
    ///     Places this mesh within the model it is attached to, such as a weapon on a hand bone.
    ///     This sits between the mesh and <see cref="World" />, so moving the model leaves it in place.
    /// </summary>
    public Matrix4x4 AttachTransform
    {
        get => _attachTransform;
        set
        {
            if (_attachTransform == value)
                return;

            _attachTransform = value;
            ScheduleRenderableUpdate();
            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.AttachTransform = value;
            }
        }
    }

    /// <summary>
    ///     Draws this mesh once per transform with a single instanced draw, such as grass on a model.
    ///     Each transform sits between the mesh and <see cref="World" />. Null draws the mesh once.
    /// </summary>
    public Matrix4x4[]? InstanceTransforms
    {
        get => _instanceTransforms;
        set
        {
            // Only null to null is skipped: an array set again may have been changed in place
            if (value == null && _instanceTransforms == null)
                return;

            _instanceTransforms = value;

            if (value is { Length: > 0 })
            {
                Vector3 min = value[0].Translation;
                Vector3 max = min;

                foreach (Matrix4x4 transform in value)
                {
                    min = Vector3.Min(min, transform.Translation);
                    max = Vector3.Max(max, transform.Translation);
                }

                _instanceBounds = new BoundingBox(min, max);
            }

            if (_registered)
            {
                ScheduleRenderableConstruction();
            }

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.InstanceTransforms = value;
            }
        }
    }

    public override bool Visible
    {
        get => _visible;
        set
        {
            _visible = value;
            ApplyVisibilityToRenderables();

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.Visible = value;
            }
        }
    }

    /// <summary>
    ///     Pushes the current visibility to the renderables this proxy owns, including the selection outline
    ///     renderable, which otherwise stays visible when the mesh itself is hidden.
    /// </summary>
    private void ApplyVisibilityToRenderables()
    {
        var visible = _visible;

        var renderable = _renderable;
        if (renderable != -1)
        {
            var baseVisible = visible;

            if (RenderSettings.Viewport.Viewport_Enable_Selection_Outline &&
                !_meshProvider.SelectedRenderBaseMesh && _renderOutline)
            {
                baseVisible = false;
            }

            _renderablesSet.cVisible[renderable]._visible = baseVisible;
        }

        var outlineRenderable = _selectionOutlineRenderable;
        if (outlineRenderable != -1)
        {
            _renderablesSet.cVisible[outlineRenderable]._visible = visible;
        }

        // Only while the mesh itself is drawn as it was built: a depth-only draw with nothing over it would hide what
        // is behind. Selection and focus hide it at once, as the mesh keeps its old renderables until it is rebuilt
        // with their pipelines (which then have no prepass).
        var prepassRenderable = _depthPrepassRenderable;
        if (prepassRenderable != -1)
        {
            _renderablesSet.cVisible[prepassRenderable]._visible = visible && !_renderOutline && !_renderFocusGhost;
        }
    }

    private MeshRenderableProxy[] SnapshotSubmeshes()
    {
        lock (_submeshLock)
        {
            return _submeshes.Count == 0 ? Array.Empty<MeshRenderableProxy>() : _submeshes.ToArray();
        }
    }

    public override RenderFilter DrawFilter
    {
        get => _drawfilter;
        set
        {
            _drawfilter = value;
            if (_renderable != -1)
            {
                _renderablesSet.cSceneVis[_renderable]._renderFilter = value;
            }

            if (_depthPrepassRenderable != -1)
            {
                _renderablesSet.cSceneVis[_depthPrepassRenderable]._renderFilter = value;
            }

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.DrawFilter = _drawfilter;
            }
        }
    }

    public override DrawGroup DrawGroups
    {
        get => _drawgroups;
        set
        {
            _drawgroups = value;
            if (_renderable != -1)
            {
                _renderablesSet.cSceneVis[_renderable]._drawGroup = value;
            }

            if (_depthPrepassRenderable != -1)
            {
                _renderablesSet.cSceneVis[_depthPrepassRenderable]._drawGroup = value;
            }

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.DrawGroups = _drawgroups;
            }
        }
    }

    public override bool RenderSelectionOutline
    {
        get => _renderOutline;
        set
        {
            _renderOutline = value;

            // The prepass goes before the rebuild, see ApplyVisibilityToRenderables
            ApplyVisibilityToRenderables();

            if (_registered)
            {
                ScheduleRenderableConstruction();
            }

            foreach (MeshRenderableProxy child in SnapshotSubmeshes())
            {
                child.RenderSelectionOutline = value;
            }
        }
    }

    public override bool RenderFocusGhost
    {
        get => _renderFocusGhost;
        set
        {
            var old = _renderFocusGhost;
            _renderFocusGhost = value;
            ApplyVisibilityToRenderables();
            if (_registered && old != value)
            {
                ScheduleRenderableConstruction();
            }

            foreach (MeshRenderableProxy child in SnapshotSubmeshes())
            {
                child.RenderFocusGhost = value;
            }
        }
    }

    /// <summary>
    ///     Whether the mesh casts the sun's shadow: an MSB part's IsShadowSrc (or IsShadowOnly). Only meshes drawn with
    ///     the flver shader can, and transparent ones don't.
    /// </summary>
    public bool CastsShadow
    {
        get => _castsShadow;
        set
        {
            var old = _castsShadow;
            _castsShadow = value;

            if (_renderable != -1 && old != value)
            {
                _renderablesSet.cShadowPipelines[_renderable] = value && !IsFading ? _shadowPipeline : null;
            }

            foreach (MeshRenderableProxy child in SnapshotSubmeshes())
            {
                child.CastsShadow = value;
            }
        }
    }

    /// <summary>Whether the sun's shadows fall on the mesh: an MSB part's IsShadowDest</summary>
    public bool ReceivesShadow
    {
        get => _receivesShadow;
        set
        {
            var old = _receivesShadow;
            _receivesShadow = value;

            if (_registered && old != value)
            {
                ScheduleRenderableUpdate();
            }

            foreach (MeshRenderableProxy child in SnapshotSubmeshes())
            {
                child.ReceivesShadow = value;
            }
        }
    }

    private bool _castsShadow = true;
    private bool _receivesShadow = true;
    private Pipeline? _shadowPipeline;

    // Depth alone, for depth views such as Snap to Floor: the shadow pipeline, or collision's own
    private Pipeline? _depthPipeline;

    /// <summary>
    ///     Set in the instance's material ID for FlverShader.vert when the mesh receives no shadows. Material IDs
    ///     never reach it: the material buffer has room for far fewer entries.
    /// </summary>
    public const uint NoShadowMaterialFlag = 0x80000000u;

    private byte _lightSet;

    private float _opacity = 1;

    /// <summary>
    ///     How opaque the mesh is drawn, from 0 to 1, on top of its material (a character fading out). Below 1 an opaque
    ///     material is drawn blended, back to front and without writing depth, the surface targets or shadows, as a
    ///     transparent one is; going below 1 or back to 1 rebuilds the pipeline, and any other change only the
    ///     instance. Only the flver shader reads it.
    /// </summary>
    public float Opacity
    {
        get => _opacity;
        set
        {
            value = Math.Clamp(value, 0, 1);

            if (_opacity == value)
                return;

            var fadingChanged = _opacity < 1 != value < 1;
            _opacity = value;

            if (fadingChanged)
                ScheduleRenderableConstruction();
            else
                ScheduleRenderableUpdate();

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.Opacity = value;
            }
        }
    }

    private bool IsFading => _opacity < 1 && UsesFlverShader;

    private Vector4? _tint;

    /// <summary>
    ///     A colour the flver shader multiplies the mesh's albedo by (rgb, and alpha for a transparent material), as
    ///     the game tints an effect's RichModel particle by the effect's colour. Null, the default, is none. A change
    ///     only updates the instance. Written to <see cref="InstanceData.TintRG" /> and <see cref="InstanceData.TintBA" />.
    /// </summary>
    public Vector4? Tint
    {
        get => _tint;
        set
        {
            if (_tint == value)
                return;

            _tint = value;
            ScheduleRenderableUpdate();

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.Tint = value;
            }
        }
    }

    private int? _hitFilter;

    /// <summary>
    ///     For a map collision part: its hit filter (MSB HitFilterID), which picks the colour and opacity it is drawn in
    ///     (<see cref="CollisionHitFilterColors" />), written to the tint lanes of its instance. Null, the default,
    ///     keeps the colour of the collision's type.
    /// </summary>
    public int? HitFilter
    {
        get => _hitFilter;
        set
        {
            if (_hitFilter == value)
                return;

            _hitFilter = value;
            ScheduleRenderableUpdate();

            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.HitFilter = value;
            }
        }
    }

    /// <summary>Rewrites the instance of this mesh and its submeshes, e.g. after a hit filter colour changed.</summary>
    internal void ScheduleInstanceUpdate()
    {
        ScheduleRenderableUpdate();

        foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
        {
            sm.ScheduleInstanceUpdate();
        }
    }

    /// <summary>
    ///     The lighting set this mesh is lit by: an entry of its view's
    ///     <see cref="SceneRenderPipeline.SceneLightingBuffer" />, 0 for the view's own lighting. Written to
    ///     <see cref="InstanceData.LightingSet" />. Demon's Souls' parts take the LightBank row of their LightID
    ///     (DrawParamLightingBank). Only read by the flver shader. Sets past the buffer's last entry fall back to 0.
    /// </summary>
    public byte LightSet
    {
        get => _lightSet;
        set
        {
            if (value >= SceneLightingData.MaxEntries)
                value = 0;

            if (_lightSet == value)
                return;

            _lightSet = value;
            ScheduleRenderableUpdate();
            foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
            {
                sm.LightSet = value;
            }
        }
    }

    /// <summary>Whether the mesh's shader is the flver shader, which casts and receives shadows</summary>
    private bool UsesFlverShader => _meshProvider is FlverSubmeshProvider &&
                                    _meshProvider.ShaderName.StartsWith(@"FlverShader\", StringComparison.Ordinal);

    public void OnProviderAvailable()
    {
        // A released (disposed) proxy is still weakly listed by its provider until collected. It must not
        // build children: they would be registered with the scene, show the mesh, and belong to nobody.
        if (_providerReleased)
        {
            return;
        }

        var needsPlaceholder = _placeholderType != ModelMarkerType.None;

        // When a single submesh was requested build only that one, instead of building every child
        // and disposing the rest (which is wasteful and races with their queued construction).
        var onlyIndex = -1;
        if (_restrictToSingleSubmesh && _requestedSubmeshIndex.HasValue &&
            _requestedSubmeshIndex.Value >= 0 && _requestedSubmeshIndex.Value < _meshProvider.ChildCount)
        {
            onlyIndex = _requestedSubmeshIndex.Value;
        }

        _submeshesFiltered = onlyIndex != -1;

        for (var i = 0; i < _meshProvider.ChildCount; i++)
        {
            if (onlyIndex != -1 && i != onlyIndex)
            {
                continue;
            }

            MeshRenderableProxy child = new(_renderablesSet, _meshProvider.GetChildProvider(i),
                ModelMarkerType.None, AutoRegister);
            child.World = _world;
            child.Visible = _visible;
            child.DrawFilter = _drawfilter;
            child.DrawGroups = _drawgroups;
            child.Animator = _animator;
            child.AttachTransform = _attachTransform;
            child.InstanceTransforms = _instanceTransforms;
            child.CastsShadow = _castsShadow;
            child.ReceivesShadow = _receivesShadow;
            child.Lightmap = _lightmap;
            child.LightSet = _lightSet;
            child.Tint = _tint;
            child.HitFilter = _hitFilter;
            child.Opacity = _opacity;

            // Children are created once the provider has loaded (async), which can be after the
            // outline was requested on this proxy. Without this they never get the selection outline.
            if (_renderOutline)
            {
                child.RenderSelectionOutline = true;
            }

            if (_renderFocusGhost)
            {
                child.RenderFocusGhost = true;
            }

            lock (_submeshLock)
            {
                _submeshes.Add(child);
            }

            ISelectable? sel = null;
            if (_selectable != null)
            {
                _selectable.TryGetTarget(out sel);
                if (sel != null)
                {
                    child.SetSelectable(sel);
                }
            }

            if (child._meshProvider != null && child._meshProvider.IsAvailable() &&
                child._meshProvider.IndexCount > 0)
            {
                needsPlaceholder = false;
            }
        }

        if (_restrictToSingleSubmesh)
        {
            ApplySubmeshSelection();
        }

        // Visible may have been changed by another thread while the children were being created (before they
        // were in the list, so the change never reached them). Re-apply the latest value now they are listed.
        var latestVisible = _visible;
        foreach (MeshRenderableProxy child in SnapshotSubmeshes())
        {
            child.Visible = latestVisible;
        }

        if (_meshProvider.HasMeshData())
        {
            ScheduleRenderableConstruction();
        }

        MeshAvailabilityChanged?.Invoke(this);
    }

    public void OnProviderUnavailable()
    {
        if (_providerReleased)
        {
            return;
        }

        if (_meshProvider.IsAtomic())
        {
            MeshRenderableProxy[] old;
            lock (_submeshLock)
            {
                old = _submeshes.ToArray();
                _submeshes.Clear();
            }

            foreach (MeshRenderableProxy curSubmesh in old)
            {
                curSubmesh.UnregisterAndRelease();
            }
        }
    }
    public bool HasRenderableGeometry()
    {
        if (_meshProvider != null && _meshProvider.IsAvailable() && _meshProvider.IndexCount > 0)
            return true;

        foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
        {
            if (sm.HasRenderableGeometry())
                return true;
        }

        return false;
    }

    /// <summary>
    ///     True once all of the geometry of this mesh has been built into renderables, so that it will be drawn.
    /// </summary>
    public bool AreRenderablesConstructed()
    {
        var hasOwnGeometry = _meshProvider != null && _meshProvider.IsAvailable() && _meshProvider.HasMeshData() &&
                             _meshProvider.IndexCount > 0;
        var constructed = hasOwnGeometry && _renderable != -1;

        if (hasOwnGeometry && !constructed)
        {
            return false;
        }

        foreach (MeshRenderableProxy sm in SnapshotSubmeshes())
        {
            if (!sm.HasRenderableGeometry())
            {
                continue;
            }

            if (!sm.AreRenderablesConstructed())
            {
                return false;
            }

            constructed = true;
        }

        return constructed;
    }

    public override BoundingBox GetBounds()
    {
        return BoundingBox.Transform(GetLocalBounds(), _world);
    }

    public override BoundingBox GetFramingBounds()
    {
        return BoundingBox.Transform(GetLocalBounds(), _world);
    }

    public override BoundingBox GetLocalBounds()
    {
        if (_meshProvider.IsAvailable() && _meshProvider.HasMeshData() && _meshProvider.TryLock())
        {
            _meshProvider.Unlock();
            return BoundingBox.Transform(_meshProvider.Bounds, _meshProvider.ObjectTransform * _attachTransform);
        }

        MeshRenderableProxy[] subs = SnapshotSubmeshes();
        BoundingBox b = subs.Length > 0 ? subs[0].GetLocalBounds() : new BoundingBox();
        foreach (MeshRenderableProxy c in subs)
        {
            b = BoundingBox.Combine(b, c.GetLocalBounds());
        }

        return b;
    }

    public override void Register()
    {
        if (_registered)
        {
            return;
        }

        foreach (MeshRenderableProxy c in SnapshotSubmeshes())
        {
            c.Register();
        }

        _registered = true;
        ScheduleRenderableConstruction();
    }

    public override void UnregisterWithScene()
    {
        if (_registered)
        {
            _registered = false;
            DestroyRenderables();
        }

        foreach (MeshRenderableProxy c in SnapshotSubmeshes())
        {
            c.UnregisterWithScene();
        }
    }

    public override void UnregisterAndRelease()
    {
        if (_registered)
        {
            UnregisterWithScene();
        }

        foreach (MeshRenderableProxy c in SnapshotSubmeshes())
        {
            c.UnregisterAndRelease();
        }

        // Dispose() runs this twice (override + base); releasing the provider twice under-counts shared providers
        if (_meshProvider != null && !_providerReleased)
        {
            _providerReleased = true;
            _meshProvider.RemoveEventListener(this);
            _meshProvider.Release();
        }

        if (_worldBuffer != null)
        {
            _worldBuffer.Dispose();
            _worldBuffer = null;
        }

        _worldBufferInstances = 0;
    }

    // The depth is reversed, so a positive bias pulls a decal toward the camera. The depth is a float, where a unit of
    // constant bias is a step of the depth's own size: this is a fixed fraction of the distance, about a millimetre
    // at ten metres. The slope keeps a decal seen at a glancing angle in front.
    private const float DecalDepthBiasConstant = 1024f;
    private const float DecalDepthBiasSlope = 2f;

    /// <summary>
    /// A mesh decal lies on another surface at the same depth, and would fight with it without a bias
    /// </summary>
    private RasterizerStateDescription WithDecalBias(RasterizerStateDescription state)
    {
        if (_meshProvider.IsDecal)
        {
            state.DepthBiasConstant = DecalDepthBiasConstant;
            state.DepthBiasSlope = DecalDepthBiasSlope;
        }

        return state;
    }

    public override unsafe void ConstructRenderables(GraphicsDevice gd, CommandList cl, SceneRenderPipeline? sp)
    {
        // If we were unregistered before construction time, don't construct now
        if (!_registered)
        {
            return;
        }

        foreach (MeshRenderableProxy c in SnapshotSubmeshes())
        {
            if (c._registered)
            {
                c.ScheduleRenderableConstruction();
            }
        }

        // The renderables of the current look are only removed once the new look's pipelines are built, so a mesh
        // whose look changes (selection, focus) keeps being drawn as it was meanwhile, see deferPipelines below
        var hadRenderable = _renderable != -1;

        void RemoveRenderables()
        {
            if (_renderable != -1)
            {
                _renderablesSet.RemoveRenderable(_renderable);
                _renderable = -1;
            }

            if (_selectionOutlineRenderable != -1)
            {
                _renderablesSet.RemoveRenderable(_selectionOutlineRenderable);
                _selectionOutlineRenderable = -1;
            }

            if (_depthPrepassRenderable != -1)
            {
                _renderablesSet.RemoveRenderable(_depthPrepassRenderable);
                _depthPrepassRenderable = -1;
            }
        }

        if (!_meshProvider.IsAvailable() || !_meshProvider.HasMeshData())
        {
            RemoveRenderables();
            return;
        }

        if (_meshProvider.GeometryBuffer == null)
        {
            RemoveRenderables();
            return;
        }

        if (_meshProvider.GeometryBuffer.AllocStatus !=
            VertexIndexBufferAllocator.VertexIndexBuffer.Status.Resident)
        {
            RemoveRenderables();
            ScheduleConstructionWhenResident(_meshProvider.GeometryBuffer);
            return;
        }

        ResourceFactory? factory = gd.ResourceFactory;
        if (!EnsureWorldBuffer())
        {
            RemoveRenderables();
            return;
        }

        // Construct pipeline
        ResourceLayout projViewCombinedLayout = StaticResourceCache.GetResourceLayout(
            gd.ResourceFactory,
            new ResourceLayoutDescription(
                new ResourceLayoutElementDescription("ViewProjection", VkDescriptorType.UniformBuffer,
                    VkShaderStageFlags.Vertex)));

        ResourceLayout worldLayout = StaticResourceCache.GetResourceLayout(gd.ResourceFactory,
            new ResourceLayoutDescription(
                new ResourceLayoutElementDescription(
                    "World",
                    VkDescriptorType.UniformBufferDynamic,
                    VkShaderStageFlags.Vertex,
                    VkDescriptorBindingFlags.None)));


        VertexLayoutDescription[] mainVertexLayouts = { _meshProvider.LayoutDescription };

        // The selected and out of focus maps' variants, which the wireframe view's _wire variant is named after
        string mainShaderName = _meshProvider.ShaderName;

        if(_renderOutline)
        {
            mainShaderName = _meshProvider.ShaderName + (_meshProvider.UseSelectedShader ? "_selected" : "");
        }
        else if (_renderFocusGhost)
        {
            mainShaderName = _meshProvider.ShaderName + "_focus";
        }

        Tuple<Shader, Shader> res = StaticResourceCache.GetShaders(gd, gd.ResourceFactory, mainShaderName).ToTuple();

        _shaders = new[] { res.Item1, res.Item2 };

        ResourceLayout projViewLayout = StaticResourceCache.GetResourceLayout(
            gd.ResourceFactory,
            StaticResourceCache.SceneParamLayoutDescription);

        ResourceLayout pickingResultLayout = StaticResourceCache.GetResourceLayout(
            gd.ResourceFactory,
            StaticResourceCache.PickingResultDescription);

        ResourceLayout mainPerObjectLayout = StaticResourceCache.GetResourceLayout(gd.ResourceFactory,
            new ResourceLayoutDescription(
                new ResourceLayoutElementDescription(
                    "WorldBuffer",
                    VkDescriptorType.StorageBuffer,
                    VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
                    VkDescriptorBindingFlags.None)));

        ResourceLayout texLayout = StaticResourceCache.GetResourceLayout(gd.ResourceFactory,
            new ResourceLayoutDescription(
                new ResourceLayoutElementDescription(
                    "globalTextures",
                    VkDescriptorType.SampledImage,
                    VkShaderStageFlags.Vertex | VkShaderStageFlags.Fragment,
                    VkDescriptorBindingFlags.None)));

        // The scene's renderables go in the HDR target, where the shaders output linear light
        SpecializationConstant[] specializationConstants =
            SceneTarget.Specialize(_meshProvider.SpecializationConstants, _renderablesSet);

        // Build default pipeline
        GraphicsPipelineDescription pipelineDescription = new();

        // Opaque flvers write the normal, roughness and indirect light beside the color, for the screen space effects
        // A fading opaque one is blended by its alpha, which the shader multiplies by the opacity
        pipelineDescription.BlendState = SceneTarget.BlendFor(_renderablesSet,
            IsFading && !_meshProvider.IsTransparent ? BlendStateDescription.SingleAlphaBlend : _meshProvider.BlendState,
            UsesFlverShader && !_meshProvider.IsTransparent && !IsFading);
        pipelineDescription.DepthStencilState = _meshProvider.DepthWrite && !IsFading
            ? DepthStencilStateDescription.DepthOnlyGreaterEqual
            : DepthStencilStateDescription.DepthOnlyGreaterEqualRead;
        pipelineDescription.RasterizerState = WithDecalBias(new RasterizerStateDescription(
            MaterialOracleCapture.CullFor(_meshProvider.CullMode),
            _meshProvider.FillMode,
            _meshProvider.FrontFace,
            true,
            false));
        pipelineDescription.PrimitiveTopology = _meshProvider.Topology;
        pipelineDescription.ShaderSet = new ShaderSetDescription(
            mainVertexLayouts,
            _shaders, specializationConstants);
        pipelineDescription.ResourceLayouts = new[]
        {
            projViewLayout, mainPerObjectLayout, SceneRenderer.GlobalTexturePool.GetLayout(),
            SceneRenderer.GlobalCubeTexturePool.GetLayout(), SceneRenderer.MaterialBufferAllocator.GetLayout(),
            SamplerSet.SamplersLayout, pickingResultLayout, SceneRenderer.BoneBufferAllocator.GetLayout()
        };
        pipelineDescription.Outputs = SceneTarget.OutputsFor(gd, _renderablesSet);

        // A pipeline not built yet is built on a pool thread during a load, and the mesh constructed again once it
        // is (StaticResourceCache.TryGetPipeline): building one took the render thread up to a second, for the first
        // mesh of each new material, many times a map load. Any running load job counts, as a map's jobs keep
        // running after its load session ends. A mesh that is already drawn (its look changing: selection, focus,
        // filters) defers too, and keeps its current renderables until the new pipelines are built: building the
        // _selected variants' main, picking and outline pipelines here hung the viewport for a second or two on
        // selecting an object of a new material. Otherwise (a mesh's first construction outside a load) it is built
        // here as before.
        var deferPipelines = hadRenderable || SceneRenderer.IsLoadInProgress || !ResourceManager.ActiveJobProgress.IsEmpty;
        var pipelinesPending = false;

        Pipeline? GetPipeline(ref GraphicsPipelineDescription description)
        {
            if (!deferPipelines)
                return StaticResourceCache.GetPipeline(factory, ref description);

            if (StaticResourceCache.TryGetPipeline(factory, description, ScheduleRenderableConstruction, out Pipeline? built))
                return built;

            pipelinesPending = true;
            return null;
        }

        Pipeline? mainPipeline = GetPipeline(ref pipelineDescription);

        // The wireframe view's pipeline: the same, with the _wire variant of the shaders, whose geometry stage gives
        // the fragment stage the triangles' edges. Only described here; it is built when the view is first shown.
        // Meshes whose shader has no _wire variant (collision, navmeshes) are drawn as usual in the view.
        GraphicsPipelineDescription? wireframeDescription = null;
        if (_meshProvider.Topology is VkPrimitiveTopology.TriangleList or VkPrimitiveTopology.TriangleStrip)
        {
            Shader[] wireShaders = StaticResourceCache.GetShadersWithGeometry(gd, gd.ResourceFactory, mainShaderName + "_wire");
            if (wireShaders != null)
            {
                GraphicsPipelineDescription wire = pipelineDescription;
                wire.ShaderSet = new ShaderSetDescription(mainVertexLayouts, wireShaders, specializationConstants);
                wireframeDescription = wire;

                // While the wireframe view is shown its pipeline is built on the next frame (BuildWireframePipelines),
                // on the render thread, and its geometry stage makes it the slowest of them: build it with the others
                if (deferPipelines && RenderSettings.Viewport.Viewport_Wireframe_Enable)
                {
                    GetPipeline(ref wire);
                }
            }
        }

        // Build picking pipeline
        var pickingSpecializationConstants =
            new SpecializationConstant[specializationConstants.Length + 1];
        Array.Copy(specializationConstants, pickingSpecializationConstants,
            specializationConstants.Length);
        pickingSpecializationConstants[pickingSpecializationConstants.Length - 1] =
            new SpecializationConstant(99, true);
        pipelineDescription.ShaderSet = new ShaderSetDescription(
            mainVertexLayouts,
            _shaders, pickingSpecializationConstants);
        Pipeline? pickingPipeline = GetPipeline(ref pipelineDescription);

        // Build the shadow map pipeline: depth alone, from the shader without the selection or focus effects. Both
        // faces are drawn, as map pieces are often open on their far side, which would let the sun through.
        Pipeline? shadowPipeline = null;
        Pipeline? prepassPipeline = null;
        if (_renderablesSet.RenderableSystemIndex == 0 && UsesFlverShader && !_meshProvider.IsTransparent)
        {
            Tuple<Shader, Shader> shadowShaders =
                StaticResourceCache.GetShaders(gd, gd.ResourceFactory, _meshProvider.ShaderName).ToTuple();
            var shadowSpecializationConstants = new SpecializationConstant[specializationConstants.Length + 1];
            Array.Copy(specializationConstants, shadowSpecializationConstants, specializationConstants.Length);
            shadowSpecializationConstants[^1] = new SpecializationConstant(ShadowCascades.ShadowPassConstant, true);

            GraphicsPipelineDescription shadowDescription = pipelineDescription;
            shadowDescription.BlendState = new BlendStateDescription(RgbaFloat.Black);
            shadowDescription.DepthStencilState = DepthStencilStateDescription.DepthOnlyGreaterEqual;
            shadowDescription.RasterizerState = new RasterizerStateDescription(VkCullModeFlags.None,
                VkPolygonMode.Fill, _meshProvider.FrontFace, true, false);
            shadowDescription.ShaderSet = new ShaderSetDescription(mainVertexLayouts,
                new[] { shadowShaders.Item1, shadowShaders.Item2 }, shadowSpecializationConstants);
            shadowDescription.Outputs = ShadowCascades.Outputs;
            shadowPipeline = GetPipeline(ref shadowDescription);

            // The depth prepass: the shadow pass's fragment stage (the camera clip and the alpha test, then nothing
            // written), into the scene target's depth alone, culled as the mesh is. Its depth is the one the mesh's own
            // draw then writes, as FlverShader.vert's position is invariant, so that draw passes the GreaterEqual test
            // where it is in front and the hidden pixels behind it are rejected before they are shaded. Not for a mesh
            // that discards more than the alpha test (selected, out of focus) or draws over what is behind it
            // (fading, decals), nor for one that doesn't write depth.
            var prepass = _meshProvider.DepthWrite && !IsFading && !_meshProvider.IsDecal && !_renderOutline &&
                          !_renderFocusGhost &&
                          _meshProvider.Topology is VkPrimitiveTopology.TriangleList or VkPrimitiveTopology.TriangleStrip;

            if (prepass)
            {
                GraphicsPipelineDescription prepassDescription = shadowDescription;
                prepassDescription.BlendState = SceneTarget.BlendFor(_renderablesSet,
                    new BlendStateDescription(RgbaFloat.Black, BlendAttachmentDescription.NoWrite));
                prepassDescription.DepthStencilState = DepthStencilStateDescription.DepthOnlyGreaterEqual;
                prepassDescription.RasterizerState = new RasterizerStateDescription(
                    MaterialOracleCapture.CullFor(_meshProvider.CullMode),
                    _meshProvider.FillMode,
                    _meshProvider.FrontFace,
                    true,
                    false);
                prepassDescription.Outputs = SceneTarget.OutputsFor(gd, _renderablesSet);
                prepassPipeline = GetPipeline(ref prepassDescription);
            }
        }

        // Collision casts no shadow, but Snap to Floor can land on it: depth alone, from its own shader without the
        // selection or focus effects, written even while collision is drawn see-through. The colour it outputs has
        // no attachment and is dropped.
        Pipeline? depthPipeline = shadowPipeline;
        if (_renderablesSet.RenderableSystemIndex == 0 && _meshProvider is CollisionSubmeshProvider)
        {
            Tuple<Shader, Shader> depthShaders =
                StaticResourceCache.GetShaders(gd, gd.ResourceFactory, _meshProvider.ShaderName).ToTuple();

            GraphicsPipelineDescription depthDescription = pipelineDescription;
            depthDescription.BlendState = new BlendStateDescription(RgbaFloat.Black);
            depthDescription.DepthStencilState = DepthStencilStateDescription.DepthOnlyGreaterEqual;
            depthDescription.RasterizerState = new RasterizerStateDescription(VkCullModeFlags.None,
                VkPolygonMode.Fill, _meshProvider.FrontFace, true, false);
            depthDescription.ShaderSet = new ShaderSetDescription(mainVertexLayouts,
                new[] { depthShaders.Item1, depthShaders.Item2 }, specializationConstants);
            depthDescription.Outputs = ShadowCascades.Outputs;
            depthPipeline = GetPipeline(ref depthDescription);
        }

        // The selection outline's pipeline, deferred during a load as the others are (each material and cull mode
        // has its own, and building one took the render thread up to a second)
        Pipeline? outlinePipeline = null;
        if (_renderOutline && RenderSettings.Viewport.Viewport_Enable_Selection_Outline)
        {
            pipelineDescription.BlendState = SceneTarget.BlendFor(_renderablesSet, BlendStateDescription.SingleOverrideBlend);
            pipelineDescription.DepthStencilState = DepthStencilStateDescription.DepthOnlyGreaterEqual;
            pipelineDescription.RasterizerState = WithDecalBias(new RasterizerStateDescription(
                _meshProvider.SelectedUseBackface
                    ? _meshProvider.CullMode == VkCullModeFlags.Front ? VkCullModeFlags.Back : VkCullModeFlags.Front
                    : _meshProvider.CullMode,
                _meshProvider.FillMode,
                _meshProvider.FrontFace,
                true,
                false));

            // A mesh that deforms needs its outline to deform with it, which only the flver shader can do
            var outlineShader = _meshProvider.ShaderName.Contains("_deform") ? @"FlverShader\FlverShader_deform_outline" : "SimpleFlver_Outline";
            Tuple<Shader, Shader> s = StaticResourceCache.GetShaders(gd, gd.ResourceFactory, outlineShader).ToTuple();
            _shaders = new[] { s.Item1, s.Item2 };
            pipelineDescription.ShaderSet = new ShaderSetDescription(
                mainVertexLayouts,
                _shaders, specializationConstants);
            outlinePipeline = GetPipeline(ref pipelineDescription);
        }

        // Constructed again once they are built (meanwhile the mesh is drawn as it was, or not at all when it is new,
        // as when its geometry isn't resident)
        if (pipelinesPending)
        {
            return;
        }

        RemoveRenderables();

        _pipeline = mainPipeline;
        _pickingPipeline = pickingPipeline;
        _shadowPipeline = shadowPipeline;
        _depthPipeline = depthPipeline;
        _prepassPipeline = prepassPipeline;

        // Create draw call arguments
        MeshDrawParametersComponent meshcomp = new();
        VertexIndexBufferAllocator.VertexIndexBufferHandle geombuffer = _meshProvider.GeometryBuffer!;
        var indexStart = geombuffer.IAllocationStart / (_meshProvider.Is32Bit ? 4u : 2u) +
                         (uint)_meshProvider.IndexOffset;
        meshcomp._indirectArgs.FirstInstance = _worldBuffer.AllocationStart / (uint)sizeof(InstanceData);
        meshcomp._indirectArgs.VertexOffset = (int)(geombuffer.VAllocationStart / _meshProvider.VertexSize);
        meshcomp._indirectArgs.InstanceCount = (uint)Math.Max(_worldBufferInstances, 1);
        meshcomp._indirectArgs.FirstIndex = indexStart;
        meshcomp._indirectArgs.IndexCount = (uint)_meshProvider.IndexCount;

        // Rest of draw parameters
        meshcomp._indexFormat = _meshProvider.Is32Bit ? VkIndexType.Uint32 : VkIndexType.Uint16;
        meshcomp._objectBuffer = _worldBufferInstances > 0
            ? SceneRenderer.GrassInstanceAllocator.Value
            : SceneRenderer.UniformBufferAllocator;
        meshcomp._objectLayout = mainPerObjectLayout;
        meshcomp._bufferIndex = geombuffer.BufferIndex;

        // Instantiate renderable
        BoundingBox bounds = GetWorldBounds();
        _renderable = _renderablesSet.CreateMesh(ref bounds, ref meshcomp);
        _renderablesSet.cRenderKeys[_renderable] = GetRenderKey(0.0f);
        _renderablesSet.cBackToFront[_renderable] = _meshProvider.IsTransparent || IsFading;

        // Pipelines
        _renderablesSet.cPipelines[_renderable] = _pipeline;
        _renderablesSet.cSelectionPipelines[_renderable] = _pickingPipeline;
        _renderablesSet.cShadowPipelines[_renderable] = _castsShadow && !IsFading ? _shadowPipeline : null;
        _renderablesSet.cDepthPipelines[_renderable] = _depthPipeline;

        // Asked each frame whether its material can glow, so the Glow filter runs only when something drawn does
        _renderablesSet.cGlowSources[_renderable] = _meshProvider;

        if (wireframeDescription is GraphicsPipelineDescription wireDescription)
        {
            _renderablesSet.SetWireframePipeline(_renderable, ref wireDescription);
        }

        // Update instance data
        FillWorldBuffer(gd, cl);

        // Selectable
        _renderablesSet.cSelectables[_renderable] = _selectable;

        // Visible
        _renderablesSet.cVisible[_renderable]._visible = _visible;

        _renderablesSet.cSceneVis[_renderable]._renderFilter = _drawfilter;
        _renderablesSet.cSceneVis[_renderable]._drawGroup = _drawgroups;

        // The depth prepass: the same draw, kept in step with the mesh's own (bounds, filter, draw groups and
        // visibility), so it never leaves depth where the mesh isn't drawn
        if (prepassPipeline != null)
        {
            _depthPrepassRenderable = _renderablesSet.CreateMesh(ref bounds, ref meshcomp);
            _renderablesSet.cRenderKeys[_depthPrepassRenderable] = GetRenderKey(0.0f, true);
            _renderablesSet.cPipelines[_depthPrepassRenderable] = prepassPipeline;
            _renderablesSet.cSelectionPipelines[_depthPrepassRenderable] = prepassPipeline;
            _renderablesSet.cDepthPrepass[_depthPrepassRenderable] = true;

            // The wireframe view can leave the surfaces out, and their depth would hide the lines behind them
            _renderablesSet.cHiddenInWireframe[_depthPrepassRenderable] = true;

            _renderablesSet.cSceneVis[_depthPrepassRenderable]._renderFilter = _drawfilter;
            _renderablesSet.cSceneVis[_depthPrepassRenderable]._drawGroup = _drawgroups;
        }

        if (outlinePipeline != null)
        {
            _selectedPipeline = outlinePipeline;

            _selectionOutlineRenderable = _renderablesSet.CreateMesh(ref bounds, ref meshcomp);
            _renderablesSet.cRenderKeys[_selectionOutlineRenderable] = GetRenderKey(0.0f);

            // Pipelines
            _renderablesSet.cPipelines[_selectionOutlineRenderable] = _selectedPipeline;
            _renderablesSet.cSelectionPipelines[_selectionOutlineRenderable] = _selectedPipeline;
            _renderablesSet.cGlowSources[_selectionOutlineRenderable] = _meshProvider;

            // The wireframe view shows the selection by the color of the lines; the outline would fill in the
            // silhouette where the surfaces are left out
            _renderablesSet.cHiddenInWireframe[_selectionOutlineRenderable] = true;

            // Selectable
            _renderablesSet.cSelectables[_selectionOutlineRenderable] = _selectable;
        }

        // The outline renderable is created visible; make it follow the proxy's visibility
        ApplyVisibilityToRenderables();
    }

    public override unsafe void UpdateRenderables(GraphicsDevice gd, CommandList cl, SceneRenderPipeline? sp)
    {
        if (!_meshProvider.IsAvailable() || !_meshProvider.HasMeshData())
        {
            _meshProvider.Unlock();
            return;
        }

        if (!EnsureWorldBuffer())
        {
            return;
        }

        FillWorldBuffer(gd, cl);

        if (_renderable != -1)
        {
            _renderablesSet.cBounds[_renderable] = GetWorldBounds();
        }

        if (_selectionOutlineRenderable != -1)
        {
            _renderablesSet.cBounds[_selectionOutlineRenderable] = GetWorldBounds();
        }

        if (_depthPrepassRenderable != -1)
        {
            _renderablesSet.cBounds[_depthPrepassRenderable] = GetWorldBounds();
        }
    }

    /// <summary>
    ///     Makes sure the world buffer fits the current instances. Instanced meshes use a fixed budget, as
    ///     renderables keep the resource set of the buffer they were built with, so it can't grow under them.
    ///     False if the budget has run out, in which case the mesh isn't drawn.
    /// </summary>
    [MemberNotNullWhen(true, nameof(_worldBuffer))]
    private unsafe bool EnsureWorldBuffer()
    {
        var instances = _instanceTransforms?.Length ?? 0;

        if (_worldBuffer != null && _worldBufferInstances == instances)
        {
            return true;
        }

        _worldBuffer?.Dispose();

        _worldBuffer = instances > 0
            ? SceneRenderer.GrassInstanceAllocator.Value.TryAllocate((uint)(sizeof(InstanceData) * instances), sizeof(InstanceData))
            : SceneRenderer.TryAllocateInstance();

        _worldBufferInstances = instances;

        return _worldBuffer != null;
    }

    private void FillWorldBuffer(GraphicsDevice gd, CommandList cl)
    {
        InstanceData dat = CreateInstanceData();

        if (_worldBufferInstances == 0)
        {
            _worldBuffer!.FillBuffer(gd, cl, ref dat);
            return;
        }

        var instances = new InstanceData[_worldBufferInstances];
        Matrix4x4 attachedWorld = _attachTransform * _world;

        for (var i = 0; i < instances.Length; i++)
        {
            instances[i] = dat;
            instances[i].WorldMatrix = _meshProvider.ObjectTransform * _instanceTransforms![i] * attachedWorld;
        }

        _worldBuffer!.FillBuffer(gd, cl, instances);
    }

    private InstanceData CreateInstanceData()
    {
        InstanceData dat = new();
        dat.WorldMatrix = _meshProvider.ObjectTransform * _attachTransform * _world;
        dat.MaterialID = _meshProvider.MaterialIndex;

        if (!_receivesShadow && UsesFlverShader)
        {
            dat.MaterialID |= NoShadowMaterialFlag;
        }

        // The lighting set has a lane of its own; only the flver shader reads it
        dat.LightingSet = UsesFlverShader ? _lightSet : 0u;
        dat.Fade = UsesFlverShader ? BitConverter.SingleToUInt32Bits(1 - _opacity) : 0u;
        // The collision shader takes its hit filter's colour, in place of the collision type's, from the same lanes
        Vector4? tint = UsesFlverShader ? _tint
            : _meshProvider is CollisionSubmeshProvider && _hitFilter is int hitFilter ? CollisionHitFilterColors.GetTint(hitFilter)
            : null;
        (dat.TintRG, dat.TintBA) = InstanceData.PackTint(tint);

        if (_meshProvider.BoneBuffer != null)
        {
            dat.BoneStartIndex = _meshProvider.BoneBuffer.AllocationStart / 64;
        }
        else
        {
            dat.BoneStartIndex = 0;
        }

        if (_animator != null && _meshProvider is FlverSubmeshProvider flverMesh &&
            _meshProvider.GeometryBuffer != null)
        {
            var vertexOffset = _meshProvider.GeometryBuffer.VAllocationStart / _meshProvider.VertexSize;

            if (_animator.TryGetMeshState(flverMesh.MeshIndex, vertexOffset, out var boneStart, out var skinReference,
                    out Matrix4x4? transform))
            {
                dat.BoneStartIndex = boneStart;
                dat.SkinReference = skinReference;

                if (transform != null)
                {
                    dat.WorldMatrix = transform.Value * _attachTransform * _world;
                }
            }
        }

        // A static, lightmapped material: its lightmap entry where an animated mesh keeps its skin
        if (dat.SkinReference == 0 && _meshProvider is FlverSubmeshProvider { Material: { UsesLightmap: true } material })
        {
            // Without an entry it is marked missing, which only the lighting debug view shows
            dat.SkinReference = InstanceData.LightmapFlag |
                                (_lightmap != null && _lightmap.TryGetEntry(material.MaterialName, out var lightmapEntry)
                                    ? lightmapEntry
                                    : InstanceData.MissingLightmap);
        }

        dat.EntityID = GetPackedEntityID(_renderablesSet.RenderableSystemIndex, _renderable);
        return dat;
    }

    private BoundingBox GetWorldBounds()
    {
        if (_instanceTransforms is { Length: > 0 })
        {
            // Instances are scaled up to 200%, and the mesh can be turned any way around its position
            var margin = (_meshProvider.Bounds.Max - _meshProvider.Bounds.Min).Length() * 2f;
            Vector3 extent = new(margin);
            BoundingBox grown = new(_instanceBounds.Min - extent, _instanceBounds.Max + extent);

            return BoundingBox.Transform(grown, _attachTransform * _world);
        }

        BoundingBox bounds = BoundingBox.Transform(_meshProvider.Bounds, _meshProvider.ObjectTransform * _attachTransform * _world);

        if (_animator != null)
        {
            // Culling cannot see the vertex shader, and limbs can swing well outside the rest pose
            Vector3 margin = (bounds.Max - bounds.Min) * 1.5f + Vector3.One;
            bounds = new BoundingBox(bounds.Min - margin, bounds.Max + margin);
        }

        return bounds;
    }

    public override void DestroyRenderables()
    {
        if (_renderable != -1)
        {
            _renderablesSet.RemoveRenderable(_renderable);
            _renderable = -1;
        }

        if (_selectionOutlineRenderable != -1)
        {
            _renderablesSet.RemoveRenderable(_selectionOutlineRenderable);
            _selectionOutlineRenderable = -1;
        }

        if (_depthPrepassRenderable != -1)
        {
            _renderablesSet.RemoveRenderable(_depthPrepassRenderable);
            _depthPrepassRenderable = -1;
        }

        foreach (MeshRenderableProxy c in SnapshotSubmeshes())
        {
            c.DestroyRenderables();
        }
    }

    public override void SetSelectable(ISelectable sel)
    {
        _selectable = new WeakReference<ISelectable>(sel);
        if (_renderable != -1)
        {
            _renderablesSet.cSelectables[_renderable] = _selectable;
        }

        foreach (MeshRenderableProxy child in SnapshotSubmeshes())
        {
            child.SetSelectable(sel);
        }
    }

    /// <param name="prepass">The key of the mesh's depth prepass, which sorts ahead of the opaque meshes' own draws</param>
    public RenderKey GetRenderKey(float distance, bool prepass = false)
    {
        Pipeline? keyPipeline = prepass ? _prepassPipeline : _pipeline;
        var code = keyPipeline != null ? (ulong)(uint)keyPipeline.GetHashCode() : 0;
        ulong index = 0;

        var cameraDistanceInt = (uint)Math.Min(uint.MaxValue, distance * 1000f);

        if (_meshProvider.IsAvailable())
        {
            if (_meshProvider.TryLock())
            {
                index = _meshProvider.Is32Bit ? 1u : 0;
                _meshProvider.Unlock();
            }
        }

        // Instanced meshes use another resource set, so mixed in with the rest they would split it into
        // a batch at every change, which can be enough to run out of batches
        var instanced = _worldBufferInstances > 0 ? 1ul << 63 : 0;

        // Below the instanced bit, the mesh's own draws set bit 62 and its prepass doesn't, so the prepass of the
        // non-instanced meshes is drawn before any of them (and the instanced meshes' before theirs). The order is only
        // for speed: a draw before the prepass is drawn as without one.
        var afterPrepass = prepass ? 0 : 1ul << 62;

        return new RenderKey(instanced | afterPrepass | (code << 41 & ((1ul << 62) - 1)) | index << 40 |
                             ((ulong)(_renderablesSet.cDrawParameters[_renderable]._bufferIndex & 0xFF) << 32) +
                              cameraDistanceInt);
    }

    // Creating a renderable is separate from finding the resource: find the resource in a ResourcePool (or build a
    // RawMeshProvider from your own data), then pass the handle or provider to one of these.

    /// <summary>
    ///     Renders any mesh source: a provider made from a pool resource (MeshProviderCache) or from raw data (RawMeshProvider).
    /// </summary>
    public static MeshRenderableProxy FromProvider(RenderScene scene, MeshProvider provider,
        ModelMarkerType modelType = ModelMarkerType.None)
    {
        return new MeshRenderableProxy(scene.OpaqueRenderables, provider, modelType);
    }

    /// <summary>
    ///     Renders a model, collision or navmesh resource found with <see cref="ResourcePool.Find{T}" />.
    ///     The resource doesn't have to be loaded yet; the renderable appears when it is.
    /// </summary>
    public static MeshRenderableProxy FromHandle(RenderScene scene, IResourceHandle handle,
        ModelMarkerType modelType = ModelMarkerType.None)
    {
        return FromProvider(scene, MeshProviderCache.GetProvider(handle), modelType);
    }

    public static MeshRenderableProxy MeshRenderableFromFlverResource(RenderScene scene,
        ResourceHandle<FlverResource> handle, ModelMarkerType modelType, string uid, IEnumerable<int>? masks)
    {
        return FromProvider(scene, MeshProviderCache.GetFlverMeshProvider(handle, masks, uid), modelType);
    }

    /// <summary>
    ///     Renders a single submesh of a model. Only that submesh's child proxy is ever created.
    /// </summary>
    public static MeshRenderableProxy MeshRenderableFromFlverSubmesh(RenderScene scene,
        ResourceHandle<FlverResource> handle, ModelMarkerType modelType, string uid, IEnumerable<int>? masks,
        int submeshIndex)
    {
        return new MeshRenderableProxy(scene.OpaqueRenderables,
            MeshProviderCache.GetFlverMeshProvider(handle, masks, uid), modelType, true, "", submeshIndex);
    }

    public static MeshRenderableProxy MeshRenderableFromCollisionResource(RenderScene scene,
        ResourceHandle<HavokCollisionResource> handle, ModelMarkerType modelType)
    {
        return FromProvider(scene, MeshProviderCache.GetCollisionMeshProvider(handle), modelType);
    }

    public static MeshRenderableProxy MeshRenderableFromNVMResource(RenderScene scene,
        ResourceHandle<NVMNavmeshResource> handle, ModelMarkerType modelType)
    {
        return FromProvider(scene, MeshProviderCache.GetNVMMeshProvider(handle), modelType);
    }

    public static MeshRenderableProxy MeshRenderableFromHavokNavmeshResource(RenderScene scene,
        ResourceHandle<HavokNavmeshResource> handle, ModelMarkerType modelType, bool temp = false)
    {
        return FromProvider(scene, MeshProviderCache.GetHavokNavMeshProvider(handle, temp), modelType);
    }


    private int? _requestedSubmeshIndex = null;
    private bool _restrictToSingleSubmesh = false;

    // True when OnProviderAvailable built only the requested child, so _submeshes no longer maps 1:1 to
    // the provider's child indices and there is nothing left to trim.
    private bool _submeshesFiltered = false;

    public void RequestSubmesh(int index)
    {
        _requestedSubmeshIndex = index;
        _restrictToSingleSubmesh = true;

        // If already loaded, apply immediately
        if (_submeshes.Count > 0)
        {
            ApplySubmeshSelection();
        }
    }

    private void ApplySubmeshSelection()
    {
        if (!_requestedSubmeshIndex.HasValue || _submeshesFiltered)
            return;

        int index = _requestedSubmeshIndex.Value;

        List<MeshRenderableProxy> removed = new();

        lock (_submeshLock)
        {
            if (index < 0 || index >= _submeshes.Count)
                return;

            for (int i = _submeshes.Count - 1; i >= 0; i--)
            {
                if (i == index)
                    continue;

                removed.Add(_submeshes[i]);
                _submeshes.RemoveAt(i);
            }
        }

        foreach (MeshRenderableProxy sub in removed)
        {
            sub.Dispose();
        }
    }

    public override void Dispose()
    {
        UnregisterAndRelease();
        base.Dispose();
        GC.SuppressFinalize(this);
    }
}
