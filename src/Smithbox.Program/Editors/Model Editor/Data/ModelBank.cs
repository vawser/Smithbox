using Andre.IO.VFS;
using Havok.Shared;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;
using StudioCore.Editors.MapEditor;

namespace StudioCore.Editors.ModelEditor;

/// <summary>
/// A map piece part that places the map piece in the map, paired with the collision part whose EDGE file the map
/// piece shows. <see cref="CollisionToModel"/> carries a point of the EDGE file (collision space) into the map
/// piece's model space: collision part world × map piece part world⁻¹.
/// </summary>
public record EdgePlacement(string MapPiecePartName, string CollisionPartName, Matrix4x4 CollisionToModel);

public class ModelBank : IDisposable
{
    public ProjectEntry Project;

    public VirtualFileSystem TargetFS = EmptyVirtualFileSystem.Instance;

    public string Name;

    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> Models = new();

    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> MapPieces = new();
    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> Characters = new();
    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> Assets = new();
    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> Parts = new();
    public Dictionary<FileDictionaryEntry, ModelContainerWrapper> Collisions = new();

    public ModelBank(string name, ProjectEntry project, VirtualFileSystem targetFs)
    {
        Project = project;
        Name = name;
        TargetFS = targetFs;
    }

    public async Task<bool> Setup()
    {
        await Task.Yield();

        // Map Pieces
        foreach (var entry in Project.Locator.MapPieceFiles.Entries)
        {
            var newEntry = new ModelContainerWrapper(Project, entry, TargetFS);
            newEntry.DeriveMapID();

            if(!MapPieces.ContainsKey(entry))
                MapPieces.Add(entry, newEntry);

            if (!Models.ContainsKey(entry))
                Models.Add(entry, newEntry);
        }

        // Characters
        foreach (var entry in Project.Locator.ChrFiles.Entries)
        {
            var newEntry = new ModelContainerWrapper(Project, entry, TargetFS);

            if (!Characters.ContainsKey(entry))
                Characters.Add(entry, newEntry);

            if (!Models.ContainsKey(entry))
                Models.Add(entry, newEntry);
        }

        // Assets
        foreach (var entry in Project.Locator.AssetFiles.Entries)
        {
            var newEntry = new ModelContainerWrapper(Project, entry, TargetFS);

            if (!Assets.ContainsKey(entry))
                Assets.Add(entry, newEntry);

            if (!Models.ContainsKey(entry))
                Models.Add(entry, newEntry);
        }

        // Parts
        foreach (var entry in Project.Locator.PartFiles.Entries)
        {
            var newEntry = new ModelContainerWrapper(Project, entry, TargetFS);

            if (!Parts.ContainsKey(entry))
                Parts.Add(entry, newEntry);

            if (!Models.ContainsKey(entry))
                Models.Add(entry, newEntry);
        }

        // Collisions
        foreach (var entry in Project.Locator.CollisionFiles.Entries)
        {
            var newEntry = new ModelContainerWrapper(Project, entry, TargetFS);

            // Collisions are found through their map, as map pieces are
            newEntry.DeriveMapID();

            if (!Collisions.ContainsKey(entry))
                Collisions.Add(entry, newEntry);

            if (!Models.ContainsKey(entry))
                Models.Add(entry, newEntry);
        }

        return true;
    }

    /// <summary>
    /// An asset file added to <c>Locator.AssetFiles</c> after <see cref="Setup" /> (Make Variant). The Model Editor
    /// lists the locator's entries but loads through this bank, so without a wrapper the new file is listed and can't
    /// be loaded. Main thread.
    /// </summary>
    public void AddAsset(FileDictionaryEntry entry) => AddLate(entry, Assets, false);

    /// <summary>A character file added to <c>Locator.ChrFiles</c> after <see cref="Setup" /> (Scale Character as a new ID).</summary>
    public void AddCharacter(FileDictionaryEntry entry) => AddLate(entry, Characters, false);

    /// <summary>A map piece file added to <c>Locator.MapPieceFiles</c> after <see cref="Setup" /> (Map Piece Port).</summary>
    public void AddMapPiece(FileDictionaryEntry entry) => AddLate(entry, MapPieces, true);

    private void AddLate(FileDictionaryEntry entry, Dictionary<FileDictionaryEntry, ModelContainerWrapper> list, bool deriveMapId)
    {
        if (entry == null || Models.ContainsKey(entry))
            return;

        var wrapper = new ModelContainerWrapper(Project, entry, TargetFS);

        if (deriveMapId)
            wrapper.DeriveMapID();

        list.TryAdd(entry, wrapper);
        Models.TryAdd(entry, wrapper);
    }

    /// <summary>Compresses and writes the saved binders in the background (a large ER character takes 8 seconds)</summary>
    public BackgroundSave Saves { get; } = new();

    /// <summary>
    /// Save all models that have been modified
    /// </summary>
    public void SaveAllModels(bool wait = false)
    {
        // A model that is being written counts as modified until it is done
        Saves.Finish();

        SaveModels(Models.Values.SelectMany(c => c.Models).Where(m => m.IsDirty).ToList(), wait);
    }

    /// <summary>
    /// Save the models that have been modified, or all of them if unmodified saves are allowed. The binders are written
    /// in the background, each once, whichever of its models are saved; one that fails is logged and stays unsaved.
    /// </summary>
    public void SaveModels(IReadOnlyList<ModelWrapper> models, bool wait = false)
    {
        // Before reading the project's binders again
        Saves.Finish();

        Saves.Start(models
            .Where(m => m.CanSave())
            .GroupBy(m => m.Parent)
            .Select(g => g.Key.PrepareSave(g.ToList(), Saves))
            .Where(j => j != null)
            .ToList());

        if (wait)
            Saves.Finish();
    }

    #region Dispose
    public void Dispose()
    {
        Models.Clear();
        MapPieces.Clear();
        Characters.Clear();
        Assets.Clear();
        Parts.Clear();
        Collisions.Clear();

        Models = null;
        MapPieces = null;
        Characters = null;
        Assets = null;
        Parts = null;
        Collisions = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}

public class ModelContainerWrapper
{
    public ProjectEntry Project;
    public VirtualFileSystem TargetFS;

    public string MapID { get; set; }

    public string Name { get; set; }
    public string Path { get; set; }

    public List<ModelWrapper> Models { get; set; }

    public ModelContainerWrapper(ProjectEntry project, FileDictionaryEntry dictEntry, VirtualFileSystem targetFS)
    {
        Project = project;
        TargetFS = targetFS;
        Name = dictEntry.Filename;
        Path = dictEntry.Path;

        Models = new();
    }

