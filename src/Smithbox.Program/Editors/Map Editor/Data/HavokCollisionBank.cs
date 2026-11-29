using Havok.Shared;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Renderer;
using Tracy;

namespace StudioCore.Editors.MapEditor;

public class HavokCollisionBank
{
    public ProjectEntry Project;

    /// <summary>
    /// ER, NR and AC6 collision, read by the unified Havok library with their binder's compendium, keyed by file name
    /// (l30_00_00_00_000100.hkx.dcx). The Map Editor edits these and SaveMapCollisionFiles writes them back.
    /// </summary>
    public Dictionary<string, Havok.HavokDocument> MapDocuments = new();

    /// <summary>
    /// Sekiro collision: tagfiles read by the unified Havok library with their binder's compendium. Keyed by file
    /// name, like MapDocuments.
    /// </summary>
    public Dictionary<string, Havok.HavokDocument> TagContainers = new();

    public Dictionary<string, List<string>> MapCollisions = new();

    /// <summary>
    /// The map and type of the binder each listed ER, NR or AC6 collision file is in, keyed by file name.
    /// </summary>
    private Dictionary<string, (string MapId, string Type)> CollisionBinders = new();

    /// <summary>
    /// The ER, NR or AC6 collision binders which have been read into MapDocuments.
    /// </summary>
    private HashSet<string> ReadBinders = new();

    private bool ObjectCollisionVisible = false;

    public HavokCollisionBank(ProjectEntry project)
    {
        Project = project;
    }

    /// <summary>
    /// The collision types the project has, in the order they are preferred when only one can be displayed.
    /// </summary>
    public IEnumerable<HavokCollisionType> GetSupportedCollisionTypes()
    {
        yield return HavokCollisionType.Low;
        yield return HavokCollisionType.High;

        if (Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.AC6
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            yield return HavokCollisionType.FallProtection;
        }
    }

    public bool IsCollisionTypeVisible(HavokCollisionType type)
    {
        return type switch
        {
            HavokCollisionType.Low => CFG.Current.MapEditor.MapEditor_Display_Low_Collision,
            HavokCollisionType.High => CFG.Current.MapEditor.MapEditor_Display_High_Collision,
            HavokCollisionType.FallProtection => CFG.Current.MapEditor.MapEditor_Display_FallProtection_Collision,
            _ => false
        };
    }

    /// <summary>
    /// The collision types displayed for each collision part. Always holds at least one type.
    /// </summary>
    public List<HavokCollisionType> GetVisibleCollisionTypes()
    {
        var types = GetSupportedCollisionTypes().Where(IsCollisionTypeVisible).ToList();

        // A collision part always displays something, so it can still be seen and selected
        if (types.Count == 0)
            types.Add(HavokCollisionType.Low);

        return types;
    }

    /// <summary>
    /// The collision type used where only one can be displayed, e.g. object collision.
    /// </summary>
    public HavokCollisionType PrimaryCollisionType => GetVisibleCollisionTypes()[0];

    /// <summary>
    /// Shows or hides a collision type, then rebuilds the collision meshes. The last visible type can't be hidden.
    /// </summary>
    public void ToggleCollisionType(HavokCollisionType type)
    {
        var visible = !IsCollisionTypeVisible(type);

        if (!visible && GetVisibleCollisionTypes().Count <= 1)
            return;

        switch (type)
        {
            case HavokCollisionType.Low:
                CFG.Current.MapEditor.MapEditor_Display_Low_Collision = visible;
                break;
            case HavokCollisionType.High:
                CFG.Current.MapEditor.MapEditor_Display_High_Collision = visible;
                break;
            case HavokCollisionType.FallProtection:
                CFG.Current.MapEditor.MapEditor_Display_FallProtection_Collision = visible;
                break;
        }

        // The Model Editor displays a single type, which follows the one displayed here
        CFG.Current.Viewport.CurrentHavokCollisionType = PrimaryCollisionType;

        RefreshCollision();
    }

    /// <summary>
    /// Releases the read collision. ER, NR and AC6 collision is read again the next time it is asked for.
    /// </summary>
    public void Clear()
    {
        MapDocuments.Clear();
        ReadBinders.Clear();

        lock (TagContainers)
        {
            TagContainers.Clear();
        }
    }

    public void OnLoadMap(string mapId)
    {
        using var __scope = Profiler.TracyZoneAuto();
        if (!CFG.Current.MapEditor.MapEditor_ModelLoad_Collisions)
            return;

        // DES and DS1 keep each collision as a loose file in the map's folder
        if (IsLooseGame)
        {
            if (!MapCollisions.ContainsKey(mapId))
                MapCollisions.Add(mapId, new List<string>());

            ListLooseCollision(mapId);
        }

        // The viewport reads its own collision, so these are only listed here and read when they are first asked for
        if (IsListedGame)
        {
            if (!MapCollisions.ContainsKey(mapId))
                MapCollisions.Add(mapId, new List<string>());

            // Not every game has every type (DS3 has no fall protection), so a missing binder isn't reported
            foreach (var type in GetCollisionBinderTypes().Where(t => HasCollisionBinder(mapId, t)))
            {
                ListMapCollision(mapId, type);
            }
        }

        if (Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            if (!MapCollisions.ContainsKey(mapId))
                MapCollisions.Add(mapId, new List<string>());

            LoadTagMapCollision(mapId, "h");
            LoadTagMapCollision(mapId, "l");
        }
    }

