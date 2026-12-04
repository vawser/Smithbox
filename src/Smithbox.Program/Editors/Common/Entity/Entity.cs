using Andre.Formats;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Xml.Serialization;
using Veldrid.Utilities;
using PropChangeAction = StudioCore.Editors.MapEditor.PropChangeAction;

namespace StudioCore.Editors.Common;

/// <summary>
/// A mesh marking an EDGE point, which is placed relative to its entity.
/// </summary>
public record EdgePointMesh(RenderableProxy Mesh, Matrix4x4 LocalTransform);

/// <summary>
/// A batch of the cells of a WALL file, which is placed relative to its collision part.
/// The primitive is held so its geometry can be freed along with the mesh.
/// </summary>
public record WallMesh(RenderableProxy Mesh, DbgPrimWallCells Primitive);

/// <summary>
/// How a placement preview shows an entity: placed normally, hidden, or drawn as a ghost.
/// </summary>
public enum PlacementPreviewState
{
    Placed,
    Hidden,
    Ghosted
}

/// <summary>
/// The model of a part placed by a prefab asset, which is placed relative to the prefab.
/// </summary>
public record PrefabMemberMesh(RenderableProxy Mesh, Matrix4x4 LocalTransform);

/// <summary>
/// A logical map object that can be either a part, region, event, or light. Uses reflection to access and update properties
/// </summary>
public class Entity : ISelectable, IDisposable
{
    public readonly string EntityCacheUID = Guid.NewGuid().ToString("N");

    public string ModelName;

    /// <summary>
    /// Internal. Visibility of the entity.
    /// </summary>
    private bool _EditorVisible = true;

    /// <summary>
    /// Internal. Associated render scene mesh for the entity.
    /// </summary>
    private RenderableProxy _renderSceneMesh;

    /// <summary>
    /// Internal. Associated collision mesh for the entity.
    /// </summary>
    private RenderableProxy _collisionSceneMesh;
    private IReadOnlyList<RenderableProxy> _collisionLayerMeshes;
    private RenderableProxy _selectionFillMesh;
    private RenderableProxy _selectionWireMesh;
    private IReadOnlyList<RenderableProxy> _grassSceneMeshes;
    private IReadOnlyList<EdgePointMesh> _edgePointMeshes;
    private IReadOnlyList<WallMesh> _wallMeshes;
    private IReadOnlyList<PrefabMemberMesh> _prefabMemberMeshes;
    private IReadOnlyList<PrefabMemberMesh> _prefabMemberCollisionMeshes;

    /// <summary>
    /// Cached name for the entity.
    /// </summary>
    public string CachedAliasName;

    /// <summary>
    /// Internal. Bool to track if render scene mesh has been disposed of.
    /// </summary>
    private bool disposedValue;

    /// <summary>
    /// True once this entity has been disposed, such as by its map being unloaded.
    /// </summary>
    [XmlIgnore] public bool IsDisposed => disposedValue;

    /// <summary>
    /// Objects referencing the entity.
    /// </summary>
    public HashSet<Entity> ReferencingObjects;

    /// <summary>
    /// Temporary Transform used by the entity.
    /// </summary>
    private Transform TempTransform = Transform.Default;

    /// <summary>
    /// Bool to track if Temporary Transform is used.
    /// </summary>
    private bool UseTempTransform;

    /// <summary>
    /// The transform of a gizmo drag in progress, for entities that draw it their own way
    /// </summary>
    protected Transform? ActiveTemporaryTransform => UseTempTransform ? TempTransform : null;

    private IUniverse Owner;

    /// <summary>
    /// Default constructor.
    /// </summary>
    public Entity(IUniverse universe)
    {
        Owner = universe;
    }

    /// <summary>
    /// Constructor: container, object
    /// </summary>
    public Entity(IUniverse universe, ObjectContainer map, object msbo)
    {
        Owner = universe;
        Container = map;
        WrappedObject = msbo;
    }

    /// <summary>
    /// The wrapped object for this entity.
    /// </summary>
    public object WrappedObject { get; set; }

    /// <summary>
    /// The object container for this entity.
    /// </summary>
    [XmlIgnore] public ObjectContainer Container { get; set; }

    /// <summary>
    /// The parent entity of this entity.
    /// </summary>
    [XmlIgnore] public Entity Parent { get; set; }

    /// <summary>
    /// A list that contains all the children of this entity.
    /// </summary>
    public IReadOnlyList<Entity> Children => _children;

    private readonly List<Entity> _children = new();

    /// <summary>
    /// A map that contains references for each property.
    /// </summary>
    [XmlIgnore]
    public Dictionary<string, object[]> References { get; } = new();

    /// <summary>
    /// A bool to track if the entity has a tranform.
    /// </summary>
    [XmlIgnore] public virtual bool HasTransform => false;

    /// <summary>
    /// The text displayed at this entity's position in the viewport. Null if it has none.
    /// </summary>
    [XmlIgnore] public virtual string ViewportLabel => null;

    /// <summary>
    /// The associated render scene mesh for this entity.
    /// </summary>
    [XmlIgnore]
    public RenderableProxy RenderSceneMesh
    {
        set
        {
            // The outline lives on the proxy, so a replacement proxy must inherit it
            var keepOutline = IsSelected || (_renderSceneMesh?.RenderSelectionOutline ?? false);

            _renderSceneMesh?.Dispose();
            _renderSceneMesh = value;

            if (_renderSceneMesh != null && keepOutline)
            {
                _renderSceneMesh.RenderSelectionOutline = true;
            }

            ApplyMeshState();

            // ApplyMeshState skips entities without a transform (e.g. model meshes), so a new proxy would
            // otherwise start visible even if this entity is hidden.
            if (_renderSceneMesh != null)
            {
                _renderSceneMesh.Visible = IsRenderMeshVisible;
            }

            // Nothing is displayed for this entity any more, e.g. it has been deleted
            if (value == null)
            {
                CollisionSceneMesh = null;
                CollisionLayerMeshes = null;
                SelectionFillMesh = null;
                SelectionWireMesh = null;
                GrassSceneMeshes = null;
                EdgePointMeshes = null;
                WallMeshes = null;
                PrefabMemberMeshes = null;
                PrefabMemberCollisionMeshes = null;
            }
        }
        get => _renderSceneMesh;
    }

    /// <summary>
    /// The meshes of the other collision types displayed alongside the render scene mesh, for collision parts
    /// that display several at once (e.g. low and high). They all belong to this entity.
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<RenderableProxy> CollisionLayerMeshes
    {
        set
        {
            if (_collisionLayerMeshes != null)
            {
                foreach (RenderableProxy mesh in _collisionLayerMeshes)
                {
                    mesh.Dispose();
                }
            }

            _collisionLayerMeshes = value;

            if (_collisionLayerMeshes != null)
            {
                foreach (RenderableProxy mesh in _collisionLayerMeshes)
                {
                    mesh.RenderSelectionOutline = IsSelected;
                }
            }

            ApplyMeshState();
        }
        get => _collisionLayerMeshes;
    }

    /// <summary>
    /// The collision mesh displayed alongside the render scene mesh, for entities that have both (e.g. assets).
    /// </summary>
    [XmlIgnore]
    public RenderableProxy CollisionSceneMesh
    {
        set
        {
            _collisionSceneMesh?.Dispose();
            _collisionSceneMesh = value;

            if (_collisionSceneMesh != null && IsSelected)
            {
                _collisionSceneMesh.RenderSelectionOutline = true;
            }

            ApplyMeshState();
        }
        get => _collisionSceneMesh;
    }