    /// <summary>
    /// Used to store the map ID for map pieces and collision wrappers
    /// </summary>
    public void DeriveMapID()
    {
        var parts = Path.Split("/");

        if (Project.Descriptor.ProjectType is ProjectType.ER 
            or ProjectType.AC6 
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            // '/map/m30/m30_00_00_00/...' splits into "", "map", "m30", "m30_00_00_00", ...
            if (parts.Length > 3)
            {
                MapID = parts[3];
            }
        }
        else if (Project.Descriptor.ProjectType is ProjectType.DS2
            or ProjectType.DS2S)
        {
            // DS2 keeps the map pieces of a map in one container named after the map
            if (parts.Length > 3)
            {
                MapID = FilePathUtils.GetPureFilename(parts[3]);
            }
        }
        else
        {
            // '/map/m30_00_00_00/...' splits into "", "map", "m30_00_00_00", ...
            if (parts.Length > 2)
            {
                MapID = parts[2];
            }
        }
    }

    public void PopulateModelList()
    {
        // Keep the wrappers that are loaded or have unsaved changes, so their state is not lost
        var existingModels = new Dictionary<string, ModelWrapper>();

        foreach (var model in Models)
        {
            // Parked models keep their objects and history too
            if (model.IsDirty || model.Container != null || model.Parked != null)
            {
                existingModels.TryAdd(model.Name, model);
            }
        }

        Models.Clear();

        var binderType = ModelEditorUtils.GetContainerTypeFromRelativePath(Project, Path);

        if (binderType is ResourceContainerType.None)
        {
            Models.Add(GetModelWrapper(existingModels, Name));
            return;
        }

        try
        {
            using var binder = ReadContainer();

            if (binder == null)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Find_Binder", Path));
                return;
            }

            foreach (var file in binder.Files)
            {
                var filename = FilePathUtils.GetPureFilename(file.Name);
                var filepath = file.Name.ToLower();

                if (filepath.Contains(".flver") || filepath.Contains(".flv"))
                {
                    Models.Add(GetModelWrapper(existingModels, filename));
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Binder_File", Path), e);
        }
    }

    private ModelWrapper GetModelWrapper(Dictionary<string, ModelWrapper> existingModels, string name)
    {
        if (existingModels.TryGetValue(name, out var existingModel))
            return existingModel;

        return new ModelWrapper(this, name);
    }

    /// <summary>
    /// Whether any of the models within this container have been modified
    /// </summary>
    public bool IsDirty()
    {
        return Models.Any(e => e.IsDirty);
    }

    /// <summary>
    /// DES, DS1 and DS1R use the version 3 binder formats
    /// </summary>
    private bool UsesBinder3()
    {
        return Project.Descriptor.ProjectType is ProjectType.DES or ProjectType.DS1 or ProjectType.DS1R;
    }

    /// <summary>
    /// BXF containers are split into a header (BHD) and data (BDT) file
    /// </summary>
    private string GetBdtPath()
    {
        return Path.Replace("bhd", "bdt");
    }

    /// <summary>
    /// Read the container as a BND, or as a BXF if it is split into a header and data file.
    /// Returns null if the container could not be found or is not a binder.
    /// </summary>
    public IBinder ReadContainer() => ReadContainer(TargetFS);

    /// <summary>
    /// Read the container from the given file system (the vanilla one, for Vanilla Compare)
    /// </summary>
    public IBinder ReadContainer(VirtualFileSystem TargetFS)
    {
        var binderType = ModelEditorUtils.GetContainerTypeFromRelativePath(Project, Path);

        if (binderType is ResourceContainerType.BND)
        {
            if (!TargetFS.FileExists(Path))
                return null;

            var binderData = TargetFS.ReadFile(Path);

            if (binderData == null)
                return null;

            if (UsesBinder3())
            {
                return BND3.Read(binderData.Value);
            }

            return BND4.Read(binderData.Value);
        }

        if (binderType is ResourceContainerType.BXF)
        {
            var bdtPath = GetBdtPath();

            if (!TargetFS.FileExists(Path) || !TargetFS.FileExists(bdtPath))
                return null;

            var bhdData = TargetFS.ReadFile(Path);
            var bdtData = TargetFS.ReadFile(bdtPath);

            if (bhdData == null || bdtData == null || bhdData.Value.Length == 0 || bdtData.Value.Length == 0)
                return null;

            if (UsesBinder3())
            {
                return BXF3.Read(bhdData.Value, bdtData.Value);
            }

            return BXF4.Read(bhdData.Value, bdtData.Value);
        }

        return null;
    }

    // The background save that is writing this container, if any
    private BackgroundSave ActiveSave;

    /// <summary>Waits for the container to be written, if a save is doing so</summary>
    public void FinishSave() => ActiveSave?.Finish();

    /// <summary>
    /// The container with these models as they are now, to write to the project; null, with the reason logged, if it
    /// can't be.
    /// </summary>
    public SaveJob PrepareSave(IReadOnlyList<ModelWrapper> models, BackgroundSave saves)
    {
        var save = new ModelSave();

        if (ModelEditorUtils.GetContainerTypeFromRelativePath(Project, Path) is ResourceContainerType.None)
        {
            foreach (var model in models)
                model.PrepareDirect(save);

            save.Paths.Add(Path);
        }
        else if (!PrepareContainer(models, save))
        {
            return null;
        }

        foreach (var (path, binder) in save.LayerBinders)
        {
            save.Writes.Add(() => Project.VFS.ProjectFS.WriteFile(path, binder.Write()));
            save.Paths.Add(path);
        }

        if (save.Writes.Count == 0)
            return null;

        ActiveSave = saves;

        return new SaveJob(() =>
        {
            foreach (var write in save.Writes)
                write();
        },
        error =>
        {
            ActiveSave = null;

            if (error != null)
            {
                Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", Path), error);
                return;
            }

            foreach (var saved in save.Saved)
                saved();
        })
        {
            Files = (Project.VFS.ProjectFS, save.Paths.ToArray())
        };
    }

    private bool PrepareContainer(IReadOnlyList<ModelWrapper> models, ModelSave save)
    {
        IBinder binder;

        try
        {
            binder = ReadContainer();
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Binder_File", Path), e);
            return false;
        }

        if (binder == null)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Find_Binder", Path));
            return false;
        }

        if (binder.Files.Count == 0)
        {
            binder.Dispose();
            return false;
        }

        foreach (var model in models)
            model.PrepareContainer(binder, save);

        // The binder was read for this save, so the worker has it to itself
        save.Writes.Add(() =>
        {
            using (binder)
                WriteContainer(binder);
        });

        save.Paths.Add(Path);

        if (binder is BXF3 or BXF4)
            save.Paths.Add(GetBdtPath());

        return true;
    }