    /// <summary>
    /// The games whose map collision binders are listed when a map loads and read when first asked for
    /// (MapDocuments): ER, NR, AC6, DB_NT, DS3, BB, DS1R, DS2 and DS2S. SDT's is read at load instead (TagContainers);
    /// DES and DS1 keep loose files (see IsLooseGame).
    /// </summary>
    private bool IsListedGame => Project.Descriptor.ProjectType is ProjectType.ER
        or ProjectType.NR
        or ProjectType.AC6
        or ProjectType.DB_NT
        or ProjectType.DS3
        or ProjectType.BB
        or ProjectType.DS1R
        or ProjectType.DS2
        or ProjectType.DS2S;

    /// <summary>
    /// DES and DS1 (PTDE) keep each map collision as a loose file, map/m10_01_00_00/h0029B1A10.hkx, read when first
    /// asked for and written back on its own.
    /// </summary>
    private bool IsLooseGame => Project.Descriptor.ProjectType is ProjectType.DES or ProjectType.DS1;

    /// <summary>DS1R's collision binders are BXF3; the other games' BXF4.</summary>
    private bool IsBxf3Game => Project.Descriptor.ProjectType is ProjectType.DS1R;

    /// <summary>
    /// The games of which only the collision files the Map Editor changed are written, so the rest keep their bytes:
    /// SDT (read at load for its walls), and the older games, whose files the Havok writer hasn't written before
    /// the Collision Editor (MoppSurvey's rebuild mode round-trips edited ones).
    /// </summary>
    private bool WritesOnlyModified => Project.Descriptor.ProjectType is ProjectType.SDT
        or ProjectType.BB
        or ProjectType.DES
        or ProjectType.DS1
        or ProjectType.DS1R
        or ProjectType.DS2
        or ProjectType.DS2S;

    /// <summary>
    /// The paths of a map's collision binder of one type. ER, NR and AC6 keep a map in its area's folder
    /// (map/m30/m30_00_00_00/h30_00_00_00.hkxbhd); DS3, SDT, BB, DS1R and DB_NT keep it in the map's own
    /// (map/m30_00_00_00/...); DS2 and DS2S keep every map's in model/map (model/map/h10_02_00_00.hkxbhd).
    /// </summary>
    private (string Bhd, string Bdt) GetBinderPaths(string mapId, string type)
    {
        var folder = Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S
            ? Path.Join("model", "map")
            : Project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.SDT or ProjectType.BB or ProjectType.DB_NT or ProjectType.DS1R
            ? Path.Join("map", mapId)
            : Path.Join("map", mapId.Substring(0, 3), mapId);

        return (Path.Join(folder, $"{type}{mapId.Substring(1)}.hkxbhd"), Path.Join(folder, $"{type}{mapId.Substring(1)}.hkxbdt"));
    }