    /// <summary>
    /// The grass meshes laid upon the render scene mesh, one per grass type used (e.g. map pieces and assets).
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<RenderableProxy> GrassSceneMeshes
    {
        set
        {
            if (_grassSceneMeshes != null)
            {
                foreach (RenderableProxy mesh in _grassSceneMeshes)
                {
                    mesh.Dispose();
                }
            }

            _grassSceneMeshes = value;

            ApplyMeshState();
        }
        get => _grassSceneMeshes;
    }

    /// <summary>
    /// The meshes marking the EDGE points of this entity, each placed relative to it.
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<EdgePointMesh> EdgePointMeshes
    {
        set
        {
            if (_edgePointMeshes != null)
            {
                foreach (EdgePointMesh entry in _edgePointMeshes)
                {
                    entry.Mesh.Dispose();
                }
            }

            _edgePointMeshes = value;

            ApplyMeshState();
        }
        get => _edgePointMeshes;
    }

    /// <summary>
    /// The meshes displaying the WALL file of this collision part, placed relative to it.
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<WallMesh> WallMeshes
    {
        set
        {
            if (_wallMeshes != null)
            {
                foreach (WallMesh entry in _wallMeshes)
                {
                    entry.Mesh.Dispose();
                    entry.Primitive.Release();
                }
            }

            _wallMeshes = value;

            ApplyMeshState();
        }
        get => _wallMeshes;
    }

    /// <summary>
    /// The models of the parts placed by a prefab asset, each placed relative to it. They all belong to this
    /// entity, so the prefab is selected and moved as one.
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<PrefabMemberMesh> PrefabMemberMeshes
    {
        set
        {
            if (_prefabMemberMeshes != null)
            {
                foreach (PrefabMemberMesh entry in _prefabMemberMeshes)
                {
                    entry.Mesh.Dispose();
                }
            }

            _prefabMemberMeshes = value;

            SetPrefabMemberOutline(IsSelected);
            ApplyMeshState();
        }
        get => _prefabMemberMeshes;
    }

    /// <summary>
    /// The collision meshes of the parts placed by a prefab asset, each placed relative to it. Kept apart from
    /// the member models, as they are only built while object collision is displayed.
    /// </summary>
    [XmlIgnore]
    public IReadOnlyList<PrefabMemberMesh> PrefabMemberCollisionMeshes
    {
        set
        {
            if (_prefabMemberCollisionMeshes != null)
            {
                foreach (PrefabMemberMesh entry in _prefabMemberCollisionMeshes)
                {
                    entry.Mesh.Dispose();
                }
            }

            _prefabMemberCollisionMeshes = value;

            SetPrefabMemberOutline(IsSelected);
            ApplyMeshState();
        }
        get => _prefabMemberCollisionMeshes;
    }

    /// <summary>
    /// Every mesh placed relative to a prefab asset: the member models, then their collision.
    /// </summary>
    private IEnumerable<PrefabMemberMesh> AllPrefabMemberMeshes()
    {
        if (_prefabMemberMeshes != null)
        {
            foreach (PrefabMemberMesh entry in _prefabMemberMeshes)
                yield return entry;
        }

        if (_prefabMemberCollisionMeshes != null)
        {
            foreach (PrefabMemberMesh entry in _prefabMemberCollisionMeshes)
                yield return entry;
        }
    }

    /// <summary>
    /// The volume displayed alongside the render scene mesh while this entity is selected (e.g. regions).
    /// </summary>
    [XmlIgnore]
    public RenderableProxy SelectionFillMesh
    {
        set
        {
            _selectionFillMesh?.Dispose();
            _selectionFillMesh = value;

            if (_selectionFillMesh != null && IsSelected)
            {
                _selectionFillMesh.RenderSelectionOutline = true;
            }

            ApplyMeshState();
        }
        get => _selectionFillMesh;
    }

    /// <summary>
    /// Whether the selection fill mesh is displayed all the time instead of only while selected (e.g. placeholders).
    /// </summary>
    [XmlIgnore]
    public bool FillAlwaysVisible { get; protected set; }

    private bool IsFillVisible => IsShown && (IsSelected || FillAlwaysVisible);

    /// <summary>
    /// A wireframe displayed only while this entity is selected, for entities whose render scene mesh is not
    /// an outline of their shape (e.g. fog volumes, which display the fog itself).
    /// </summary>
    [XmlIgnore]
    public RenderableProxy SelectionWireMesh
    {
        set
        {
            _selectionWireMesh?.Dispose();
            _selectionWireMesh = value;

            if (_selectionWireMesh != null && IsSelected)
            {
                _selectionWireMesh.RenderSelectionOutline = true;
            }

            ApplyMeshState();
        }
        get => _selectionWireMesh;
    }

    private bool IsWireVisible => IsShown && IsSelected;

    /// <summary>
    /// Whether this entity is drawn as an icon while unselected instead of its render scene mesh (e.g. regions,
    /// with the Region Icons viewport filter on). The mesh is then only drawn, and so only picked, while selected.
    /// </summary>
    [XmlIgnore]
    public virtual bool ShowAsIcon => false;

    private bool IsRenderMeshVisible => IsShown && (IsSelected || !ShowAsIcon);

    /// <summary>
    /// Shows or hides the render scene mesh after <see cref="ShowAsIcon"/> has changed.
    /// </summary>
    public void RefreshRenderMeshVisibility()
    {
        if (_renderSceneMesh != null)
        {
            _renderSceneMesh.Visible = IsRenderMeshVisible;
        }
    }

    /// <summary>
    /// A bool to track if this entity has render groups.
    /// </summary>
    [XmlIgnore] 
    public bool HasRenderGroups { get; private set; } = true;

    private string _name = null;

    /// <summary>
    /// The name of this entity.
    /// </summary>
    [XmlIgnore]
    public virtual string Name
    {
        get
        {
            if (_name != null)
            {
                return _name;
            }

            if (WrappedObject != null)
            {
                var propInfo = WrappedObject.GetType().GetProperty("Name");

                if (propInfo != null)
                {
                    _name = (string)propInfo.GetValue(WrappedObject, null);
                }
            }

            return _name;
        }
        set
        {
            if (value == null)
            {
                _name = null;
            }
            else
            {
                var propInfo = WrappedObject.GetType().GetProperty("Name");
                if (propInfo != null)
                {
                    propInfo.SetValue(WrappedObject, value);
                    _name = value;
                }
            }
        }
    }

    /// <summary>
    /// Determines if the name is supported by the Wrapped Object
    /// </summary>
    public bool SupportsName = true;

    /// <summary>
    /// The 'pretty' name of this entity.
    /// </summary>
    [XmlIgnore] public virtual string PrettyName => Name;

    /// <summary>
    /// The render group reference name of this entity.
    /// </summary>
    [XmlIgnore] public string RenderGroupRefName { get; private set; }

    /// <summary>
    /// The drawgroups of this entity.
    /// </summary>
    [XmlIgnore] public uint[] DrawGroups { get; set; }

    /// <summary>
    /// The display groups of this entity.
    /// </summary>
    [XmlIgnore] public uint[] CollisionMasks { get; set; }

    /// <summary>
    /// The display groups of this entity.
    /// </summary>
    [XmlIgnore] public uint[] DisplayGroups { get; set; }

    /// <summary>
    /// The visibility of this entity.
    /// </summary>
    [XmlIgnore]
    public bool EditorVisible
    {
        get => _EditorVisible;
        set
        {
            _EditorVisible = value;
            ApplyVisibility();

            foreach (Entity child in Children)
            {
                child.EditorVisible = _EditorVisible;
            }
        }
    }

    private PlacementPreviewState _placement = PlacementPreviewState.Placed;