    /// <summary>
    /// Write the container to the project, writing both the BHD and BDT for a BXF
    /// </summary>
    private void WriteContainer(IBinder binder)
    {
        byte[] bhdBytes;
        byte[] bdtBytes;

        switch (binder)
        {
            case BND3 bnd3:
                Project.VFS.ProjectFS.WriteFile(Path, bnd3.Write());
                break;

            case BND4 bnd4:
                Project.VFS.ProjectFS.WriteFile(Path, bnd4.Write());
                break;

            case BXF3 bxf3:
                bxf3.Write(out bhdBytes, out bdtBytes);

                Project.VFS.ProjectFS.WritePair(Path, bhdBytes, GetBdtPath(), bdtBytes);
                break;

            case BXF4 bxf4:
                bxf4.Write(out bhdBytes, out bdtBytes);

                Project.VFS.ProjectFS.WritePair(Path, bhdBytes, GetBdtPath(), bdtBytes);
                break;
        }
    }
}

/// <summary>
/// One container of a background save: what to write, and what to do once it is written
/// </summary>
public sealed class ModelSave
{
    /// <summary>Run on a worker thread, in order</summary>
    public List<Action> Writes { get; } = new();

    /// <summary>Run on the main thread, once everything is written</summary>
    public List<Action> Saved { get; } = new();

    /// <summary>The files written</summary>
    public List<string> Paths { get; } = new();

    /// <summary>The collision binders beside the container, by path. Models can share one.</summary>
    public Dictionary<string, BND4> LayerBinders { get; } = new(StringComparer.OrdinalIgnoreCase);
}

public class ModelWrapper
{
    public ModelContainerWrapper Parent { get; set; }

    public string Name { get; set; }

    public ModelContainer Container { get; set; }

    public ModelWrapper(ModelContainerWrapper parent, string name)
    {
        Parent = parent;
        Name = name;
    }

    // FLVER
    public FLVER2 FLVER { get; set; }

    // HKXPWV
    public HKXPWV HKXPWV { get; set; }

    // CLM2
    public CLM2 CLM2 { get; set; }

    // EDGE
    public EDGE EDGE { get; set; }

    // GRASS
    public GRASS GRASS { get; set; }

    // ACB: the asset configuration of a DS2 object, character or parts binder
    public ACB ACB { get; set; }

    public bool HasCollision { get; set; } = false;
    public string HKX_Name { get; set; }
    public string HKX_BinderName { get; set; }
    public IRootContainer HKX { get; set; }

    /// <summary>The document <see cref="HKX"/> is the root of, which the Collision tool edits and the save writes.</summary>
    public Havok.HavokDocument HKX_Document { get; set; }

    private ModelCollisionFiles _collisionFiles;

    /// <summary>The collision files the Collision tool edits, by layer.</summary>
    public ModelCollisionFiles CollisionFiles => _collisionFiles ??= new ModelCollisionFiles(this);

    /// <summary>
    /// Whether the model has been modified since it was last loaded or saved
    /// </summary>
    public bool IsDirty
    {
        get => Edits.IsDirty;
        set => Edits.Set(value);
    }

    private readonly EditState Edits = new();

    /// <summary>
    /// Set while the model is switched away from in a view but keeps its objects and undo history there.
    /// <see cref="Container"/> is null meanwhile, as the model isn't loaded. Managed by <see cref="ModelEditorView"/>.
    /// </summary>
    public ParkedModel Parked { get; set; }

    /// <summary>
    /// The position of each mesh in the FLVER as stored on disk, which is the submesh the viewport draws it from.
    /// The viewport reads the stored file, so once meshes are deleted, copied or moved and the model is loaded again
    /// before saving, a mesh's position in the edited list no longer names its submesh. Copies use the submesh of
    /// the mesh they were copied from.
    /// </summary>
    public Dictionary<FLVER2.Mesh, int> MeshSourceIndices { get; } = new(ReferenceEqualityComparer.Instance);

    /// <summary>
    /// Records the meshes of the FLVER as matching the stored file, after it has been read or written
    /// </summary>
    private void ResetMeshSourceIndices()
    {
        MeshSourceIndices.Clear();

        if (FLVER == null)
            return;

        for (var i = 0; i < FLVER.Meshes.Count; i++)
        {
            MeshSourceIndices[FLVER.Meshes[i]] = i;
        }
    }

    /// <summary>
    /// Records the meshes a save wrote as matching the stored file, once it is written. A mesh copied since then
    /// follows the mesh it was copied from to its new place.
    /// </summary>
    private void SetMeshSourceIndices(List<FLVER2.Mesh> written)
    {
        var moved = new Dictionary<int, int>();
        var indices = new Dictionary<FLVER2.Mesh, int>(ReferenceEqualityComparer.Instance);

        for (var i = 0; i < written.Count; i++)
        {
            if (MeshSourceIndices.TryGetValue(written[i], out var old))
                moved.TryAdd(old, i);

            indices[written[i]] = i;
        }

        foreach (var (mesh, old) in MeshSourceIndices)
        {
            if (!indices.ContainsKey(mesh) && moved.TryGetValue(old, out var index))
                indices[mesh] = index;
        }

        MeshSourceIndices.Clear();

        foreach (var (mesh, index) in indices)
            MeshSourceIndices[mesh] = index;
    }

    // The file each of the other files was read from, so a save writes them back to that file only
    private string CLM2_FileName;
    private string HKXPWV_FileName;
    private string GRASS_FileName;
    private string EDGE_FileName;
    private string ACB_FileName;

    /// <summary>
    /// Whether this model holds its binder's ACB file. DS2 object, character and parts binders keep one ACB for the
    /// whole binder (Ds2AcbSurvey: 4305 binders, never more than one), named after the binder or the part it is based
    /// on, so it goes to the model named as the binder, or the binder's first model when none is. Map piece binders
    /// (mapbhd) are left out: their ACB is the map's, which the Map Editor edits.
    /// </summary>
    private bool IsAcbOwner()
    {
        if (Parent.Path.EndsWith(".mapbhd", StringComparison.OrdinalIgnoreCase))
            return false;

        var owner = Parent.Models.FirstOrDefault(m => string.Equals(m.Name, Parent.Name, StringComparison.OrdinalIgnoreCase))
            ?? Parent.Models.FirstOrDefault();

        return owner == this;
    }

    // The edgebhd/edgebdt of a Sekiro map holds the EDGE file of each collision, named with the collision's number
    // (m11_00_00_00_000200.edge.dcx for h000200). A map piece with the same number shows it, read-only.
    private bool EDGE_InMapBinder;

    /// <summary>
    /// Whether the EDGE file is a map one, whose points are relative to the collision part with the same ID rather
    /// than to this map piece. The two parts are almost never placed alike (EdgeSurvey values: 3 of 141).
    /// </summary>
    public bool EdgeInCollisionSpace => EDGE_InMapBinder && EDGE != null;

    // An EDGE file made in the EDGE Editor for an object that had none: added to the objbnd on the next save
    private bool EDGE_IsNew;