    /// <summary>
    /// Collision files the Map Editor has changed or made, in the games that only write those (WritesOnlyModified).
    /// </summary>
    private readonly HashSet<string> ModifiedTagFiles = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>The project path of each loose collision file of DES and DS1, by file name.</summary>
    private readonly Dictionary<string, (string MapId, string Path)> LooseFiles = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Lists a DES or DS1 map's loose h and l collision files, without reading them.</summary>
    private void ListLooseCollision(string mapId)
    {
        try
        {
            foreach (var path in Project.VFS.FS.GetFileNamesWithExtensions(Path.Join("map", mapId), ".hkx"))
            {
                var name = Path.GetFileName(path);

                if (name.Length < 2 || char.ToLowerInvariant(name[0]) is not ('h' or 'l'))
                    continue;

                if (LooseFiles.TryAdd(name, (mapId, path)))
                {
                    CollisionBinders[name] = (mapId, char.ToLowerInvariant(name[0]).ToString());
                    MapCollisions[mapId].Add(name);
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", mapId), e);
        }
    }

    /// <summary>Reads one loose DES or DS1 collision file into MapDocuments.</summary>
    private void ReadLooseCollision(string fileName)
    {
        if (!LooseFiles.TryGetValue(fileName, out var entry))
            return;

        var profile = Havok.HavokProfile.FromGame(Project.Descriptor.ProjectType.ToString());

        try
        {
            var data = Project.VFS.FS.ReadFile(entry.Path);

            if (data == null)
                return;

            var bytes = DCX.Is(data.Value) ? DCX.Decompress(data.Value) : data.Value;
            MapDocuments.TryAdd(fileName, Havok.Files.HavokFile.Read(bytes.ToArray(), profile));
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKX", fileName), e);
        }
    }

    /// <summary>Writes the changed loose collision files of one type of a DES or DS1 map into the project.</summary>
    private bool SaveLooseCollision(string mapId, string type)
    {
        var success = true;

        foreach (var (name, entry) in LooseFiles.Where(e => e.Value.MapId == mapId).ToList())
        {
            if (!name.StartsWith(type, StringComparison.OrdinalIgnoreCase) || GetDocumentToSave(name) is not { } document)
                continue;

            try
            {
                Project.VFS.ProjectFS.WriteFile(entry.Path, Havok.Files.HavokFile.Write(document));
                ModifiedTagFiles.Remove(name);
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Serialize_HKX", name), ex);
                success = false;
            }
        }

        return success;
    }

    /// <summary>
    /// The editable document of a map collision file, read if it hasn't been: MapDocuments for the listed games,
    /// TagContainers for SDT. Null if the file isn't in a loaded map.
    /// </summary>
    public Havok.HavokDocument GetEditableDocument(string fileName)
    {
        return Project.Descriptor.ProjectType is ProjectType.SDT ? GetTagDocument(fileName) : GetMapDocument(fileName);
    }

    /// <summary>
    /// The editable document of a map collision file if it has been read, without reading it.
    /// </summary>
    public Havok.HavokDocument PeekEditableDocument(string fileName)
    {
        return Project.Descriptor.ProjectType is ProjectType.SDT
            ? GetTagDocument(fileName)
            : MapDocuments.GetValueOrDefault(fileName);
    }

    /// <summary>
    /// Marks a collision file as changed, so it is written when its binder is saved. Only the games that write just
    /// their changed files need it (WritesOnlyModified): the others write every read file of a binder.
    /// </summary>
    public void MarkModified(string fileName)
    {
        if (WritesOnlyModified)
            ModifiedTagFiles.Add(fileName);
    }

    /// <summary>The document of a file of a binder being saved, or null if it isn't to be written.</summary>
    private Havok.HavokDocument GetDocumentToSave(string fileName)
    {
        if (Project.Descriptor.ProjectType is ProjectType.SDT)
            return ModifiedTagFiles.Contains(fileName) ? GetTagDocument(fileName) : null;

        if (WritesOnlyModified && !ModifiedTagFiles.Contains(fileName))
            return null;

        return MapDocuments.GetValueOrDefault(fileName);
    }

    private static IEnumerable<string> GetCollisionBinderTypes()
    {
        yield return "h";
        yield return "l";
        yield return "f";
    }

    /// <summary>
    /// Gets the collision of an ER, NR or AC6 map, e.g. l30_00_00_00_000100.hkx.dcx. Its binder is read the first
    /// time one of its files is asked for. Null if the file isn't in a loaded map.
    /// </summary>
    public Havok.HavokDocument GetMapDocument(string fileName)
    {
        if (LooseFiles.ContainsKey(fileName))
        {
            // A loose file is read on its own
            if (ReadBinders.Add(fileName))
                ReadLooseCollision(fileName);
        }
        else if (CollisionBinders.TryGetValue(fileName, out var binder) &&
            ReadBinders.Add(GetBinderKey(binder.MapId, binder.Type)))
        {
            ReadMapCollision(binder.MapId, binder.Type);
        }

        return MapDocuments.GetValueOrDefault(fileName);
    }

    private static string GetBinderKey(string mapId, string type) => $"{mapId}:{type}";

    /// <summary>
    /// Opens the collision binder of one type of a map, from the project if it has its own copy.
    /// Null if the map has no binder of this type.
    /// </summary>
    private BinderReader OpenCollisionBinder(string mapId, string type)
    {
        var (bhdPath, bdtPath) = GetBinderPaths(mapId, type);

        if (!Project.VFS.FS.FileExists(bdtPath) || !Project.VFS.FS.FileExists(bhdPath))
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Find_HKXBND", bdtPath));
            return null;
        }

        var bdtData = Project.VFS.ProjectFS.FileExists(bdtPath)
            ? Project.VFS.ProjectFS.ReadFile(bdtPath)
            : Project.VFS.FS.ReadFile(bdtPath);
        var bhdData = Project.VFS.ProjectFS.FileExists(bhdPath)
            ? Project.VFS.ProjectFS.ReadFile(bhdPath)
            : Project.VFS.FS.ReadFile(bhdPath);

        if (bdtData == null || bhdData == null)
            return null;

        return IsBxf3Game
            ? new BXF3Reader((Memory<byte>)bhdData, (Memory<byte>)bdtData)
            : new BXF4Reader((Memory<byte>)bhdData, (Memory<byte>)bdtData);
    }

    /// <summary>
    /// A map's collision binder read for writing: its files, and how to write it back (BXF3 for DS1R, BXF4 otherwise).
    /// </summary>
    private (List<BinderFile> Files, Func<(byte[] Bhd, byte[] Bdt)> Write) ReadPackedBinder(Memory<byte> bhd, Memory<byte> bdt)
    {
        if (IsBxf3Game)
        {
            var bxf3 = BXF3.Read(bhd, bdt);
            return (bxf3.Files, () => { bxf3.Write(out byte[] h, out byte[] d); return (h, d); });
        }

        var bxf4 = BXF4.Read(bhd, bdt);
        return (bxf4.Files, () => { bxf4.Write(out byte[] h, out byte[] d); return (h, d); });
    }

    private static List<BinderFileHeader> GetCollisionFiles(BinderReader binder)
    {
        return binder.Files
            .Where(e => e.Name.Contains(".hkx.dcx") && e.Name.Split('\\').Length == 2)
            .ToList();
    }

    /// <summary>
    /// Lists the collision files in one binder of a map, without reading them.
    /// </summary>
    private void ListMapCollision(string mapId, string type)
    {
        var binderKey = GetBinderKey(mapId, type);

        try
        {
            using var binder = OpenCollisionBinder(mapId, type);

            if (binder == null)
                return;

            foreach (var file in GetCollisionFiles(binder))
            {
                var name = file.Name.Split('\\')[1];

                if (CollisionBinders.TryAdd(name, (mapId, type)))
                {
                    MapCollisions[mapId].Add(name);
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", binderKey), e);
        }
    }

    /// <summary>
    /// Reads the collision files in one binder of an ER, NR or AC6 map. These are tagfiles which refer to a
    /// compendium held in the same binder, Havok 2018 for ER and NR, Havok 2019 for AC6.
    /// </summary>
    private void ReadMapCollision(string mapId, string type)
    {
        using var __scope = Profiler.TracyZoneAuto();

        var profile = Havok.HavokProfile.FromGame(Project.Descriptor.ProjectType.ToString());

        if (profile == null)
            return;

        try
        {
            using var binder = OpenCollisionBinder(mapId, type);

            if (binder == null)
                return;

            // The binder reads its files through one position, so they are taken out here and then read in
            // parallel, as they don't depend on each other
            var compendium = HavokCompendiumSource.Find(binder);
            var files = GetCollisionFiles(binder)
                .Select(file => (Name: file.Name.Split('\\')[1], Bytes: binder.ReadFile(file)))
                .ToList();

            var documents = new Havok.HavokDocument[files.Count];

            Parallel.For(0, files.Count, i =>
            {
                try
                {
                    var bytes = DCX.Is(files[i].Bytes) ? DCX.Decompress(files[i].Bytes) : files[i].Bytes;

                    documents[i] = Havok.Files.HavokFile.Read(bytes.ToArray(), profile, compendium?.Unified(profile));
                }
                catch (Exception ex)
                {
                    Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKX", files[i].Name), ex);
                }
            });

            for (int i = 0; i < files.Count; i++)
            {
                if (documents[i] != null)
                {
                    MapDocuments.TryAdd(files[i].Name, documents[i]);
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", GetBinderKey(mapId, type)), e);
        }
    }

    /// <summary>
    /// Gets the collision of a Sekiro map, e.g. l10_00_00_00_000100.hkx.dcx. Null if it isn't loaded.
    /// </summary>
    public Havok.HavokDocument GetTagDocument(string fileName)
    {
        lock (TagContainers)
        {
            return TagContainers.GetValueOrDefault(fileName);
        }
    }

    /// <summary>
    /// Reads the collision of a Sekiro map. These are tagfiles that refer to a compendium held in the same binder.
    /// The files don't depend on each other, so they are read in parallel.
    /// </summary>
    private void LoadTagMapCollision(string mapId, string type)
    {
        using var __scope = Profiler.TracyZoneAuto();

        var bdtPath = Path.Join("map", mapId, $"{type}{mapId.Substring(1)}.hkxbdt");
        var bhdPath = Path.Join("map", mapId, $"{type}{mapId.Substring(1)}.hkxbhd");

        if (!Project.VFS.FS.FileExists(bdtPath) || !Project.VFS.FS.FileExists(bhdPath))
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Find_HKXBND", bdtPath));
            return;
        }

        try
        {
            var bdtData = Project.VFS.FS.ReadFile(bdtPath);
            var bhdData = Project.VFS.FS.ReadFile(bhdPath);

            if (bdtData == null || bhdData == null)
                return;

            using var packedBinder = BXF4.Read((Memory<byte>)bhdData, (Memory<byte>)bdtData);

            var profile = Havok.HavokProfile.SDT;
            Havok.HavokCompendium compendium = null;

            var compendiumFile = packedBinder.Files.FirstOrDefault(e => e.Name.Contains(".compendium"));
            if (compendiumFile != null)
            {
                compendium = Havok.Files.HavokFile.ReadCompendium(DCX.Decompress(compendiumFile.Bytes).ToArray(), profile);
            }

            var files = packedBinder.Files
                .Where(e => e.Name.Contains(".hkx.dcx") && e.Name.Split('\\').Length == 2)
                .ToList();

            Parallel.ForEach(files, file =>
            {
                var name = file.Name.Split('\\')[1];

                try
                {
                    var fileBytes = DCX.Decompress(file.Bytes).ToArray();
                    var container = Havok.Files.HavokFile.Read(fileBytes, profile, compendium);

                    lock (TagContainers)
                    {
                        if (TagContainers.TryAdd(name, container))
                        {
                            MapCollisions[mapId].Add(name);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKX", name), ex);
                }
            });
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", bdtPath), e);
        }
    }

    public void OnUnloadMap(string mapId)
    {
        // Always release, even if collision loading was toggled off after this map was loaded,
        // so a later reload reads the files again instead of reusing stale (possibly edited) containers
        if (!MapCollisions.TryGetValue(mapId, out var collisionNames))
            return;

        foreach (var name in collisionNames)
        {
            MapDocuments.Remove(name);
            CollisionBinders.Remove(name);
            NewFiles.Remove(name);
            ModifiedTagFiles.Remove(name);
            LooseFiles.Remove(name);
            ReadBinders.Remove(name);

            lock (TagContainers)
            {
                TagContainers.Remove(name);
            }
        }

        foreach (var type in GetCollisionBinderTypes())
        {
            ReadBinders.Remove(GetBinderKey(mapId, type));
        }

        MapCollisions.Remove(mapId);

        // Read again on the next load, which no longer has the removed files
        RemovedResources.Remove(mapId);
    }

    public void RefreshCollision()
    {
        foreach(var entry in Project.Handler.MapData.PrimaryBank.Maps)
        {
            if(entry.Value.MapContainer != null)
            {
                foreach(var ent in entry.Value.MapContainer.Objects)
                {
                    if(EntityHelper.IsPartCollision(ent) || EntityHelper.IsPartConnectCollision(ent))
                    {
                        if (ent is MsbEntity msbEnt)
                        {
                            msbEnt.AssignDrawable();
                        }
                        ent.UpdateRenderModel();
                    }
                }
            }
        }

        RefreshObjectCollision();
    }

    /// <summary>
    /// Object collision is only read while it is displayed, so it has to be picked up when the filter
    /// is turned on. Checked here as the filter can be changed from several places (e.g. the presets).
    /// </summary>
    public void UpdateObjectCollision(RenderFilter filter)
    {
        var visible = filter.HasFlag(RenderFilter.ObjectCollision);

        if (visible && !ObjectCollisionVisible)
        {
            RefreshObjectCollision();
        }

        ObjectCollisionVisible = visible;
    }

    private void RefreshObjectCollision()
    {
        foreach (var entry in Project.Handler.MapData.PrimaryBank.Maps)
        {
            if (entry.Value.MapContainer != null)
            {
                foreach (var ent in entry.Value.MapContainer.Objects)
                {
                    // Entities still being set up get their collision along with the rest of their drawable
                    if (ent is MsbEntity { SetupRenderMesh: true } msbEnt)
                    {
                        msbEnt.AssignObjectCollisionDrawable();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Collision files made in the Map Editor that a binder may not have yet, keyed by file name: SaveMapCollision
    /// adds them to their binder.
    /// </summary>
    private readonly Dictionary<string, (string MapId, string Type)> NewFiles = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Reads a file of one binder of an ER, NR or AC6 map afresh, to base a new collision on: the first whose
    /// document has a single body, which the accept check takes. Read with the binder's compendium, so the new file
    /// refers to it as the binder's other files do. Null if the binder has no such file.
    /// </summary>
    public Havok.HavokDocument ReadTemplateDocument(string mapId, string type, Func<Havok.HavokDocument, bool> accept)
    {
        var profile = Havok.HavokProfile.FromGame(Project.Descriptor.ProjectType.ToString());

        if (profile == null)
            return null;

        // DES and DS1: a fresh read of a loose file of the type
        if (IsLooseGame)
        {
            foreach (var (name, entry) in LooseFiles.Where(e => e.Value.MapId == mapId && e.Key.StartsWith(type, StringComparison.OrdinalIgnoreCase)).ToList())
            {
                try
                {
                    var data = Project.VFS.FS.ReadFile(entry.Path);

                    if (data == null)
                        continue;

                    var bytes = DCX.Is(data.Value) ? DCX.Decompress(data.Value) : data.Value;
                    var document = Havok.Files.HavokFile.Read(bytes.ToArray(), profile);

                    if (accept(document))
                        return document;
                }
                catch (Exception)
                {
                    // Files that can't be read are skipped: any readable one will do
                }
            }

            return null;
        }

        try
        {
            using var binder = OpenCollisionBinder(mapId, type);

            if (binder == null)
                return null;

            var compendium = HavokCompendiumSource.Find(binder);

            foreach (var file in GetCollisionFiles(binder))
            {
                try
                {
                    var bytes = binder.ReadFile(file);
                    bytes = DCX.Is(bytes) ? DCX.Decompress(bytes) : bytes;

                    var document = Havok.Files.HavokFile.Read(bytes.ToArray(), profile, compendium?.Unified(profile));

                    if (accept(document))
                        return document;
                }
                catch (Exception)
                {
                    // Files that can't be read are skipped: any readable one will do
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", GetBinderKey(mapId, type)), e);
        }

        return null;
    }

    /// <summary>
    /// Whether a map's binders list a collision file of this name, of any type.
    /// </summary>
    public bool HasMapCollision(string mapId, string fileName)
    {
        return MapCollisions.TryGetValue(mapId, out var names)
            && names.Any(n => string.Equals(n, fileName, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Whether a map has a collision binder of a type (h, l or f).
    /// </summary>
    public bool HasCollisionBinder(string mapId, string type)
    {
        // DES and DS1 have no binders: a type is there if the map has a loose file of it
        if (IsLooseGame)
            return LooseFiles.Any(e => e.Value.MapId == mapId && e.Key.StartsWith(type, StringComparison.OrdinalIgnoreCase));

        var (bhdPath, bdtPath) = GetBinderPaths(mapId, type);

        return Project.VFS.FS.FileExists(bdtPath) && Project.VFS.FS.FileExists(bhdPath);
    }

    /// <summary>
    /// Adds a new collision file to a map, to be written into its binder by SaveMapCollision. It is listed and held as
    /// the files read from the binder are.
    /// </summary>
    public void AddMapCollision(string mapId, string type, string fileName, Havok.HavokDocument document)
    {
        if (!MapCollisions.ContainsKey(mapId))
            MapCollisions.Add(mapId, new List<string>());

        if (!MapCollisions[mapId].Contains(fileName, StringComparer.OrdinalIgnoreCase))
            MapCollisions[mapId].Add(fileName);

        CollisionBinders[fileName] = (mapId, type);
        NewFiles[fileName] = (mapId, type);

        // A file made again after it was removed is drawn again
        if (RemovedResources.TryGetValue(mapId, out var removedNames))
            removedNames.Remove(ResourceName.Normalize(fileName));

        // Sekiro's collision is held as it is read at load, where the walls and viewport find it
        if (Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            lock (TagContainers)
            {
                TagContainers[fileName] = document;
            }

            ModifiedTagFiles.Add(fileName);
        }
        else
        {
            MapDocuments[fileName] = document;

            if (WritesOnlyModified)
                ModifiedTagFiles.Add(fileName);

            // A loose file goes beside the map's others
            if (IsLooseGame)
            {
                LooseFiles[fileName] = (mapId, Path.Join("map", mapId, fileName));
                ReadBinders.Add(fileName);
                NewFiles.Remove(fileName);
            }
        }
    }

    /// <summary>
    /// Adds the new collision files of a binder that it doesn't have yet, as its other collision files are stored:
    /// in the same folder of the binder, with their flags and compression, and the next free ID.
    /// </summary>
    private bool AddNewFiles(List<BinderFile> binderFiles, string mapId, string type, ref bool anyWritten)
    {
        var success = true;

        var pending = NewFiles
            .Where(e => e.Value.MapId == mapId && e.Value.Type == type)
            .Select(e => e.Key)
            .ToList();

        if (pending.Count == 0)
            return true;

        var existing = binderFiles
            .Where(f => f.Name != null && f.Name.Contains(".hkx.dcx") && f.Name.Split('\\').Length == 2)
            .ToList();

        var sample = existing.FirstOrDefault();

        if (sample == null)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Write_HKXBND", GetBinderKey(mapId, type)));
            return false;
        }

        var folder = sample.Name.Split('\\')[0];
        DCX.Decompress(sample.Bytes, out DCX.Type compression);

        foreach (var name in pending)
        {
            // Written by the loop over the binder's files once it has it
            if (existing.Any(f => string.Equals(f.Name.Split('\\')[1], name, StringComparison.OrdinalIgnoreCase)))
            {
                NewFiles.Remove(name);
                continue;
            }

            if (GetDocumentToSave(name) is not { } document)
                continue;

            try
            {
                var bytes = DCX.Compress(Havok.Files.HavokFile.Write(document), compression);
                var id = binderFiles.Count == 0 ? 0 : binderFiles.Max(f => f.ID) + 1;

                binderFiles.Add(new BinderFile(sample.Flags, id, $"{folder}\\{name}", bytes)
                {
                    CompressionType = sample.CompressionType
                });

                NewFiles.Remove(name);
                ModifiedTagFiles.Remove(name);
                anyWritten = true;
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Serialize_HKX", name), ex);
                success = false;
            }
        }

        return success;
    }

    /// <summary>
    /// The collision file names listed for a map, of every type (h, l and f). Empty if the map isn't loaded.
    /// </summary>
    public IReadOnlyList<string> GetMapCollisionNames(string mapId)
    {
        return MapCollisions.TryGetValue(mapId, out var names) ? names.ToList() : new List<string>();
    }

    /// <summary>The collision file names of each vanilla binder (mapId:type), read once.</summary>
    private readonly Dictionary<string, HashSet<string>> VanillaCollisionNames = new();

    /// <summary>
    /// Whether a map collision file was added by the user: made in this session, or in the project's binder but not
    /// the game's own. Survives a save and reload, as the vanilla binder is compared. Also true for a file changed
    /// in this session (in the games that track that).
    /// </summary>
    public bool IsAddedOrChangedCollision(string mapId, string fileName)
    {
        if (NewFiles.ContainsKey(fileName) || ModifiedTagFiles.Contains(fileName))
            return true;

        if (!CollisionBinders.TryGetValue(fileName, out var binder) || IsLooseGame)
            return false;

        var key = GetBinderKey(binder.MapId, binder.Type);
        if (!VanillaCollisionNames.TryGetValue(key, out var vanilla))
        {
            vanilla = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var (bhdPath, bdtPath) = GetBinderPaths(binder.MapId, binder.Type);
                if (Project.VFS.VanillaFS.FileExists(bhdPath) && Project.VFS.VanillaFS.FileExists(bdtPath))
                {
                    var bhd = Project.VFS.VanillaFS.ReadFile(bhdPath);
                    var bdt = Project.VFS.VanillaFS.ReadFile(bdtPath);
                    if (bhd != null && bdt != null)
                    {
                        using BinderReader reader = IsBxf3Game
                            ? new BXF3Reader((Memory<byte>)bhd, (Memory<byte>)bdt)
                            : new BXF4Reader((Memory<byte>)bhd, (Memory<byte>)bdt);
                        foreach (var file in GetCollisionFiles(reader))
                            vanilla.Add(file.Name.Split('\\')[1]);
                    }
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Read_HKXBND", key), e);
            }
            VanillaCollisionNames[key] = vanilla;
        }

        // A map with no vanilla binder at all (a new map): every file is the user's
        return !vanilla.Contains(fileName);
    }

    /// <summary>
    /// Removes collision files from a map's binders and writes the binders that changed into the project, then drops
    /// them from what this bank holds. Files that were only made in the Map Editor and not written yet are just
    /// dropped. Returns whether every binder that needed writing was written; removed is how many files went.
    /// </summary>
    public bool RemoveMapCollision(string mapId, IReadOnlyCollection<string> fileNames, out int removed)
    {
        removed = 0;

        var targets = new HashSet<string>(fileNames, StringComparer.OrdinalIgnoreCase);

        if (targets.Count == 0)
            return true;

        var success = true;
        var gone = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var type in GetCollisionBinderTypes())
        {
            var (bhdPath, bdtPath) = GetBinderPaths(mapId, type);

            if (!Project.VFS.FS.FileExists(bdtPath) || !Project.VFS.FS.FileExists(bhdPath))
                continue;

            try
            {
                // The project's copy first, so the files kept keep any earlier changes
                var bdtData = Project.VFS.ProjectFS.FileExists(bdtPath)
                    ? Project.VFS.ProjectFS.ReadFile(bdtPath)
                    : Project.VFS.FS.ReadFile(bdtPath);
                var bhdData = Project.VFS.ProjectFS.FileExists(bhdPath)
                    ? Project.VFS.ProjectFS.ReadFile(bhdPath)
                    : Project.VFS.FS.ReadFile(bhdPath);

                if (bdtData == null || bhdData == null)
                    continue;

                var packedBinder = ReadPackedBinder((Memory<byte>)bhdData, (Memory<byte>)bdtData);

                // Only collision files: the compendium and anything else in the binder stay
                var toRemove = packedBinder.Files
                    .Where(f => f.Name != null && f.Name.Contains(".hkx.dcx"))
                    .Where(f => f.Name.Split('\\') is { Length: 2 } parts && targets.Contains(parts[1]))
                    .ToList();

                if (toRemove.Count == 0)
                    continue;

                // A binder left with no collision file can't take new ones (AddNewFiles copies an existing one's
                // folder and flags), so its last file is kept
                if (toRemove.Count == packedBinder.Files.Count(f => f.Name != null && f.Name.Contains(".hkx.dcx") && f.Name.Split('\\').Length == 2))
                {
                    var kept = toRemove[0];
                    toRemove.RemoveAt(0);
                    Smithbox.Log(this, LOC.Get("MAP_CollisionEditor_Cleanup_Kept_Last", kept.Name.Split('\\')[1], GetBinderKey(mapId, type)));

                    if (toRemove.Count == 0)
                        continue;
                }

                foreach (var file in toRemove)
                {
                    packedBinder.Files.Remove(file);
                    gone.Add(file.Name.Split('\\')[1]);
                    Smithbox.Log(this, LOC.Get("MAP_CollisionEditor_Cleanup_Removed_File", file.Name.Split('\\')[1], GetBinderKey(mapId, type)));
                }

                var (newBhdBytes, newBdtBytes) = packedBinder.Write();

                Project.VFS.ProjectFS.WriteFile(bhdPath, newBhdBytes);
                Project.VFS.ProjectFS.WriteFile(bdtPath, newBdtBytes);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Write_HKXBND", bdtPath), e);
                success = false;
            }
        }

        // Made in the Map Editor and not in a binder yet: nothing to write, only to forget
        foreach (var name in targets.Where(n => NewFiles.TryGetValue(n, out var entry) && entry.MapId == mapId))
            gone.Add(name);

        foreach (var name in gone)
        {
            MapDocuments.Remove(name);
            CollisionBinders.Remove(name);
            NewFiles.Remove(name);
            ModifiedTagFiles.Remove(name);

            lock (TagContainers)
            {
                TagContainers.Remove(name);
            }

            if (MapCollisions.TryGetValue(mapId, out var names))
                names.RemoveAll(n => string.Equals(n, name, StringComparison.OrdinalIgnoreCase));
        }

        // The viewport's pool may still hold the removed files' meshes, so the parts stop drawing them
        foreach (var name in gone)
        {
            if (!RemovedResources.TryGetValue(mapId, out var set))
                RemovedResources[mapId] = set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            set.Add(ResourceName.Normalize(name));
        }

        removed = gone.Count;
        return success;
    }

    /// <summary>
    /// The resource names (ResourceName.Normalize) of the collision files removed from each map since it was loaded.
    /// The viewport's resource pool can still hold their meshes, so collision parts don't draw them.
    /// </summary>
    private readonly Dictionary<string, HashSet<string>> RemovedResources = new();

    /// <summary>Whether a collision resource is of a file that was removed from its map's binders.</summary>
    public bool IsRemovedCollision(string resourceName)
    {
        if (string.IsNullOrEmpty(resourceName))
            return false;

        foreach (var set in RemovedResources.Values)
        {
            if (set.Contains(resourceName))
                return true;
        }

        return false;
    }

    public bool SaveMapCollisionFiles(string mapId)
    {
        var success = true;

        foreach (var type in GetCollisionBinderTypes())
        {
            success &= SaveMapCollision(mapId, type);
        }

        return success;
    }

    /// <summary>
    /// Writes the loaded collision of one binder of an ER, NR or AC6 map back into it. Each file is written in the form
    /// it was read (referring to the binder's compendium if it did) and keeps its compression. Files that weren't read
    /// keep their bytes.
    /// </summary>
    public bool SaveMapCollision(string mapId, string type)
    {
        if (IsLooseGame)
            return SaveLooseCollision(mapId, type);

        var (bhdPath, bdtPath) = GetBinderPaths(mapId, type);

        // Not every map has every collision type, so a missing binder is not a failure
        if (!Project.VFS.FS.FileExists(bdtPath) || !Project.VFS.FS.FileExists(bhdPath))
            return true;

        try
        {
            // The project's copy first, so entries this bank doesn't hold keep any earlier changes
            var bdtData = Project.VFS.ProjectFS.FileExists(bdtPath)
                ? Project.VFS.ProjectFS.ReadFile(bdtPath)
                : Project.VFS.FS.ReadFile(bdtPath);
            var bhdData = Project.VFS.ProjectFS.FileExists(bhdPath)
                ? Project.VFS.ProjectFS.ReadFile(bhdPath)
                : Project.VFS.FS.ReadFile(bhdPath);

            if (bdtData == null || bhdData == null)
                return true;

            var packedBinder = ReadPackedBinder((Memory<byte>)bhdData, (Memory<byte>)bdtData);

            var success = true;
            var anyWritten = false;

            foreach (var file in packedBinder.Files)
            {
                var parts = file.Name.Split('\\');

                if (parts.Length != 2 || !file.Name.Contains(".hkx.dcx"))
                    continue;

                var name = parts[1];

                if (GetDocumentToSave(name) is not { } document)
                    continue;

                try
                {
                    // Keep the compression of the original file
                    DCX.Decompress(file.Bytes, out DCX.Type compression);

                    file.Bytes = DCX.Compress(Havok.Files.HavokFile.Write(document), compression);
                    ModifiedTagFiles.Remove(name);
                    anyWritten = true;
                }
                catch (Exception ex)
                {
                    Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Serialize_HKX", name), ex);
                    success = false;
                }
            }

            success &= AddNewFiles(packedBinder.Files, mapId, type, ref anyWritten);

            if (!anyWritten)
                return success;

            var (newBhdBytes, newBdtBytes) = packedBinder.Write();

            Project.VFS.ProjectFS.WriteFile(bhdPath, newBhdBytes);
            Project.VFS.ProjectFS.WriteFile(bdtPath, newBdtBytes);

            return success;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MAP_Data_Failed_Write_HKXBND", bdtPath), e);
            return false;
        }
    }
}