    /// <summary>
    /// What a placement preview (NR Session Preview) says about this entity. Kept apart from
    /// <see cref="EditorVisible"/>, so the user's own visibility survives turning the preview off.
    /// </summary>
    [XmlIgnore]
    public PlacementPreviewState PlacementPreview
    {
        get => _placement;
        set
        {
            if (_placement == value)
                return;

            _placement = value;
            ApplyVisibility();
            UpdateFocusState();
        }
    }

    /// <summary>
    /// Whether the entity's meshes are drawn: visible to the user (or revealed by its selection) and not hidden
    /// by a placement preview.
    /// </summary>
    private bool IsShown => (_EditorVisible || (IsSelected && RevealWhenSelected))
        && _placement != PlacementPreviewState.Hidden;

    /// <summary>
    /// Whether this entity is drawn while selected even when hidden. <see cref="EditorVisible"/> is left as it is,
    /// so the entity is hidden again once deselected.
    /// </summary>
    protected virtual bool RevealWhenSelected => false;

    /// <summary>
    /// Re-applies the visibility of the entity's meshes, e.g. after <see cref="RevealWhenSelected"/> has changed.
    /// </summary>
    public void RefreshVisibility()
    {
        ApplyVisibility();
    }

    private void ApplyVisibility()
    {
        {
            if (RenderSceneMesh != null)
            {
                RenderSceneMesh.Visible = IsRenderMeshVisible;
            }

            if (CollisionSceneMesh != null)
            {
                CollisionSceneMesh.Visible = IsShown;
            }

            if (_collisionLayerMeshes != null)
            {
                foreach (RenderableProxy mesh in _collisionLayerMeshes)
                {
                    mesh.Visible = IsShown;
                }
            }

            if (SelectionFillMesh != null)
            {
                SelectionFillMesh.Visible = IsFillVisible;
            }

            if (SelectionWireMesh != null)
            {
                SelectionWireMesh.Visible = IsWireVisible;
            }

            if (_grassSceneMeshes != null)
            {
                foreach (RenderableProxy mesh in _grassSceneMeshes)
                {
                    mesh.Visible = IsShown;
                }
            }

            if (_edgePointMeshes != null)
            {
                foreach (EdgePointMesh entry in _edgePointMeshes)
                {
                    entry.Mesh.Visible = IsShown;
                }
            }

            if (_wallMeshes != null)
            {
                foreach (WallMesh entry in _wallMeshes)
                {
                    entry.Mesh.Visible = IsShown;
                }
            }

            foreach (PrefabMemberMesh entry in AllPrefabMemberMeshes())
            {
                entry.Mesh.Visible = IsShown;
            }
        }
    }

    /// <summary>
    /// True if this entity belongs to a map that is out of focus.
    /// </summary>
    [XmlIgnore]
    public bool IsFocusGhosted => (Container is MapContainer map && map.IsOutOfFocus) || _placement == PlacementPreviewState.Ghosted;

    /// <summary>
    /// Updates the meshes of this entity after the focused maps have changed.
    /// </summary>
    public void UpdateFocusState()
    {
        var ghosted = IsFocusGhosted;

        if (_renderSceneMesh != null)
        {
            _renderSceneMesh.RenderFocusGhost = ghosted;
        }

        if (_collisionSceneMesh != null)
        {
            _collisionSceneMesh.RenderFocusGhost = ghosted;
        }

        if (_collisionLayerMeshes != null)
        {
            foreach (RenderableProxy mesh in _collisionLayerMeshes)
            {
                mesh.RenderFocusGhost = ghosted;
            }
        }

        if (_selectionFillMesh != null)
        {
            _selectionFillMesh.RenderFocusGhost = ghosted;
        }

        if (_selectionWireMesh != null)
        {
            _selectionWireMesh.RenderFocusGhost = ghosted;
        }

        if (_grassSceneMeshes != null)
        {
            foreach (RenderableProxy mesh in _grassSceneMeshes)
            {
                mesh.RenderFocusGhost = ghosted;
            }
        }

        if (_edgePointMeshes != null)
        {
            foreach (EdgePointMesh entry in _edgePointMeshes)
            {
                entry.Mesh.RenderFocusGhost = ghosted;
            }
        }

        if (_wallMeshes != null)
        {
            foreach (WallMesh entry in _wallMeshes)
            {
                entry.Mesh.RenderFocusGhost = ghosted;
            }
        }

        foreach (PrefabMemberMesh entry in AllPrefabMemberMeshes())
        {
            entry.Mesh.RenderFocusGhost = ghosted;
        }
    }

    /// <summary>
    /// Function executed upon the disposal of this entity.
    /// </summary>
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public bool IsSelected { get; set; }

    public void OnSelected()
    {
        IsSelected = true;

        UpdateRenderModel();

        if (!_EditorVisible)
        {
            ApplyVisibility();
        }

        if (RenderSceneMesh != null)
        {
            RenderSceneMesh.RenderSelectionOutline = true;
        }

        if (CollisionSceneMesh != null)
        {
            CollisionSceneMesh.RenderSelectionOutline = true;
        }

        SetCollisionLayerOutline(true);
        SetPrefabMemberOutline(true);

        if (SelectionFillMesh != null)
        {
            SelectionFillMesh.RenderSelectionOutline = true;
        }

        if (SelectionWireMesh != null)
        {
            SelectionWireMesh.RenderSelectionOutline = true;
        }
    }

    public void OnDeselected()
    {
        IsSelected = false;

        UpdateRenderModel();

        if (!_EditorVisible)
        {
            ApplyVisibility();
        }

        if (RenderSceneMesh != null)
        {
            RenderSceneMesh.RenderSelectionOutline = false;
        }

        if (CollisionSceneMesh != null)
        {
            CollisionSceneMesh.RenderSelectionOutline = false;
        }

        SetCollisionLayerOutline(false);
        SetPrefabMemberOutline(false);

        if (SelectionFillMesh != null)
        {
            SelectionFillMesh.RenderSelectionOutline = false;
        }

        if (SelectionWireMesh != null)
        {
            SelectionWireMesh.RenderSelectionOutline = false;
        }
    }

    private void SetCollisionLayerOutline(bool outline)
    {
        if (_collisionLayerMeshes == null)
            return;

        foreach (RenderableProxy mesh in _collisionLayerMeshes)
        {
            mesh.RenderSelectionOutline = outline;
        }
    }

    private void SetPrefabMemberOutline(bool outline)
    {
        foreach (PrefabMemberMesh entry in AllPrefabMemberMeshes())
        {
            entry.Mesh.RenderSelectionOutline = outline;
        }
    }

    /// <summary>
    /// Add a child entity to this entity.
    /// </summary>
    public void AddChild(Entity child)
    {
        if (child.Parent != null)
        {
            child.Parent._children.Remove(child);
        }

        child.Parent = this;

        // Update the containing map for map entities.
        if (Container.GetType() == typeof(MapContainer) && child.Container.GetType() == typeof(MapContainer))
        {
            child.Container = Container;
        }

        _children.Add(child);
        child.UpdateRenderModel();
    }

    /// <summary>
    /// Add a child entity at the specified index for this entity.
    /// </summary>
    public void AddChild(Entity child, int index)
    {
        if (child.Parent != null)
        {
            child.Parent._children.Remove(child);
        }

        child.Parent = this;

        // Update the containing map for map entities.
        if (Container.GetType() == typeof(MapContainer) && child.Container.GetType() == typeof(MapContainer))
        {
            child.Container = Container;
        }

        _children.Insert(index, child);
        child.UpdateRenderModel();
    }