    /// <summary>
    /// Whether this model's EDGE file can be edited and saved here: a Sekiro object's, in its objbnd. Map EDGE files
    /// belong to a collision and are edited in the Map Editor's EDGE Editor.
    /// </summary>
    public bool CanEditEdge => Parent.Project.Descriptor.ProjectType is ProjectType.SDT
        && !EDGE_InMapBinder
        && Parent.Path.EndsWith(".objbnd.dcx", StringComparison.OrdinalIgnoreCase);

    /// <summary>The objbnd name of the EDGE file, as read, or the one a new file will be saved under.</summary>
    public string EdgeFileName => EDGE_FileName != null
        ? FilePathUtils.GetPureFilename(EDGE_FileName) + ".edge"
        : EdgeAuthoring.ObjectDefaults.FileName(Name);

    /// <summary>Whether the EDGE file was made here and isn't in the objbnd yet.</summary>
    public bool IsEdgeFileNew => EDGE_IsNew && EDGE != null;

    /// <summary>
    /// Gives an object without an EDGE file a new one (or, with null, takes back one made here), which the next save
    /// adds to the objbnd. Only through <see cref="ModelEdgeEditAction"/>, which also adds or removes its node.
    /// </summary>
    public void SetCreatedEdgeFile(EDGE edge)
    {
        if (!CanEditEdge || (EDGE != null && !EDGE_IsNew))
            return;

        EDGE = edge;
        EDGE_IsNew = edge != null;
    }

    // A GRASS file built in the GRASS Builder for a model that had none: added to its binder on the next save
    private bool GRASS_IsNew;

    /// <summary>
    /// Whether the game has GRASS files at all: Sekiro, Elden Ring, Armored Core VI and Nightreign, all in the same
    /// format and binder layout (GrassSurvey buildcheck / later).
    /// </summary>
    public bool IsGrassGame => Parent.Project.Descriptor.ProjectType is ProjectType.SDT or ProjectType.ER
        or ProjectType.AC6 or ProjectType.NR;

    /// <summary>
    /// Whether a GRASS file can be built for this model here: the models whose MSB parts name GrassTypeParam rows and
    /// whose binders hold GRASS files in vanilla. Sekiro map pieces (mapbnd; no objbnd has one); ER and NR map pieces
    /// (mapbnd) and assets (geombnd); AC6 assets (geombnd; its few map pieces never name grass).
    /// </summary>
    public bool CanBuildGrass
    {
        get
        {
            var isMapPiece = Parent.Path.EndsWith(".mapbnd.dcx", StringComparison.OrdinalIgnoreCase);
            var isAsset = Parent.Path.EndsWith(".geombnd.dcx", StringComparison.OrdinalIgnoreCase);

            return Parent.Project.Descriptor.ProjectType switch
            {
                ProjectType.SDT => isMapPiece && !string.IsNullOrEmpty(Parent.MapID),
                ProjectType.ER or ProjectType.NR => isMapPiece || isAsset,
                ProjectType.AC6 => isAsset,
                _ => false
            };
        }
    }

    /// <summary>
    /// Whether this is a map piece of an open-world tile (ER m60/m61, NR m60). Those name grass types in the MSB but
    /// never hold a GRASS file in vanilla (25/25 sampled per area), so whether the game reads one there is untested.
    /// </summary>
    public bool IsOpenWorldTilePiece =>
        Parent.Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.NR
        && Parent.Path.EndsWith(".mapbnd.dcx", StringComparison.OrdinalIgnoreCase)
        && (Name.StartsWith("m60_", StringComparison.OrdinalIgnoreCase)
            || (Parent.Project.Descriptor.ProjectType is ProjectType.ER && Name.StartsWith("m61_", StringComparison.OrdinalIgnoreCase)));

    /// <summary>The binder name of the GRASS file, as read, or the one a new file will be saved under.</summary>
    public string GrassFileName => GRASS_FileName != null
        ? FilePathUtils.GetPureFilename(GRASS_FileName) + ".grass"
        : $"{Name}.grass";

    /// <summary>Whether the GRASS file was made here and isn't in the mapbnd yet.</summary>
    public bool IsGrassFileNew => GRASS_IsNew && GRASS != null;

    /// <summary>
    /// Gives a model without a GRASS file a new one (or, with null, takes back one made here), which the next save
    /// adds to its binder. Only through <see cref="ModelGrassEditAction"/>, which also adds or removes its node.
    /// </summary>
    public void SetCreatedGrassFile(GRASS grass)
    {
        if (!CanBuildGrass || (GRASS != null && !GRASS_IsNew))
            return;

        GRASS = grass;
        GRASS_IsNew = grass != null;
    }

    /// <summary>
    /// The collision model the EDGE file belongs to, as the MSB names it (h000200 for m11_00_00_00_000200)
    /// </summary>
    public string EdgeCollisionModelName => $"h{GetMapPieceId()}";

    /// <summary>
    /// The ways the MSB places this map piece relative to the EDGE's collision: one per map piece part. Null until
    /// worked out on the first load into a view; empty when the MSB has no such pair.
    /// </summary>
    public List<EdgePlacement> EdgePlacements { get; private set; }

    /// <summary>
    /// Which of <see cref="EdgePlacements"/> the viewport uses
    /// </summary>
    public int EdgePlacementIndex { get; set; }

    /// <summary>
    /// Carries the EDGE file's points into this model's space. Identity for object EDGEs, and for map EDGEs whose
    /// placement isn't known (then the collision and the points still line up with each other).
    /// </summary>
    public Matrix4x4 EdgeSpace =>
        EdgeInCollisionSpace && EdgePlacements != null && EdgePlacementIndex >= 0 && EdgePlacementIndex < EdgePlacements.Count
            ? EdgePlacements[EdgePlacementIndex].CollisionToModel
            : Matrix4x4.Identity;

    // m11_00_00_00_000200 -> 000200
    private string GetMapPieceId() => Name.Substring(Name.LastIndexOf('_') + 1);

    /// <summary>
    /// Load the model into a view. Use <see cref="ModelEditorView.LoadModel"/>, which also handles the selection and
    /// the model the view had loaded before.
    /// </summary>
    public void Load(ModelEditorView view, Action onLoaded = null)
    {
        // The objects of a loaded model wrap the FLVER, so it must not be read again underneath them
        if (Container != null)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Universe_Model_Already_Loaded", Name));
            return;
        }

        // Its files are already being read for a load, which the view finishes
        if (IsReading)
        {
            view.QueueModelLoad(this, _read, onLoaded);
            return;
        }

        // What it reads, and where its meshes are in the stored file, change when a running save is done
        Parent.FinishSave();

        // Keep the unsaved changes instead of replacing them with the stored version
        var fromStorage = !IsDirty || FLVER == null;