    /// <summary>
    /// Return the index of the passed child entity.
    /// </summary>
    public int ChildIndex(Entity child)
    {
        for (var i = 0; i < Children.Count(); i++)
        {
            if (Children[i] == child)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Remove a child entry from this entity.
    /// </summary>
    public int RemoveChild(Entity child)
    {
        for (var i = 0; i < Children.Count(); i++)
        {
            if (Children[i] == child)
            {
                Children[i].Parent = null;
                _children.RemoveAt(i);
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Return a duplicate of the passed entity.
    /// </summary>
    internal virtual Entity DuplicateEntity(object clone)
    {
        return new Entity(Owner, Container, clone);
    }

    /// <summary>
    /// Return a deep copy of the passed entity as a generic object.
    /// </summary>
    public object DeepCopyObject(object obj)
    {
        if(obj == null) 
            return null;

        Type typ = obj.GetType();

        // use copy constructor if available
        var typs = new Type[1];
        typs[0] = typ;
        ConstructorInfo constructor = typ.GetConstructor(typs);
        if (constructor != null)
        {
            return constructor.Invoke(new[] { obj });
        }

        // Try either default constructor or name constructor
        typs[0] = typeof(string);
        constructor = typ.GetConstructor(typs);
        object clone;
        if (constructor != null)
        {
            clone = constructor.Invoke(new object[] { "" });
        }
        else
        {
            // Otherwise use standard constructor and abuse reflection
            constructor = typ.GetConstructor(Type.EmptyTypes);
            clone = constructor.Invoke(null);
        }

        foreach (PropertyInfo sourceProperty in typ.GetProperties())
        {
            PropertyInfo targetProperty = typ.GetProperty(sourceProperty.Name);
            if (sourceProperty.PropertyType.IsArray)
            {
                var arr = (Array)sourceProperty.GetValue(obj);
                Array.Copy(arr, (Array)targetProperty.GetValue(clone), arr.Length);
            }
            else if (sourceProperty.CanWrite)
            {
                if (sourceProperty.PropertyType.IsClass && sourceProperty.PropertyType != typeof(string))
                {
                    targetProperty.SetValue(clone, DeepCopyObject(sourceProperty.GetValue(obj, null)), null);
                }
                else
                {
                    targetProperty.SetValue(clone, sourceProperty.GetValue(obj, null), null);
                }
            }
            // Sanity check
            // Console.WriteLine($"Can't copy {type.Name} {sourceProperty.Name} of type {sourceProperty.PropertyType}");
        }

        return clone;
    }

    /// <summary>
    /// Return a clone of this entity.
    /// </summary>
    public virtual Entity Clone()
    {
        var clone = DeepCopyObject(WrappedObject);
        Entity obj = DuplicateEntity(clone);
        return obj;
    }

    private Dictionary<string, PropertyInfo> _cachedProperties = new();

    /// <summary>
    /// Return the value of the passed property string.
    /// </summary>
    public object GetPropertyValue(string prop)
    {
        if (WrappedObject == null)
        {
            return null;
        }

        if(_cachedProperties.ContainsKey(prop))
        {
            var propVal = _cachedProperties[prop];

            return propVal.GetValue(WrappedObject, null);
        }

        if (WrappedObject is Param.Row row)
        {
            Param.Column pp = row.Columns.FirstOrDefault(cell => cell.Def.InternalName == prop);
            if (pp != null)
            {
                return pp.GetValue(row);
            }
        }
        else if (WrappedObject is MergedParamRow mrow)
        {
            Param.Cell? pp = mrow[prop];
            if (pp != null)
            {
                return pp.Value.Value;
            }
        }

        PropertyInfo p = WrappedObject.GetType().GetProperty(prop, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
        if (p != null)
        {
            if(!_cachedProperties.ContainsKey(prop))
            {
                _cachedProperties.Add(prop, p);
            }

            return p.GetValue(WrappedObject, null);
        }

        return null;
    }

    /// <summary>
    /// Set the value of the passed property string.
    /// </summary>
    public void SetPropertyValue(string prop, object value)
    {
        if (WrappedObject == null)
        {
            return;
        }

        PropertyInfo p = WrappedObject.GetType()
            .GetProperty(prop, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
        if (p != null)
        {
            p.SetValue(WrappedObject, value);
        }
    }

    /// <summary>
    /// Return true if the passed property string has the [RotationRadians] attribute, and therefore uses Radians.
    /// </summary>
    public bool IsRotationPropertyRadians(string prop)
    {
        if (WrappedObject == null)
        {
            return false;
        }

        if (WrappedObject is Param.Row row || WrappedObject is MergedParamRow mrow)
        {
            return false;
        }

        return WrappedObject.GetType().GetProperty(prop).GetCustomAttribute<RotationRadians>() != null;
    }

    /// <summary>
    /// Return true if the passed property string has the [RotationXZY] attribute, and therefore uses XZY rotation order.
    /// </summary>
    public bool IsRotationXZY(string prop)
    {
        if (WrappedObject == null)
        {
            return false;
        }

        if (WrappedObject is Param.Row row || WrappedObject is MergedParamRow mrow)
        {
            return false;
        }

        var propInfo = WrappedObject.GetType().GetProperty(prop);

        if (propInfo != null)
        {
            return propInfo.GetCustomAttribute<RotationXZY>() != null;
        }

        return false;
    }

    /// <summary>
    /// Return the type of the passed property string.
    /// </summary>
    public T GetPropertyValue<T>(string prop)
    {
        if (WrappedObject == null)
        {
            return default;
        }

        if (WrappedObject is Param.Row row)
        {
            Param.Column pp = row.Columns.FirstOrDefault(cell => cell.Def.InternalName == prop);
            if (pp != null)
            {
                return (T)pp.GetValue(row);
            }
        }
        else if (WrappedObject is MergedParamRow mrow)
        {
            Param.Cell? pp = mrow[prop];
            if (pp != null)
            {
                return (T)pp.Value.Value;
            }
        }

        PropertyInfo p = WrappedObject.GetType().GetProperty(prop);
        if (p != null && p.PropertyType == typeof(T))
        {
            return (T)p.GetValue(WrappedObject, null);
        }

        return default;
    }

    /// <summary>
    /// Return the PropertyInfo of the passed property string.
    /// </summary>
    public PropertyInfo GetProperty(string prop)
    {
        if (WrappedObject == null)
        {
            return null;
        }

        if (WrappedObject is Param.Row row)
        {
            Param.Cell? pp = row[prop];
            if (pp != null)
            {
                return pp.GetType().GetProperty("Value",
                    BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            }
        }
        else if (WrappedObject is MergedParamRow mrow)
        {
            Param.Cell? pp = mrow[prop];
            if (pp != null)
            {
                return pp.GetType().GetProperty("Value",
                    BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            }
        }

        PropertyInfo p = WrappedObject.GetType()
            .GetProperty(prop, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
        if (p != null)
        {
            return p;
        }

        return null;
    }

    /// <summary>
    /// Return the PropertiesChangedAction of the passed property string and new value.
    /// </summary>
    public PropChangeAction GetPropertyChangeAction(Entity ent, string prop, object newval)
    {
        if (WrappedObject == null)
        {
            return null;
        }

        if (WrappedObject is Param.Row row)
        {
            Param.Cell? pp = row[prop];
            if (pp != null)
            {
                PropertyInfo pprop = pp.GetType().GetProperty("Value");
                return new PropChangeAction(ent, pprop, pp, newval);
            }
        }

        if (WrappedObject is MergedParamRow mrow)
        {
            Param.Cell? pp = mrow[prop];
            if (pp != null)
            {
                PropertyInfo pprop = pp.GetType().GetProperty("Value");
                return new PropChangeAction(ent, pprop, pp, newval);
            }
        }

        PropertyInfo p = WrappedObject.GetType().GetProperty(prop);
        if (p != null)
        {
            return new PropChangeAction(ent, p, WrappedObject, newval);
        }

        return null;
    }

    // cache for types -> properties that are [MSBReference]
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> s_refPropsCache = new();

    public string[] CollectReferenceNames()
    {
        if (WrappedObject == null) 
            return Array.Empty<string>();
        var type = WrappedObject.GetType();
        var refProps = s_refPropsCache.GetOrAdd(type, t =>
            t.GetProperties(BindingFlags.Instance | BindingFlags.Public)
             .Where(p => p.GetCustomAttribute<MSBReference>() != null)
             .ToArray());

        if (refProps.Length == 0) return Array.Empty<string>();

        var list = new List<string>();
        foreach (var p in refProps)
        {
            var val = p.GetValue(WrappedObject);
            if (val == null) continue;

            if (val is string s)
            {
                if (!string.IsNullOrEmpty(s)) list.Add(s);
            }
            else if (val is IEnumerable<string> se)
            {
                foreach (var ss in se) if (!string.IsNullOrEmpty(ss)) list.Add(ss);
            }
            else if (val is string[] arr)
            {
                foreach (var ss in arr) if (!string.IsNullOrEmpty(ss)) list.Add(ss);
            }
        }

        return list.Count == 0 ? Array.Empty<string>() : list.ToArray();
    }

    /// <summary>
    /// Build reference maps for a set of entities in a single pass.
    /// Groups by Container and resolves names with one name->Entity lookup per container.
    /// </summary>
    public static void BuildReferenceMaps(IEnumerable<Entity> entities)
    {
        if (entities == null) 
            return;

        // Group entities by container
        var containerGroups = new Dictionary<ObjectContainer, List<Entity>>();

        foreach (var entity in entities)
        {
            if (entity == null) 
                continue;

            if (!containerGroups.TryGetValue(entity.Container, out var list))
            {
                list = new List<Entity>();
                containerGroups[entity.Container] = list;
            }
            list.Add(entity);
        }

        foreach (var kvp in containerGroups)
        {
            var list = kvp.Value;

            if (list.Count == 0) 
                continue;

            // Clear existing forward/back references
            foreach (var e in list)
            {
                e.References.Clear();
                e.ReferencingObjects = null;
            }

            // Build name -> entity lookup
            var nameLookup = new Dictionary<string, List<Entity>>(StringComparer.Ordinal);

            foreach (var entity in list)
            {
                if (string.IsNullOrEmpty(entity.Name)) 
                    continue;

                if (!nameLookup.TryGetValue(entity.Name, out var entityList))
                {
                    entityList = new List<Entity>();
                    nameLookup[entity.Name] = entityList;
                }

                entityList.Add(entity);
            }

            // Resolve references for each entity
            foreach (var e in list)
            {
                if (e.WrappedObject == null) 
                    continue;

                var refNames = e.CollectReferenceNames();

                if (refNames == null || refNames.Length == 0) 
                    continue;

                var localRefs = new Dictionary<string, List<Entity>>(StringComparer.Ordinal);

                foreach (var rname in refNames)
                {
                    if (string.IsNullOrEmpty(rname)) 
                        continue;

                    if (!nameLookup.TryGetValue(rname, out var targets)) continue;

                    foreach (var tgt in targets)
                    {
                        if (tgt == e) 
                            continue;

                        if (!localRefs.TryGetValue(rname, out var lst))
                        {
                            lst = new List<Entity>();
                            localRefs[rname] = lst;
                        }

                        lst.Add(tgt);

                        if (tgt.ReferencingObjects == null)
                            tgt.ReferencingObjects = new HashSet<Entity>();

                        tgt.ReferencingObjects.Add(e);
                    }
                }

                foreach (var kv in localRefs)
                {
                    var refArray = new object[kv.Value.Count];
                    for (int m = 0; m < kv.Value.Count; m++)
                    {
                        refArray[m] = kv.Value[m];
                    }
                    e.References[kv.Key] = refArray;
                }
            }
        }
    }

    /// <summary>
    /// Build the reference map for this entity.
    /// </summary>
    public virtual void BuildReferenceMap()
    {
        if (WrappedObject == null || WrappedObject is Param.Row || WrappedObject is MergedParamRow)
            return;

        if (Container != null)
        {
            BuildReferenceMaps(Container.Objects);
        }
        else
        {
            BuildReferenceMaps(new[] { this });
        }
    }

    /// <summary>
    /// Return the referencing objects for this entity.
    /// </summary>
    public IReadOnlyCollection<Entity> GetReferencingObjects()
    {
        if (Container == null)
        {
            return new List<Entity>();
        }

        if (ReferencingObjects != null)
        {
            return ReferencingObjects;
        }

        ReferencingObjects = new HashSet<Entity>();
        foreach (Entity m in Container.Objects)
        {
            if (m.References != null)
            {
                foreach (KeyValuePair<string, object[]> n in m.References)
                {
                    foreach (var o in n.Value)
                    {
                        if (o == this)
                        {
                            ReferencingObjects.Add(m);
                        }
                    }
                }
            }
        }

        return ReferencingObjects;
    }

    /// <summary>
    /// Invalidate the referencing objects for this entity.
    /// </summary>
    public void InvalidateReferencingObjectsCache()
    {
        References.Clear();
        ReferencingObjects = null;
    }

    /// <summary>
    /// The local transform this object takes when the gizmo, started at <paramref name="original"/>, is dragged to
    /// <paramref name="current"/>. Entities whose transforms nest can override this to work it out exactly.
    /// </summary>
    public virtual Transform ProjectGizmoDelta(Transform original, Transform current)
    {
        Transform objt = GetLocalTransform();
        Transform rootT = GetRootTransform();

        Quaternion deltaRot = current.Rotation * Quaternion.Inverse(original.Rotation);

        Vector3 deltaPos = Vector3.Transform(
            current.Position - original.Position,
            Quaternion.Inverse(rootT.Rotation));

        objt.Rotation = deltaRot * objt.Rotation;

        // TODO: fix rotation gizmo being wrong due to root object transform node rotation
        Vector3 rotateCenterOffset = Vector3.Transform(rootT.Position, rootT.Rotation);

        Vector3 posdif = objt.Position - original.Position + rotateCenterOffset;

        posdif = Vector3.Transform(
            Vector3.Transform(posdif, Quaternion.Conjugate(original.Rotation)),
            current.Rotation);

        objt.Position = original.Position + posdif;
        objt.Position += deltaPos - rotateCenterOffset;

        Vector3 deltaScale = current.Scale / original.Scale;
        objt.Scale *= deltaScale;

        return objt;
    }

    /// <summary>
    /// Get root object's transform.
    /// </summary>
    public virtual Transform GetRootTransform()
    {
        var t = Transform.Default;
        Entity parent = Parent;
        while (parent != null)
        {
            t += parent.GetLocalTransform();
            parent = parent.Parent;
        }

        return t;
    }

    /// <summary>
    /// Get local transform and offset it by Root Object (Transform Node).
    /// </summary>
    public virtual Transform GetRootLocalTransform()
    {
        Transform t = GetLocalTransform();
        if (this != Container.RootObject)
        {
            Transform root = GetRootTransform();
            t.Rotation *= root.Rotation;
            t.Position = Vector3.Transform(t.Position, root.Rotation);
            t.Position += root.Position;
        }

        return t;
    }

    /// <summary>
    /// Get local transform for this object.
    /// </summary>
    public virtual Transform GetLocalTransform()
    {
        var t = Transform.Default;

        if (WrappedObject is FLVER.Dummy)
        {
            var pos = GetPropertyValue("Position");
            if (pos != null)
            {
                t.Position = (Vector3)pos;
            }

            var forward = GetPropertyValue("Forward");
            var upward = GetPropertyValue("Upward");
            if (forward != null && upward != null)
            {
                t.Rotation = MathUtils.LookRotation((Vector3)forward, (Vector3)upward);
            }
        }
        else if (WrappedObject is FLVER.Node)
        {
            var pos = GetPropertyValue("Translation");
            if (pos != null)
            {
                t.Position = (Vector3)pos;
            }

            var rot = GetPropertyValue("Rotation");
            if (rot != null)
            {
                var r = (Vector3)rot;

                t.EulerRotationXZY = new Vector3(r.X, r.Y, r.Z);
            }

            var scale = GetPropertyValue("Scale");
            if (scale != null)
            {
                t.Scale = (Vector3)scale;
            }
        }
        else
        {
            var pos = GetPropertyValue("Position");
            if (pos != null)
            {
                t.Position = (Vector3)pos;
            }
            else
            {
                var px = GetPropertyValue("PositionX");
                var py = GetPropertyValue("PositionY");
                var pz = GetPropertyValue("PositionZ");
                if (px != null)
                {
                    t.Position.X = (float)px;
                }

                if (py != null)
                {
                    t.Position.Y = (float)py;
                }

                if (pz != null)
                {
                    t.Position.Z = (float)pz;
                }
            }

            var rot = GetPropertyValue("Rotation");
            if (rot != null)
            {
                var r = (Vector3)rot;

                if (IsRotationPropertyRadians("Rotation"))
                {
                    if (IsRotationXZY("Rotation"))
                    {
                        t.EulerRotationXZY = new Vector3(r.X, r.Y, r.Z);
                    }
                    else
                    {
                        t.EulerRotation = new Vector3(r.X, r.Y, r.Z);
                    }
                }
                else
                {
                    if (IsRotationXZY("Rotation"))
                    {
                        t.EulerRotationXZY = new Vector3(Utils.DegToRadians(r.X), Utils.DegToRadians(r.Y),
                            Utils.DegToRadians(r.Z));
                    }
                    else
                    {
                        t.EulerRotation = new Vector3(Utils.DegToRadians(r.X), Utils.DegToRadians(r.Y),
                            Utils.DegToRadians(r.Z));
                    }
                }
            }
            else
            {
                var rx = GetPropertyValue("RotationX");
                var ry = GetPropertyValue("RotationY");
                var rz = GetPropertyValue("RotationZ");
                if (rx == null && ry == null && rz == null)
                {
                    var forwardN = (Vector3?)GetPropertyValue("Forward");
                    var upwardN = (Vector3?)GetPropertyValue("Upward");
                    if (forwardN == null)
                    {
                        t.EulerRotation = Vector3.Zero;
                    }
                    else
                    {
                        var look = Vector3.Normalize(forwardN.Value);
                        var up = Vector3.Normalize(upwardN ?? Vector3.UnitZ);
                        var right = Vector3.Normalize(Vector3.Cross(look, up));

                        t.EulerRotationXZY = EulerUtils.MatrixToEulerXZY(new(
                            look.X, look.Y, look.Z, 1f,
                            up.X, up.Y, up.Z, 1f,
                            right.X, right.Y, right.Z, 1f,
                            1f, 1f, 1f, 1f
                        ));
                    }
                }
                // AIP for ER
                else if (rx == null && ry != null)
                {
                    t.EulerRotation = new Vector3(0, Utils.DegToRadians((float)ry), 0);
                }
                else
                {
                    Vector3 r = Vector3.Zero;
                    if (rx != null)
                    {
                        r.X = (float)rx;
                    }

                    if (ry != null)
                    {
                        r.Y = (float)ry +
                              180.0f; // According to Vawser, DS2 enemies are flipped 180 relative to map rotations
                    }

                    if (rz != null)
                    {
                        r.Z = (float)rz;
                    }

                    t.EulerRotation = new Vector3(Utils.DegToRadians(r.X), Utils.DegToRadians(r.Y),
                        Utils.DegToRadians(r.Z));
                }
            }

            var scale = GetPropertyValue("Scale");
            if (scale != null)
            {
                t.Scale = (Vector3)scale;
            }
        }

        return t;
    }

    /// <summary>
    /// Get world matrix for this object.
    /// </summary>
    public virtual Matrix4x4 GetWorldMatrix()
    {
        Matrix4x4 t = UseTempTransform ? TempTransform.WorldMatrix : GetLocalTransform().WorldMatrix;
        Entity p = Parent;
        while (p != null)
        {
            if (p.HasTransform)
            {
                t *= p.UseTempTransform ? p.TempTransform.WorldMatrix : p.GetLocalTransform().WorldMatrix;
            }

            p = p.Parent;
        }

        return t;
    }

    public BoundingBox GetBounds()
    {
        if (_renderSceneMesh != null)
        {
            return _renderSceneMesh.GetBounds();
        }

        return new BoundingBox();
    }

    /// <summary>
    /// Set temporary transform for this object.
    /// </summary>
    public void SetTemporaryTransform(Transform t)
    {
        TempTransform = t;
        UseTempTransform = true;

        UpdateRenderModel();
    }

    /// <summary>
    /// Clear temporary transform for this object.
    /// </summary>
    public void ClearTemporaryTransform(bool updaterender = true)
    {
        UseTempTransform = false;
        if (updaterender)
        {
            UpdateRenderModel();
        }
    }

    /// <summary>
    /// Get action for updating the Transform of this object.
    /// </summary>
    public virtual ViewportAction GetUpdateTransformAction(Transform newt, bool includeScale = false)
    {
        // Is param, e.g. DS2 enemy
        if (WrappedObject is Param.Row || WrappedObject is MergedParamRow)
        {
            List<ViewportAction> actions = new();
            var roty = newt.EulerRotation.Y * Utils.Rad2Deg - 180.0f;
            actions.Add(GetPropertyChangeAction(this, "PositionX", newt.Position.X));
            actions.Add(GetPropertyChangeAction(this, "PositionY", newt.Position.Y));
            actions.Add(GetPropertyChangeAction(this, "PositionZ", newt.Position.Z));
            actions.Add(GetPropertyChangeAction(this, "RotationX", newt.EulerRotation.X * Utils.Rad2Deg));
            actions.Add(GetPropertyChangeAction(this, "RotationY", roty));
            actions.Add(GetPropertyChangeAction(this, "RotationZ", newt.EulerRotation.Z * Utils.Rad2Deg));
            ViewportCompoundAction act = new(actions);
            act.SetPostExecutionAction(undo =>
            {
                UpdateRenderModel();
            });
            return act;
        }
        else
        {
            PropChangeAction act = new(this, WrappedObject);

            // Position
            PropertyInfo prop = WrappedObject.GetType().GetProperty("Position");

            if (prop != null)
                act.AddPropertyChange(prop, newt.Position);

            // Rotation
            prop = WrappedObject.GetType().GetProperty("Rotation");
            if (prop != null)
            {
                if (IsRotationPropertyRadians("Rotation"))
                {
                    if (IsRotationXZY("Rotation"))
                    {
                        act.AddPropertyChange(prop, newt.EulerRotationXZY);
                    }
                    else
                    {
                        act.AddPropertyChange(prop, newt.EulerRotation);
                    }
                }
                else
                {
                    if (IsRotationXZY("Rotation"))
                    {
                        act.AddPropertyChange(prop, newt.EulerRotationXZY * Utils.Rad2Deg);
                    }
                    else
                    {
                        act.AddPropertyChange(prop, newt.EulerRotation * Utils.Rad2Deg);
                    }
                }
            }

            // Scale
            if (includeScale)
            {
                PropertyInfo scaleProp = WrappedObject.GetType().GetProperty("Scale");

                if (scaleProp != null)
                    act.AddPropertyChange(scaleProp, newt.Scale);
            }

            act.SetPostExecutionAction(undo =>
            {
                UpdateRenderModel();
            });

            return act;
        }
    }

    public ViewportAction ApplySavedPosition()
    {
        PropChangeAction act = new(this, WrappedObject);
        PropertyInfo prop = WrappedObject.GetType().GetProperty("Position");
        act.AddPropertyChange(prop, CFG.Current.MapEditor.SavedPosition);

        act.SetPostExecutionAction(undo =>
        {
            UpdateRenderModel();
        });
        return act;
    }
    public ViewportAction ApplySavedRotation()
    {
        PropChangeAction act = new(this, WrappedObject);
        PropertyInfo prop = WrappedObject.GetType().GetProperty("Rotation");
        act.AddPropertyChange(prop, CFG.Current.MapEditor.SavedRotation);

        act.SetPostExecutionAction(undo =>
        {
            UpdateRenderModel();
        });
        return act;
    }

    public ViewportAction ApplySavedScale()
    {
        PropChangeAction act = new(this, WrappedObject);
        PropertyInfo prop = WrappedObject.GetType().GetProperty("Scale");
        act.AddPropertyChange(prop, CFG.Current.MapEditor.SavedScale);

        act.SetPostExecutionAction(undo =>
        {
            UpdateRenderModel();
        });
        return act;
    }

    /// <summary>
    /// Get action for changing a string propety value for this object.
    /// </summary>
    public ViewportAction ChangeObjectProperty(string propTarget, string propValue)
    {
        var actions = new List<ViewportAction>();
        actions.Add(GetPropertyChangeAction(this, propTarget, propValue));
        var act = new ViewportCompoundAction(actions);
        act.SetPostExecutionAction((undo) =>
        {
            // ModelName changes are already handled by PropChangeAction (MsbEntity.RefreshModel)
            if (propTarget != "ModelName" && this is MsbEntity msbEnt)
            {
                msbEnt.AssignDrawable();
            }
            UpdateRenderModel();
        });
        return act;
    }

    /// <summary>
    /// The draw groups the viewport tests: DrawGroups itself, or the groups as the game's loader would leave them when
    /// the Display Groups tool previews a loader mode.
    /// </summary>
    [XmlIgnore] public uint[] RenderDrawGroups { get; private set; }

    /// <summary>
    /// The map object whose group arrays DrawGroups and DisplayGroups are: this one, or the collision they're
    /// inherited from through CollisionName.
    /// </summary>
    [XmlIgnore] public Entity RenderGroupOwner { get; private set; }

    /// <summary>
    /// The display groups matching RenderDrawGroups.
    /// </summary>
    [XmlIgnore] public uint[] RenderDisplayGroups { get; private set; }

    /// <summary>
    /// Whether no groups in RenderDrawGroups means never drawn (the loader previews where the game doesn't turn zero
    /// groups into all groups) rather than always drawn.
    /// </summary>
    [XmlIgnore] public bool RenderZeroGroupsHidden { get; private set; }

    /// <summary>
    /// Whether this is a character placement (Player, Enemy, Dummy Enemy): drawn by the draw mask of a collision view
    /// where map pieces and objects use a wider one (DS1R, `Draw Groups (DS1R, DS3) Analysis` §4.11).
    /// </summary>
    [XmlIgnore] public bool IsCharacterPart => WrappedObject != null
        && (EntityHelper.IsPartPlayer(this) || EntityHelper.IsPartEnemy(this) || EntityHelper.IsPartDummyEnemy(this));

    /// <summary>
    /// Re-resolves the render groups and hands them to the meshes, without the rest of UpdateRenderModel.
    /// </summary>
    public void RefreshRenderGroups()
    {
        if (Owner is MapUniverse && HasRenderGroups)
        {
            // Resolve first: ApplyMeshState skips entities it doesn't draw, but the tool still reads their groups
            UpdateDispDrawGroups();
            ApplyMeshState();
        }
    }

    /// <summary>
    /// Updates entity's render groups (DrawGroups/DispGroups), then the groups the viewport tests.
    /// </summary>
    private void UpdateDispDrawGroups()
    {
        ResolveStoredGroups();

        RenderDrawGroups = DrawGroups;
        RenderDisplayGroups = DisplayGroups;
        RenderZeroGroupsHidden = false;

        if (DrawGroups != null && Owner is MapUniverse universe && universe.View?.DisplayGroupTool != null)
        {
            var (draw, display) = universe.View.DisplayGroupTool.ResolveRenderGroups(this);
            RenderDrawGroups = draw ?? DrawGroups;
            RenderDisplayGroups = display ?? DisplayGroups;
            RenderZeroGroupsHidden = universe.View.DisplayGroupTool.ZeroGroupsHidden(this);
        }

        // DS1R / DS3: a collision with zero groups loads as group 0 (outside some hit filters); a character on it
        // takes that (`Draw Groups (DS1R, DS3) Analysis` §4.1, §4.7)
        var groupOwner = (RenderGroupOwner ?? this).WrappedObject;
        RenderDrawGroups = StudioCore.Editors.MapEditor.DisplayGroupFields.CollisionZeroRule(groupOwner, RenderDrawGroups);
        RenderDisplayGroups = StudioCore.Editors.MapEditor.DisplayGroupFields.CollisionZeroRule(groupOwner, RenderDisplayGroups);
    }

    /// <summary>
    /// Finds the entity's stored render groups (DrawGroups/DispGroups). Uses CollisionName references if possible.
    /// </summary>
    private void ResolveStoredGroups()
    {
        RenderGroupRefName = "";
        RenderGroupOwner = this;

        var myDrawProp = PropFinderUtil.FindProperty("DrawGroups", WrappedObject);
        if (myDrawProp == null)
        {
            HasRenderGroups = false;
            return;
        }

        // DisplayGroups first: in SDT/ER/NR/DB_NT, "DispGroups" also names the unrelated DisplayGroupStruct array,
        // which FindProperty would reach through the nested structs before the real display groups.
        var myDispProp = PropFinderUtil.FindProperty("DisplayGroups", WrappedObject);
        myDispProp ??= PropFinderUtil.FindProperty("DispGroups", WrappedObject);

        var myColMaskProp = PropFinderUtil.FindProperty("CollisionMask", WrappedObject);

        PropertyInfo myCollisionNameProp = PropFinderUtil.FindProperty("CollisionName", WrappedObject);
        myCollisionNameProp ??= PropFinderUtil.FindProperty("CollisionPartName", WrappedObject);

        // A connect collision's own groups are those of the map(s) it names, not its collision's (DS1R / DS3 have no
        // NoRenderGroupInheritence on it: `Draw Groups (DS1R, DS3) Analysis` §5 C4)
        if (myDrawProp != null && myCollisionNameProp != null
            && myCollisionNameProp.GetCustomAttribute<NoRenderGroupInheritence>() == null
            && !EntityHelper.IsPartConnectCollision(this))
        {
            // Found DrawGroups and CollisionName
            string collisionNameValue = (string)PropFinderUtil.FindPropertyValue(myCollisionNameProp, WrappedObject);

            if (collisionNameValue != null && collisionNameValue != "")
            {
                // CollisionName field is not empty
                RenderGroupRefName = collisionNameValue;

                if (Container != null)
                {
                    Entity colNameEnt = Container.GetObjectByName(collisionNameValue); // Get entity referenced by CollisionName
                    if (colNameEnt != null)
                    {
                        RenderGroupOwner = colNameEnt;

                        // The collision's groups by role: in ER's layout a character is drawn in the DisplayGroups
                        // of the collision it stands on, whatever its own arrays (Draw Groups (ER) Analysis §3.4)
                        var colNamePropColMask = PropFinderUtil.FindProperty("CollisionMask", colNameEnt.WrappedObject);

                        (DrawGroups, DisplayGroups) = StudioCore.Editors.MapEditor.DisplayGroupFields.GroupArrays(
                            colNameEnt.WrappedObject, EntityHelper.IsPartCollision(colNameEnt.WrappedObject));

                        if (colNamePropColMask != null)
                        {
                            CollisionMasks = (uint[])PropFinderUtil.FindPropertyValue(colNamePropColMask, colNameEnt.WrappedObject);
                        }

                        return;
                    }

                    if (Owner is MapUniverse)
                    {
                        var universe = (MapUniverse)Owner;

                        if (universe.HasProcessedMapLoad)
                        {
                            if (collisionNameValue != "")
                            {
                                // CollisionName referenced doesn't exist
                                Smithbox.Log(this,
                                    $"{Container?.Name}: {Name} references to CollisionName {collisionNameValue} which doesn't exist",
                                    LogLevel.Warning);
                            }
                        }
                    }
                }
            }
        }

        if (myDrawProp != null)
        {
            // Found Drawgroups, but no CollisionName reference
            DrawGroups = (uint[])PropFinderUtil.FindPropertyValue(myDrawProp, WrappedObject);
            DisplayGroups = (uint[])PropFinderUtil.FindPropertyValue(myDispProp, WrappedObject);

            // ER layout: a part is drawn in its DisplayGroups; a collision shows its DisplayGroupStruct groups (or its
            // DisplayGroups when that is empty) while the player stands on it. DrawGroups only keeps characters active.
            if (DisplayGroups != null && StudioCore.Editors.MapEditor.DisplayGroupFields.GroupsInDisplayArray(WrappedObject))
            {
                (DrawGroups, DisplayGroups) = StudioCore.Editors.MapEditor.DisplayGroupFields.GroupArrays(
                    WrappedObject, EntityHelper.IsPartCollision(WrappedObject));
            }

            if (myColMaskProp != null)
            {
                CollisionMasks = (uint[])PropFinderUtil.FindPropertyValue(myColMaskProp, WrappedObject);
            }

            return;
        }
        HasRenderGroups = false;
    }

    /// <summary>
    /// Dipose of this entity.
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        InvalidateReferencingObjectsCache();
        if (!disposedValue)
        {
            if (disposing)
            {
                if (RenderSceneMesh != null)
                {
                    RenderSceneMesh.Dispose();
                    _renderSceneMesh = null;
                }

                if (CollisionSceneMesh != null)
                {
                    CollisionSceneMesh.Dispose();
                    _collisionSceneMesh = null;
                }

                if (CollisionLayerMeshes != null)
                {
                    CollisionLayerMeshes = null;
                }

                if (SelectionFillMesh != null)
                {
                    SelectionFillMesh.Dispose();
                    _selectionFillMesh = null;
                }

                if (SelectionWireMesh != null)
                {
                    SelectionWireMesh.Dispose();
                    _selectionWireMesh = null;
                }

                if (GrassSceneMeshes != null)
                {
                    GrassSceneMeshes = null;
                }

                if (EdgePointMeshes != null)
                {
                    EdgePointMeshes = null;
                }

                if (WallMeshes != null)
                {
                    WallMeshes = null;
                }

                if (PrefabMemberMeshes != null)
                {
                    PrefabMemberMeshes = null;
                }

                if (PrefabMemberCollisionMeshes != null)
                {
                    PrefabMemberCollisionMeshes = null;
                }
            }

            disposedValue = true;
        }
    }

    public bool IsFreeformEntity = false;

    public virtual void UpdateRenderModel()
    {
        if (Smithbox.Instance.CurrentBackend is RenderingBackend.OpenGL)
            return;

        if (!IsFreeformEntity)
        {
            if (!CFG.Current.Viewport.Viewport_Enable_Rendering || !HasTransform)
                return;
        }

        ApplyMeshState();

        foreach (Entity c in Children)
        {
            if (c.HasTransform)
            {
                c.UpdateRenderModel();
            }
        }
    }

    private void ApplyMeshState()
    {
        if (Smithbox.Instance.CurrentBackend is RenderingBackend.OpenGL)
            return;

        if (!IsFreeformEntity)
        {
            if (!CFG.Current.Viewport.Viewport_Enable_Rendering || !HasTransform)
                return;
        }

        if (_renderSceneMesh == null && _collisionSceneMesh == null)
            return;

        Matrix4x4 t = UseTempTransform ? TempTransform.WorldMatrix : GetLocalTransform().WorldMatrix;
        Entity p = Parent;
        while (p != null)
        {
            t = t * (p.UseTempTransform ? p.TempTransform.WorldMatrix : p.GetLocalTransform().WorldMatrix);
            p = p.Parent;
        }

        var useRenderGroups = Owner is MapUniverse && HasRenderGroups;

        if (useRenderGroups)
        {
            UpdateDispDrawGroups();
        }

        ApplyProxyState(_renderSceneMesh, t, useRenderGroups, IsRenderMeshVisible);
        ApplyProxyState(_collisionSceneMesh, t, useRenderGroups);
        ApplyProxyState(_selectionFillMesh, t, useRenderGroups, IsFillVisible);
        ApplyProxyState(_selectionWireMesh, t, useRenderGroups, IsWireVisible);

        if (_collisionLayerMeshes != null)
        {
            foreach (RenderableProxy mesh in _collisionLayerMeshes)
            {
                ApplyProxyState(mesh, t, useRenderGroups);
            }
        }

        if (_grassSceneMeshes != null)
        {
            foreach (RenderableProxy mesh in _grassSceneMeshes)
            {
                ApplyProxyState(mesh, t, useRenderGroups);
            }
        }

        if (_edgePointMeshes != null)
        {
            foreach (EdgePointMesh entry in _edgePointMeshes)
            {
                ApplyProxyState(entry.Mesh, entry.LocalTransform * t, useRenderGroups);
            }
        }

        if (_wallMeshes != null)
        {
            foreach (WallMesh entry in _wallMeshes)
            {
                ApplyProxyState(entry.Mesh, t, useRenderGroups);
            }
        }

        foreach (PrefabMemberMesh entry in AllPrefabMemberMeshes())
        {
            ApplyProxyState(entry.Mesh, entry.LocalTransform * t, useRenderGroups);
        }
    }

    private void ApplyProxyState(RenderableProxy proxy, Matrix4x4 world, bool useRenderGroups)
    {
        ApplyProxyState(proxy, world, useRenderGroups, IsShown);
    }

    private void ApplyProxyState(RenderableProxy proxy, Matrix4x4 world, bool useRenderGroups, bool visible)
    {
        if (proxy == null)
            return;

        proxy.World = world;
        proxy.Visible = visible;
        proxy.RenderFocusGhost = IsFocusGhosted;

        if (useRenderGroups)
        {
            proxy.DrawGroups.AlwaysVisible = false;
            proxy.DrawGroups.RenderGroups = RenderDrawGroups ?? DrawGroups;
            proxy.DrawGroups.ZeroGroupsHidden = RenderZeroGroupsHidden;
            proxy.DrawGroups.Scope = Container;
            proxy.DrawGroups.IsCharacter = IsCharacterPart;
        }
    }


    /// <summary>
    /// Destructor
    /// </summary>
    ~Entity()
    {
        Dispose(false);
    }
}