        // The files are read and parsed on a pool thread, as a map's are: done here, it held the UI thread for as
        // long as the binder took to read. The view builds the model's objects on the UI thread once it is read
        // (FinishLoad).
        _read = Task.Run(() =>
        {
            try
            {
                if (fromStorage)
                {
                    LoadFromStorage();

                    ResetMeshSourceIndices();
                }

                // Read here rather than with the files, so tools that only edit the files (the mass edit) don't read
                // the MSB
                if (EdgeInCollisionSpace && EdgePlacements == null)
                {
                    ResolveEdgePlacements();
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Binder_File", Parent.Path), e);
            }
        });

        view.QueueModelLoad(this, _read, onLoaded);
    }

    /// <summary>
    /// Builds the model's objects in the view once its files are read (see <see cref="Load"/>). On the UI thread.
    /// </summary>
    public void FinishLoad(ModelEditorView view)
    {
        if (Container != null || IsReading)
            return;

        // FLVER
        if (FLVER != null)
        {
            view.Universe.LoadModel(this);
        }
    }

    // The read of the model's files for a load, running on a pool thread (see Load)
    private Task _read;

    /// <summary>
    /// Whether the model's files are being read on a pool thread for a load. Its FLVER and other files are being
    /// replaced meanwhile, so it mustn't be saved, edited or loaded for an edit until the read ends.
    /// </summary>
    public bool IsReading => _read is { IsCompleted: false };

    /// <summary>
    /// Waits for a running read of the model's files to end. For tools that edit the files at once (the mass edit),
    /// which can't wait a frame.
    /// </summary>
    public void WaitForRead()
    {
        try
        {
            _read?.Wait();
        }
        catch
        {
            // Logged by the read
        }
    }

    /// <summary>
    /// Reads the model and its other files from storage without loading it into a view, so a tool can edit its FLVER
    /// directly (the mass edit). Does nothing when the model is loaded, kept, or has unsaved edits, as its FLVER is
    /// then already the one to edit. The caller marks it dirty once it has changed it.
    /// </summary>
    public void LoadForEdit()
    {
        // A load's read would replace the FLVER the edit is made to
        WaitForRead();
        Parent.FinishSave();

        if (Container != null || Parked != null || (IsDirty && FLVER != null))
            return;

        LoadFromStorage();

        ResetMeshSourceIndices();
    }

    private void LoadFromStorage()
    {
        var binderType = ModelEditorUtils.GetContainerTypeFromRelativePath(Parent.Project, Parent.Path);

        if (binderType is ResourceContainerType.None)
        {
            LoadDirect();
            return;
        }

        // Collision read for the Collision tool is read again with the rest
        CollisionFiles.Clear();

        // A file made here and never saved goes with the rest of the unsaved edits
        EDGE = null;
        EDGE_FileName = null;
        EDGE_IsNew = false;

        GRASS = null;
        GRASS_FileName = null;
        GRASS_IsNew = false;

        ACB = null;
        ACB_FileName = null;

        try
        {
            using var binder = Parent.ReadContainer();

            if (binder == null)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Find_Binder", Parent.Path));
                return;
            }

            foreach (var file in binder.Files)
            {
                var filename = FilePathUtils.GetPureFilename(file.Name);
                var filepath = file.Name.ToLower();

                ReadFile(filepath, filename, file.Bytes);
            }

            // DES binders can name their model differently (am_f_0000_l holds AM_F_0000.flver, hd_f_9000 HD_F_0000.flver)
            FLVER ??= Flver0Converter.ReadOnlyFlver(Parent.Project, binder);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Binder_File", Parent.Path), e);
        }

        LoadAssetCollision();
        LoadMapPieceEdge();
    }

    private bool IsSekiroMapPiece()
    {
        return Parent.Project.Descriptor.ProjectType is ProjectType.SDT
            && !string.IsNullOrEmpty(Parent.MapID)
            && Parent.Path.EndsWith(".mapbnd.dcx", StringComparison.OrdinalIgnoreCase);
    }

    private string GetMapEdgeBhdPath() => $"/map/{Parent.MapID}/{Parent.MapID}.edgebhd";
    private string GetMapEdgeBdtPath() => $"/map/{Parent.MapID}/{Parent.MapID}.edgebdt";

    /// <summary>
    /// Reads the EDGE file of the collision with this map piece's number from the map's edgebhd/edgebdt, for display
    /// only. Its points lie on that collision (EdgeSurvey placement: 0.1% on the same-number map piece), and it is
    /// edited in the Map Editor, so it is never saved from here.
    /// </summary>
    private void LoadMapPieceEdge()
    {
        EDGE_InMapBinder = false;

        // The MSB may have moved the parts since the last read
        EdgePlacements = null;

        if (!IsSekiroMapPiece())
            return;

        var bhdPath = GetMapEdgeBhdPath();
        var bdtPath = GetMapEdgeBdtPath();

        if (!Parent.TargetFS.FileExists(bhdPath) || !Parent.TargetFS.FileExists(bdtPath))
            return;

        try
        {
            var bhdData = Parent.TargetFS.ReadFile(bhdPath);
            var bdtData = Parent.TargetFS.ReadFile(bdtPath);

            if (bhdData == null || bdtData == null)
                return;

            using var binder = BXF4.Read(bhdData.Value, bdtData.Value);

            var file = binder.Files.FirstOrDefault(e => IsMapPieceEdgeFile(e.Name));

            if (file == null)
                return;

            var data = DCX.Decompress(file.Bytes);

            EDGE = EDGE.Read(data);
            EDGE_FileName = null;
            EDGE_InMapBinder = true;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_EDGE", bhdPath), e);
        }
    }

    /// <summary>
    /// Whether a file in the map's EDGE binder is this map piece's, e.g. m11_00_00_00_000200.edge.dcx
    /// </summary>
    private bool IsMapPieceEdgeFile(string binderName)
    {
        var fileName = binderName.Substring(binderName.LastIndexOf('\\') + 1);

        return fileName.Split('.')[0].Equals(Name, StringComparison.OrdinalIgnoreCase)
            && fileName.Contains(".edge", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Works out where the EDGE's collision sits relative to this map piece, from the parts of the map's MSB (as
    /// stored: unsaved Map Editor moves aren't seen). Each map piece part of this model gives one placement, paired
    /// with the first collision part of the collision model.
    /// </summary>
    private void ResolveEdgePlacements()
    {
        EdgePlacements = new();
        EdgePlacementIndex = 0;

        try
        {
            var entry = Parent.Project.Locator.MapFiles.Entries.FirstOrDefault(e => e.Filename == Parent.MapID);

            if (entry == null)
                return;

            var data = Parent.Project.VFS.FS.ReadFile(entry.Path);

            if (data == null)
                return;

            var msb = MSBS.Read(data.Value);

            var id = GetMapPieceId();
            var collision = msb.Parts.Collisions.FirstOrDefault(p =>
                string.Equals(p.ModelName, $"h{id}", StringComparison.OrdinalIgnoreCase));

            if (collision == null)
                return;

            var collisionWorld = GetPartWorld(collision);

            foreach (var piece in msb.Parts.MapPieces.Where(p =>
                         string.Equals(p.ModelName, $"m{id}", StringComparison.OrdinalIgnoreCase)))
            {
                if (!Matrix4x4.Invert(GetPartWorld(piece), out var toPiece))
                    continue;

                EdgePlacements.Add(new EdgePlacement(piece.Name, collision.Name, collisionWorld * toPiece));
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Edge_Placement", Parent.MapID), e);
        }
    }

    /// <summary>
    /// A Sekiro part's world matrix, built as the Map Editor builds it: degrees, Y·Z·X order, scale then rotation then
    /// translation
    /// </summary>
    private static Matrix4x4 GetPartWorld(MSBS.Part part)
    {
        var radians = new Vector3(
            Utils.DegToRadians(part.Rotation.X),
            Utils.DegToRadians(part.Rotation.Y),
            Utils.DegToRadians(part.Rotation.Z));

        var scale = part.Scale == Vector3.Zero ? Vector3.One : part.Scale;

        return new Transform(part.Position, radians, scale).WorldMatrix;
    }


    /// <summary>
    /// Assets keep their collision in separate binders beside the model binder, one per collision type.
    /// Each model within the asset has its own entry in those binders.
    /// </summary>
    private void LoadAssetCollision()
    {
        // Every game with geombnd assets keeps them this way (ER, NR, AC6, DB_NT, DB): ModelCollisionSurvey
        if (!Parent.Path.EndsWith(".geombnd.dcx", StringComparison.OrdinalIgnoreCase))
            return;

        var folder = Parent.Path.Substring(0, Parent.Path.LastIndexOf('/') + 1);

        // Not every asset has both collision types, so fall back to the other one
        var suffixes = CFG.Current.Viewport.CurrentHavokCollisionType is HavokCollisionType.High
            ? new[] { "h", "l" }
            : new[] { "l", "h" };

        foreach (var suffix in suffixes)
        {
            var binderName = $"{Parent.Name}_{suffix}";
            var binderPath = $"{folder}{binderName}.geomhkxbnd.dcx";

            if (!Parent.TargetFS.FileExists(binderPath))
                continue;

            try
            {
                var binderData = Parent.TargetFS.ReadFile(binderPath);

                if (binderData == null)
                    continue;

                using var binder = BND4.Read(binderData.Value);

                foreach (var file in binder.Files)
                {
                    var filename = FilePathUtils.GetPureFilename(file.Name);

                    if (filename.Equals($"{Name}_{suffix}", StringComparison.OrdinalIgnoreCase))
                    {
                        HKX_BinderName = binderName;
                        HandleHavokCollisionLoad(filename, file.Bytes);
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_Binder_File", binderPath), e);
            }
        }
    }

    /// <summary>
    /// The model as the game ships it, read from the vanilla files the same way a load reads the project's. Null when
    /// the game has no such file (a model the mod added) or it can't be read.
    /// </summary>
    public FLVER2 ReadVanillaFlver() => ReadFlverFrom(Parent.Project.VFS.VanillaFS);

    /// <summary>
    /// The model as another tool should read it without loading it: the edited FLVER when the model has edits in
    /// memory (loaded, kept or unsaved), else a fresh read of its stored file. The result may be the model's own
    /// FLVER, so it must only be read.
    /// </summary>
    public FLVER2 GetFlverForReading()
    {
        if (FLVER != null && (IsDirty || Container != null || Parked != null))
        {
            // A loaded model's lists follow its objects
            if (Container != null)
            {
                UpdateFLVER();
            }

            return FLVER;
        }

        return ReadFlverFrom(Parent.TargetFS);
    }

    private FLVER2 ReadFlverFrom(VirtualFileSystem vanillaFS)
    {
        if (vanillaFS == null)
            return null;

        try
        {
            var binderType = ModelEditorUtils.GetContainerTypeFromRelativePath(Parent.Project, Parent.Path);

            if (binderType is ResourceContainerType.None)
            {
                if (!vanillaFS.FileExists(Parent.Path))
                    return null;

                var data = vanillaFS.ReadFile(Parent.Path);
                return data == null ? null : Flver0Converter.ReadEditorFlver(Parent.Project, data.Value);
            }

            using var binder = Parent.ReadContainer(vanillaFS);

            if (binder == null)
                return null;

            foreach (var file in binder.Files)
            {
                var filename = FilePathUtils.GetPureFilename(file.Name);
                var filepath = file.Name.ToLower();

                if ((filepath.Contains(".flver") || filepath.Contains(".flv")) &&
                    string.Equals(filename, Name, StringComparison.OrdinalIgnoreCase))
                {
                    return Flver0Converter.ReadEditorFlver(Parent.Project, file.Bytes);
                }
            }

            // DES binders can name their model differently, as LoadFromStorage allows
            return Flver0Converter.ReadOnlyFlver(Parent.Project, binder);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Vanilla_Read_Failed", Name), e);
            return null;
        }
    }

    public void LoadDirect()
    {
        var fileData = Parent.TargetFS.ReadFile(Parent.Path);
        if (fileData != null)
        {
            FLVER = Flver0Converter.ReadEditorFlver(Parent.Project, fileData.Value);
        }
    }

    public void ReadFile(string filepath, string filename, Memory<byte> data)
    {
        // FLVER
        if (filepath.Contains(".flver") || filepath.Contains(".flv"))
        {
            if (string.Equals(filename, Name, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    FLVER = Flver0Converter.ReadEditorFlver(Parent.Project, data);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_FLVER", filepath), e);
                }
            }
        }

        // HKX: the object's collision, named as the model (o0000.hkx), or with _h in DS2S (o00_0100_h.hkx). Other hkx
        // files in the binder are its skeleton, animations or the pieces it breaks into (o0000_1.hkx): ModelCollisionSurvey
        if (filepath.Contains(".hkx") && !filepath.Contains(".hkxpwv") && IsCollisionFileName(filename))
        {
            HandleHavokCollisionLoad(filename, data);
        }

        // CLM2
        if (filepath.Contains(".clm2"))
        {
            if (filename.Contains(Name))
            {
                try
                {
                    CLM2 = CLM2.Read(data);
                    CLM2_FileName = filepath;
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_CLM2", filepath), e);
                }
            }
        }

        // HKXPWV
        if (filepath.Contains(".hkxpwv"))
        {
            if (filename == Name)
            {
                try
                {
                    HKXPWV = HKXPWV.Read(data);
                    HKXPWV_FileName = filepath;
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_HKXPWV", filepath), e);
                }
            }
        }

        // GRASS: the same format in SDT, ER, AC6 and NR, named after the model it belongs to
        if (IsGrassGame)
        {
            if (filepath.Contains(".grass"))
            {
                if (string.Equals(filename, Name, StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        GRASS = GRASS.Read(data);
                        GRASS_FileName = filepath;
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_GRASS", filepath), e);
                    }
                }
            }
        }

        // EDGE
        if (Parent.Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            // Objects hold their EDGE file in their objbnd. Map pieces don't hold theirs in their mapbnd,
            // see LoadMapPieceEdge.
            if (filepath.Contains(".edge"))
            {
                // Assumption of only one per
                try
                {
                    EDGE = EDGE.Read(data);
                    EDGE_FileName = filepath;
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_EDGE", filepath), e);
                }
            }
        }

        // ACB: one per binder, see IsAcbOwner
        if (filepath.EndsWith(".acb") && ACB == null && IsAcbOwner())
        {
            try
            {
                ACB = ACB.Read(data);
                ACB_FileName = filepath;
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_ACB", filepath), e);
            }
        }
    }

    /// <summary>
    /// Whether a save writes the model: it has been modified, or unmodified saves are allowed. Logs why not.
    /// </summary>
    public bool CanSave()
    {
        // Its files are still being read for a load (see IsReading); a Save All goes on with the other models
        if (IsReading)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Save_While_Loading", Name));
            return false;
        }

        if (!CFG.Current.ModelEditor.ModelEditor_Allow_Unmodified_Save && !IsDirty)
        {
            Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", Name));
            return false;
        }

        return FLVER != null;
    }

    // A map EDGE file (the edgebhd one shown with Sekiro map pieces) is never written by a save here: it belongs to a
    // collision and is edited by the Map Editor's EDGE tool, so the two editors can't overwrite each other

    /// <summary>
    /// Call before serializing the model. What it returns marks the model as saved, once it is written: an edit made
    /// in between leaves it unsaved.
    /// </summary>
    private Action BeginSave()
    {
        var version = Edits.BeginSave();

        // Updates the FLVER object with changes from the ModelContainer.
        // Unloaded models already had their changes stored in the FLVER when they were unloaded.
        if (Container != null)
        {
            UpdateFLVER();
        }

        var flver = FLVER;
        var meshes = flver.Meshes.ToList();

        return () =>
        {
            Edits.ClearIfUnchanged(version);

            // The stored file now matches the written meshes, unless the model was replaced since (Revert to
            // Vanilla). A drawn model keeps the drawables it has until it is loaded again, which is when this
            // mapping is next read.
            if (ReferenceEquals(FLVER, flver))
                SetMeshSourceIndices(meshes);
        };
    }

    /// <summary>
    /// Serializes a model that is a file of its own
    /// </summary>
    public void PrepareDirect(ModelSave save)
    {
        var containerPath = Parent.Path;
        var saved = BeginSave();

        try
        {
            var data = Flver0Converter.WriteEditorFlver(Parent.Project, FLVER);
            save.Writes.Add(() => Parent.Project.VFS.ProjectFS.WriteFile(containerPath, data));

            save.Saved.Add(() =>
            {
                saved();
                Smithbox.Log(this, LOC.Get("MODEL_Data_Write_FLVER_Log", containerPath));
            });
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_FLVER", containerPath), e);
        }
    }

    /// <summary>
    /// Serializes the model's files into its container. If any fails, the rest is still written and the model stays
    /// unsaved.
    /// </summary>
    public void PrepareContainer(IBinder binder, ModelSave save)
    {
        var saved = BeginSave();
        var isFilesWritten = true;

        // The model the load fell back to when no file is named after the model (DES binders), as LoadFromStorage does
        var hasNamedModel = binder.Files.Any(f =>
            (f.Name.ToLower().Contains(".flver") || f.Name.ToLower().Contains(".flv")) &&
            string.Equals(FilePathUtils.GetPureFilename(f.Name), Name, StringComparison.OrdinalIgnoreCase));
        var fallbackModel = hasNamedModel ? null : Flver0Converter.GetOnlyFlverFile(binder);

        foreach (var file in binder.Files)
        {
            var filename = FilePathUtils.GetPureFilename(file.Name);
            var filepath = file.Name.ToLower();

            if (!WriteFile(filepath, filename, file, save, file == fallbackModel))
                isFilesWritten = false;
        }

        if (!AddCreatedEdgeFile(binder, save))
            isFilesWritten = false;

        if (!AddCreatedGrassFile(binder, save))
            isFilesWritten = false;

        // Collision the Collision tool changed in the layer binders beside the model binder (assets)
        if (_collisionFiles != null && _collisionFiles.HasModified && _collisionFiles.UsesLayerBinders)
            isFilesWritten &= _collisionFiles.PrepareLayerBinders(save);

        if (isFilesWritten)
            save.Saved.Add(saved);
    }

    /// <summary>
    /// Adds an EDGE file made in the EDGE Editor to the objbnd, as the game's objects hold theirs (EdgeSurvey objects,
    /// 182/182): e{number}.edge beside the FLVER, binder ID 1300, Flag1, Zlib. False if it failed.
    /// </summary>
    private bool AddCreatedEdgeFile(IBinder binder, ModelSave save)
    {
        if (!IsEdgeFileNew || !CanEditEdge)
            return true;

        try
        {
            var edge = EDGE;
            var file = EdgeAuthoring.ObjectDefaults.AddToBinder(binder, Name, edge.Write());

            if (file == null)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_EDGE", Parent.Path));
                return false;
            }

            var name = file.Name;
            save.Saved.Add(() =>
            {
                if (ReferenceEquals(EDGE, edge))
                {
                    EDGE_FileName = name.ToLower();
                    EDGE_IsNew = false;
                }

                Smithbox.Log(this, LOC.Get("MODEL_Data_Write_EDGE_Log", name));
            });
            return true;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_EDGE", Parent.Path), e);
            return false;
        }
    }

    /// <summary>
    /// Adds a GRASS file made in the GRASS Builder to the model's binder (mapbnd or geombnd) by the vanilla rule, see
    /// <see cref="GrassBuilder.AddToBinder"/>. False if it failed.
    /// </summary>
    private bool AddCreatedGrassFile(IBinder binder, ModelSave save)
    {
        if (!IsGrassFileNew || !CanBuildGrass)
            return true;

        try
        {
            // Another file already there (written outside the editor since the load) is left be
            if (binder.Files.Any(f => f.Name.EndsWith(".grass", StringComparison.OrdinalIgnoreCase)))
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Grass_Already_In_Binder", Parent.Path));
                return false;
            }

            var grass = GRASS;
            var file = GrassBuilder.AddToBinder(binder, Name, grass.Write());

            if (file == null)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_GRASS", Parent.Path));
                return false;
            }

            var name = file.Name;
            save.Saved.Add(() =>
            {
                if (ReferenceEquals(GRASS, grass))
                {
                    GRASS_FileName = name.ToLower();
                    GRASS_IsNew = false;
                }

                Smithbox.Log(this, LOC.Get("MODEL_Data_Write_GRASS_Log", name));
            });
            return true;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_GRASS", Parent.Path), e);
            return false;
        }
    }

    /// <summary>
    /// Write the matching model data into the binder file. Returns false if the data failed to write.
    /// Files whose data was never loaded are left as they are.
    /// </summary>
    private bool WriteFile(string filepath, string filename, BinderFile file, ModelSave save, bool isFallbackModel)
    {
        var isWritten = true;

        // FLVER
        if (filepath.Contains(".flver") || filepath.Contains(".flv"))
        {
            if (isFallbackModel || string.Equals(filename, Name, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    file.Bytes = Flver0Converter.WriteEditorFlver(Parent.Project, FLVER);

                    save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_FLVER_Log", filepath)));
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_FLVER", filepath), e);
                    isWritten = false;
                }
            }
        }

        // The other files go back to the file they were read from: a binder can hold the files of several models,
        // and matching by name alone could write this model's data over another model's

        // HKX: the model binder's collision, when the Collision tool has changed it
        if (filepath.Contains(".hkx") && !filepath.Contains(".hkxpwv") && string.Equals(filename, HKX_Name, StringComparison.OrdinalIgnoreCase) && HKX_BinderName == null
            && _collisionFiles?.GetEmbeddedToWrite() is { } collision)
        {
            try
            {
                var version = collision.Edits.BeginSave();
                file.Bytes = ModelCollisionFiles.WriteDocument(collision.Document, file.Bytes);
                save.Saved.Add(() => collision.Edits.ClearIfUnchanged(version));

                save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_CollisionTool_Saved", filepath, Parent.Path)));
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_CollisionTool_Save_Failed", filepath, Parent.Path), e);
                isWritten = false;
            }
        }

        // CLM2
        if (filepath.Contains(".clm2") && CLM2 != null)
        {
            if (filepath == CLM2_FileName)
            {
                try
                {
                    file.Bytes = CLM2.Write();

                    save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_CLM2_Log", filepath)));
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Read_CLM2", filepath), e);
                    isWritten = false;
                }
            }
        }

        // HKXPWV
        if (filepath.Contains(".hkxpwv") && HKXPWV != null)
        {
            if (filepath == HKXPWV_FileName)
            {
                try
                {
                    file.Bytes = HKXPWV.Write();

                    save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_HKXPWV_Log", filepath)));
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_HKXPWV", filepath), e);
                    isWritten = false;
                }
            }
        }

        // GRASS
        if (IsGrassGame)
        {
            if (filepath.Contains(".grass") && GRASS != null && filepath == GRASS_FileName)
            {
                try
                {
                    file.Bytes = GRASS.Write();

                    save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_GRASS_Log", filepath)));
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_GRASS", filepath), e);
                    isWritten = false;
                }
            }
        }

        // EDGE
        if (Parent.Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            if (filepath.Contains(".edge") && EDGE != null && filepath == EDGE_FileName)
            {
                try
                {
                    file.Bytes = EDGE.Write();

                    save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_EDGE_Log", filepath)));
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_EDGE", filepath), e);
                    isWritten = false;
                }
            }
        }

        // ACB: every vanilla object, character and parts ACB writes back byte for byte (Ds2AcbSurvey)
        if (filepath.EndsWith(".acb") && ACB != null && filepath == ACB_FileName)
        {
            try
            {
                file.Bytes = ACB.Write();

                save.Saved.Add(() => Smithbox.Log(this, LOC.Get("MODEL_Data_Write_ACB_Log", filepath)));
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MODEL_Data_Failed_To_Write_ACB", filepath), e);
                isWritten = false;
            }
        }

        return isWritten;
    }

    public void Unload()
    {
        // Unloading a parked model drops its kept objects and history
        Parked?.View.DiscardParked(this);

        // Store the unsaved changes in the FLVER, as the container holding them is discarded on unload
        if (IsDirty && Container != null)
        {
            UpdateFLVER();
        }

        // The model is unloaded from the view it was loaded into, which need not be the active one
        var ownerView = Container?.View;

        if (ownerView != null)
        {
            ownerView.ViewportActionManager.Clear();
            ownerView.ActionManager.Clear();

            ownerView.EntityTypeCache.InvalidateCache();

            ownerView.Universe.UnloadModel(this);
        }
    }

    public void UpdateFLVER()
    {
        // Dummies
        FLVER.Dummies.Clear();
        foreach (var entry in Container.Objects)
        {
            if (entry.WrappedObject is FLVER.Dummy entDummy)
            {
                FLVER.Dummies.Add(entDummy);
            }
        }

        // Nodes
        FLVER.Nodes.Clear();
        foreach (var entry in Container.Objects)
        {
            if (entry.WrappedObject is FLVER.Node entNode)
            {
                FLVER.Nodes.Add(entNode);
            }
        }

        // Materials
        FLVER.Materials.Clear();
        foreach (var entry in Container.Objects)
        {
            if (entry.WrappedObject is FLVER2.Material entMat)
            {
                FLVER.Materials.Add(entMat);
            }
        }

        // Meshes
        FLVER.Meshes.Clear();
        foreach (var entry in Container.Objects)
        {
            if (entry.WrappedObject is FLVER2.Mesh entMesh)
            {
                FLVER.Meshes.Add(entMesh);
            }
        }

        // SkeletonSet
        FLVER.Skeletons = null;
        foreach (var entry in Container.Objects)
        {
            if (entry.WrappedObject is FLVER2.SkeletonSet entSkeletonSet)
            {
                FLVER.Skeletons = entSkeletonSet;
            }
        }
    }

    /// <summary>Whether a file in the model binder is the model's collision: named as the model, or with _h (DS2S).</summary>
    private bool IsCollisionFileName(string filename) =>
        string.Equals(filename, Name, StringComparison.OrdinalIgnoreCase)
        || string.Equals(filename, $"{Name}_h", StringComparison.OrdinalIgnoreCase);

    /// <summary>The model's collision file couldn't be read (DS2's Havok version has no class set to read it with).</summary>
    public bool HKX_ReadFailed { get; private set; }

    private void HandleHavokCollisionLoad(string filename, Memory<byte> data)
    {
        HasCollision = true;
        HKX_Name = filename;
        HKX_ReadFailed = false;
        HKX_Document = null;

        // Read through the unified Havok library, for every game that has a profile; ModelCollisionSurvey reads
        // every game's object and asset collision this way but DS2's
        var profile = Havok.HavokProfile.FromGame(Parent.Project.Descriptor.ProjectType.ToString());

        if (profile == null)
        {
            HKX_ReadFailed = true;
            return;
        }

        try
        {
            var bytes = DCX.Is(data) ? DCX.Decompress(data).ToArray() : data.ToArray();

            HKX_Document = Havok.Files.HavokFile.Read(bytes, profile);
            HKX = HKX_Document.Root as IRootContainer;
        }
        catch (Exception)
        {
            // A collision that doesn't read is left out (DS2's, or one whose types are in a compendium elsewhere)
            HKX_ReadFailed = true;
        }
    }
}
