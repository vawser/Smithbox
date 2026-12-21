#nullable enable annotations
using Andre.IO.VFS;
using Havok;
using Havok.Files;
using Havok.Shared;
using SoulsFormats;
using StudioCore.Editors.Common;

namespace StudioCore.Editors.HavokEditor;

public class HavokBank : IDisposable
{
    public ProjectEntry Project;

    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> AnimationBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> BehaviorBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> CharacterBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> CutsceneBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> NavmeshBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> PartBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> RumbleBank = new();

    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> MapCollisionBank = new();
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> AssetCollisionBank = new();

    /// <summary>
    /// The files that must not be unloaded or replaced: those in the undo/redo history (otherwise an undo would
    /// change a discarded copy instead of the displayed file) and those selected in a view (so its panels stay valid).
    /// </summary>
    public Func<HashSet<HavokFileWrapper>> GetPinnedWrappers;

    /// <summary>
    /// The binders whose file actions are in an undo/redo history. They keep their working binder and wrappers,
    /// so undoing a file action restores the binder the history refers to.
    /// </summary>
    public Func<HashSet<FileDictionaryEntry>> GetPinnedBinders;

    /// <summary>
    /// Runs a change to a binder's file list while keeping every view's selection on the same files
    /// (set by the editor screen, which knows the views)
    /// </summary>
    public Action<FileDictionaryEntry, Action> PreserveSelections;

    /// <summary>
    /// Whether Save also writes the selected file when it has no changes (the owning editor's setting)
    /// </summary>
    public Func<bool> AllowUnmodifiedSave = () => CFG.Current.HavokEditor.HavokEditor_Allow_Unmodified_Save;

    /// <summary>
    /// The in-memory copy of each binder that file actions have touched. File actions change it instead of
    /// the file on disk, and loading, copying and saving read from it, so staged changes behave like saved ones.
    /// </summary>
    private readonly Dictionary<FileDictionaryEntry, IBinder> WorkingBinders = new();

    /// <summary>
    /// The binders whose file list or stored bytes differ from disk (file actions not yet saved)
    /// </summary>
    private readonly Dictionary<FileDictionaryEntry, EditState> StagedBinders = new();

    private bool IsStaged(FileDictionaryEntry fileEntry) =>
        StagedBinders.TryGetValue(fileEntry, out var state) && state.IsDirty;

    public HavokBank(ProjectEntry project)
    {
        Project = project;
    }

    public async Task<bool> Setup()
    {
        await Task.Yield();

        return true;
    }

    #region Banks
    /// <summary>
    /// Get the bank that holds the files for the passed category
    /// </summary>
    public Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> GetBank(HavokCategoryMode category)
    {
        return category switch
        {
            HavokCategoryMode.Animation => AnimationBank,
            HavokCategoryMode.Behavior => BehaviorBank,
            HavokCategoryMode.Character => CharacterBank,
            HavokCategoryMode.Map_Collision => MapCollisionBank,
            HavokCategoryMode.Asset_Collision => AssetCollisionBank,
            HavokCategoryMode.Navmesh => NavmeshBank,
            HavokCategoryMode.Cutscene => CutsceneBank,
            HavokCategoryMode.Part_Collidable => PartBank,
            HavokCategoryMode.Rumble => RumbleBank,
            _ => null
        };
    }

    /// <summary>
    /// Whether the files for the passed category are stored in a BXF (BHD + BDT) container
    /// </summary>
    public bool IsCombinedCategory(HavokCategoryMode category)
    {
        return category is HavokCategoryMode.Map_Collision;
    }

    /// <summary>
    /// Get the wrapper for the passed file, or null if it is not in the bank
    /// </summary>
    public HavokFileWrapper GetFileWrapper(HavokCategoryMode category, FileDictionaryEntry fileEntry, string internalFilePath)
    {
        var bankDict = GetBank(category);

        if (bankDict == null || fileEntry == null || internalFilePath == null)
            return null;

        if (!bankDict.TryGetValue(fileEntry, out var files))
            return null;

        if (!files.TryGetValue(internalFilePath, out var fileWrapper))
            return null;

        return fileWrapper;
    }

    /// <summary>
    /// Whether any of the files within the passed binder have been modified, or the binder has staged file actions
    /// </summary>
    public bool IsBinderDirty(Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict, FileDictionaryEntry fileEntry)
    {
        if (fileEntry == null || !bankDict.TryGetValue(fileEntry, out var files))
            return false;

        return IsBinderDirty(fileEntry, files);
    }

    private bool IsBinderDirty(FileDictionaryEntry fileEntry, Dictionary<string, HavokFileWrapper> files)
    {
        return IsStaged(fileEntry) || files.Values.Any(e => e.IsDirty);
    }

    // ---- vanilla comparison of the files inside a binder (the file list's colours)

    // Per binder: each entry's status (by entry name), worked out in the background from the saved project binder
    // and the game's; dropped when the binder is saved. Null while the compare runs.
    private readonly System.Collections.Concurrent.ConcurrentDictionary<FileDictionaryEntry, Dictionary<string, VanillaStatus>?> EntryStatuses = new();

    /// <summary>
    /// The saved binder against the game's: for a BXF, Modified when either the header or the data file differs
    /// </summary>
    public VanillaStatus BinderStatus(FileDictionaryEntry binderEntry, bool isCombined)
    {
        var status = Project.VFS.FileStatus(binderEntry.Path);

        if (isCombined && !IsLooseFile(binderEntry) && status == VanillaStatus.Unchanged &&
            Project.VFS.FileStatus(GetBdtPath(binderEntry.Path)) == VanillaStatus.Modified)
            return VanillaStatus.Modified;

        return status;
    }

    /// <summary>
    /// How a saved file inside a binder compares with the game's entry of the same name: every file of an added
    /// binder is Added, of an unchanged binder Unchanged; in a modified binder, Added when the game's binder lacks the
    /// entry, Modified when its bytes differ. None while the binders are being compared.
    /// </summary>
    public VanillaStatus EntryStatus(FileDictionaryEntry binderEntry, bool isCombined, string entryName)
    {
        if (binderEntry == null)
            return VanillaStatus.None;

        var binder = BinderStatus(binderEntry, isCombined);

        if (binder != VanillaStatus.Modified)
            return binder;

        if (!EntryStatuses.TryGetValue(binderEntry, out var statuses))
        {
            if (EntryStatuses.TryAdd(binderEntry, null))
                Task.Run(() => CompareEntries(binderEntry, isCombined));
            return VanillaStatus.None;
        }

        if (statuses == null)
            return VanillaStatus.None;

        return statuses.TryGetValue(entryName, out var status) ? status : VanillaStatus.None;
    }

    private void CompareEntries(FileDictionaryEntry binderEntry, bool isCombined)
    {
        var statuses = new Dictionary<string, VanillaStatus>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var vanillaFS = Project.VFS.VanillaFS;
            var project = ReadContainer(binderEntry, isCombined);
            var vanilla = ReadContainer(binderEntry, isCombined, p => vanillaFS.FileExists(p) ? vanillaFS.ReadFile(p) : null);

            var vanillaBytes = new Dictionary<string, Memory<byte>>(StringComparer.OrdinalIgnoreCase);
            if (vanilla != null)
            {
                foreach (var f in vanilla.Files)
                    vanillaBytes.TryAdd(f.Name, f.Bytes);
            }

            if (project != null)
            {
                foreach (var f in project.Files)
                {
                    statuses[f.Name] = !vanillaBytes.TryGetValue(f.Name, out var original) ? VanillaStatus.Added
                        : f.Bytes.Span.SequenceEqual(original.Span) ? VanillaStatus.Unchanged
                        : VanillaStatus.Modified;
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, $"Failed to compare {binderEntry.Path} with the game's copy", StudioCore.Logger.LogPriority.Low, e);
        }

        EntryStatuses[binderEntry] = statuses;
    }

    /// <summary>
    /// Find where a wrapper is in the bank: its category, binder and file name. False if it isn't in the bank.
    /// </summary>
    public bool FindWrapper(HavokFileWrapper wrapper, out HavokCategoryMode category, out FileDictionaryEntry binderEntry, out string filePath)
    {
        foreach (var curCategory in Enum.GetValues<HavokCategoryMode>())
        {
            var bankDict = GetBank(curCategory);

            if (bankDict == null)
                continue;

            foreach (var (entry, files) in bankDict)
            {
                if (files.TryGetValue(wrapper.Key, out var current) && current == wrapper)
                {
                    category = curCategory;
                    binderEntry = entry;
                    filePath = wrapper.Key;
                    return true;
                }
            }
        }

        category = HavokCategoryMode.None;
        binderEntry = null;
        filePath = null;
        return false;
    }

    /// <summary>
    /// Find the category of a binder in the bank. False if it isn't in the bank. A binder can be in two banks (a
    /// Bloodborne anibnd is in Animation and Behavior): the preferred category wins when it holds the binder.
    /// </summary>
    public bool FindBinder(FileDictionaryEntry binderEntry, out HavokCategoryMode category,
        HavokCategoryMode preferred = HavokCategoryMode.None)
    {
        if (preferred != HavokCategoryMode.None && GetBank(preferred) is { } preferredBank && preferredBank.ContainsKey(binderEntry))
        {
            category = preferred;
            return true;
        }

        foreach (var curCategory in Enum.GetValues<HavokCategoryMode>())
        {
            var bankDict = GetBank(curCategory);

            if (bankDict != null && bankDict.ContainsKey(binderEntry))
            {
                category = curCategory;
                return true;
            }
        }

        category = HavokCategoryMode.None;
        return false;
    }

    /// <summary>
    /// Whether the binder has file actions (paste, delete, rename...) that haven't been saved
    /// </summary>
    public bool HasStagedChanges(FileDictionaryEntry fileEntry)
    {
        return fileEntry != null && IsStaged(fileEntry);
    }

    /// <summary>
    /// The binder and internal paths of the files with unsaved changes, for the unsaved changes prompt. Only the
    /// loaded files, as those are the ones SaveBinder writes.
    /// </summary>
    public List<string> GetDirtyFiles()
    {
        var result = new List<string>();

        foreach (var category in Enum.GetValues<HavokCategoryMode>())
        {
            var bankDict = GetBank(category);

            if (bankDict == null)
                continue;

            foreach (var (fileEntry, files) in bankDict)
            {
                // Staged file actions are saved with the binder too
                if (IsStaged(fileEntry))
                    result.Add($"{fileEntry.Path} : {LOC.Get("HAVOK_Data_Unsaved_File_Actions")}");

                foreach (var (path, wrapper) in files)
                {
                    if (wrapper.IsDirty && wrapper.IsLoaded())
                        result.Add($"{fileEntry.Path} : {path}");
                }
            }
        }

        return result.OrderBy(e => e).ToList();
    }
    #endregion

    #region Populate
    public void PopulateAnimationBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(AnimationBank, entry, false, clearCache);
    }

    public void PopulateBehaviorBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        // A Bloodborne anibnd also holds its clips (hkx/aNNN/*.hkx) and TAEs: list only its graph files
        Func<string, bool> include = entry.Extension == "anibnd" ? IsAnibndGraphFile : null;
        PopulateFiles(BehaviorBank, entry, false, clearCache, include);
    }

    /// <summary>
    /// A graph file of a Bloodborne anibnd: Export/Behaviors/*.hkx, Export/Characters/*.hkx or Export/cNNNN.hkx,
    /// not a clip (chr/cNNNN/hkx/aNNN/*.hkx) or a TAE
    /// </summary>
    public static bool IsAnibndGraphFile(string path)
    {
        var name = "/" + path.Replace('\\', '/');
        return name.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase)
            && !name.Contains("/hkx/", StringComparison.OrdinalIgnoreCase);
    }

    public void PopulateCharacterBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(CharacterBank, entry, false, clearCache);
    }

    public void PopulateNavmeshBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(NavmeshBank, entry, false, clearCache);
    }

    public void PopulateCutsceneBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(CutsceneBank, entry, false, clearCache);
    }

    public void PopulatePartBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(PartBank, entry, false, clearCache);
    }

    public void PopulateRumbleBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(RumbleBank, entry, false, clearCache);
    }

    public void PopulateMapCollisionBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(MapCollisionBank, entry, true, clearCache);
    }

    public void PopulateAssetCollisionBank(FileDictionaryEntry entry, bool clearCache = false)
    {
        PopulateFiles(AssetCollisionBank, entry, false, clearCache);
    }
    #endregion

    #region Load
    public void LoadAnimationFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(AnimationBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Animation_HKX",
            "HAVOK_Data_Failed_to_Read_Animation_Binder_File");
    }

    public void LoadBehaviorFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(BehaviorBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Behavior_HKX",
            "HAVOK_Data_Failed_to_Read_Behavior_Binder_File");
    }

    public void LoadCharacterFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(CharacterBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Character_HKX",
            "HAVOK_Data_Failed_to_Read_Character_Binder_File");
    }

    public void LoadCutsceneFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(CutsceneBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Cutscene_HKX",
            "HAVOK_Data_Failed_to_Read_Cutscene_Binder_File");
    }

    public void LoadNavmeshFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(NavmeshBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Navmesh_HKX",
            "HAVOK_Data_Failed_to_Read_Navmesh_Binder_File");
    }

    public void LoadPartFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(PartBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Part_HKX",
            "HAVOK_Data_Failed_to_Read_Part_Binder_File");
    }

    public void LoadRumbleFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(RumbleBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Rumble_HKX",
            "HAVOK_Data_Failed_to_Read_Rumble_Binder_File");
    }

    public void LoadMapCollisionFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(MapCollisionBank, fileEntry, internalFilePath, true,
            "HAVOK_Data_Failed_to_Read_Collision_HKX",
            "HAVOK_Data_Failed_to_Read_Collision_Binder_File");
    }

    public void LoadAssetCollisionFile(FileDictionaryEntry fileEntry, string internalFilePath)
    {
        LoadHavokFile(AssetCollisionBank, fileEntry, internalFilePath, false,
            "HAVOK_Data_Failed_to_Read_Collision_HKX",
            "HAVOK_Data_Failed_to_Read_Collision_Binder_File");
    }
    #endregion

    #region Save
    /// <summary>Compresses and writes the saved binders in the background (ER's player animations take 9 seconds)</summary>
    public BackgroundSave Saves { get; } = new();

    /// <summary>
    /// Save the modified files within the passed binder.
    /// The passed internal file is also saved if unmodified saves are allowed.
    /// </summary>
    /// <param name="finished">Runs once the save is done, with whether the binder was written</param>
    public void SaveHavokFile(HavokCategoryMode category, FileDictionaryEntry fileEntry, string internalFilePath, Action<bool> finished)
    {
        // Before reading the project's binder again
        Saves.Finish();

        if (fileEntry == null || GetBank(category)?.TryGetValue(fileEntry, out var files) != true)
        {
            finished(false);
            return;
        }

        SaveBinders([(fileEntry, files, internalFilePath, IsCombinedCategory(category))], finished);
    }

    /// <summary>
    /// Save all binders that contain modified files (failures are logged per binder).
    /// </summary>
    /// <param name="finished">Runs once the save is done, with whether any binder was written</param>
    public void SaveAllHavokFiles(Action<bool> finished)
    {
        // Before reading the project's binders again
        Saves.Finish();

        var binders = new List<(FileDictionaryEntry, Dictionary<string, HavokFileWrapper>, string, bool)>();

        foreach (var category in Enum.GetValues<HavokCategoryMode>())
        {
            var bankDict = GetBank(category);

            if (bankDict == null)
                continue;

            foreach (var (fileEntry, files) in bankDict)
            {
                // Only save the binders that have been modified (edited files or staged file actions)
                if (!IsBinderDirty(fileEntry, files))
                    continue;

                binders.Add((fileEntry, files, null, IsCombinedCategory(category)));
            }
        }

        SaveBinders(binders, finished);
    }

    private void SaveBinders(List<(FileDictionaryEntry Entry, Dictionary<string, HavokFileWrapper> Files, string Selected, bool IsCombined)> binders,
        Action<bool> finished)
    {
        var anyWritten = false;

        // A binder can be listed in more than one category. It is written once, with the files of each: a second write
        // would start from the stored binder, without the first one's files.
        var jobs = binders
            .GroupBy(b => b.Entry)
            .Select(g => PrepareBinder(g.Key, g.Select(b => (b.Files, b.Selected)).ToList(), g.First().IsCombined, () => anyWritten = true))
            .Where(j => j != null)
            .ToList();

        Saves.Start(jobs, () => finished(anyWritten));
    }
    #endregion

    #region Container Internals
    /// <summary>
    /// Read the file, preferring the project version over the game version
    /// </summary>
    private Memory<byte>? ReadFileData(string path)
    {
        if (Project.VFS.ProjectFS.FileExists(path))
        {
            return Project.VFS.ProjectFS.ReadFile(path);
        }

        return Project.VFS.FS.ReadFile(path);
    }

    /// <summary>
    /// BXF containers are split into a header (BHD) and data (BDT) file
    /// </summary>
    private string GetBdtPath(string bhdPath)
    {
        // Only the extension changes (e.g. .hkxbhd -> .hkxbdt), never a folder name that contains "bhd"
        if (bhdPath.EndsWith("bhd", StringComparison.OrdinalIgnoreCase))
        {
            return $"{bhdPath[..^3]}bdt";
        }

        return bhdPath;
    }

    /// <summary>
    /// Read the container as a BND, or as a BXF if it is combined.
    /// Returns null if the container files could not be found.
    /// </summary>
    private IBinder ReadContainer(FileDictionaryEntry fileEntry, bool isCombined) => ReadContainer(fileEntry, isCombined, ReadFileData);

    /// <summary>ReadContainer with the bytes read by <paramref name="read" /> (the project-first read, or the game's own files)</summary>
    private IBinder ReadContainer(FileDictionaryEntry fileEntry, bool isCombined, Func<string, Memory<byte>?> read)
    {
        // DS1 and DeS keep map collision as loose .hkx files: held as a container of one file, which is the file
        if (IsLooseFile(fileEntry))
        {
            var fileData = read(fileEntry.Path);

            if (fileData == null)
                return null;

            var loose = new BND4();
            loose.Files.Add(new BinderFile(Binder.FileFlags.Flag1, 0, Path.GetFileName(fileEntry.Path), fileData.Value));

            return loose;
        }

        // The binder versions are told apart by their headers (BND3/BXF3 for DeS, DS1 and DS1R, BND4/BXF4 for the rest)
        if (isCombined)
        {
            var bhdData = read(fileEntry.Path);
            var bdtData = read(GetBdtPath(fileEntry.Path));

            if (bhdData == null || bdtData == null)
                return null;

            if (BXF3.IsBHD(bhdData.Value))
            {
                return BXF3.Read(bhdData.Value, bdtData.Value);
            }

            return BXF4.Read(bhdData.Value, bdtData.Value);
        }

        var binderData = read(fileEntry.Path);

        if (binderData == null)
            return null;

        if (BND3.Is(binderData.Value.ToArray()))
        {
            return BND3.Read(binderData.Value);
        }

        return BND4.Read(binderData.Value);
    }

    /// <summary>
    /// Whether the entry is a loose Havok file rather than a binder (DS1 and DeS map collision)
    /// </summary>
    /// <summary>
    /// The names of the files in a (non-combined) binder as stored in the project, or the game if the project has no copy.
    /// Reads the binder on its own, so it can run off the UI thread; null if it can't be read.
    /// </summary>
    public List<string> ReadBinderFileNames(FileDictionaryEntry fileEntry)
    {
        try
        {
            using var binder = ReadContainer(fileEntry, false);

            return binder?.Files.Select(f => f.Name).ToList();
        }
        catch (Exception)
        {
            return null;
        }
    }

    /// <summary>
    /// Reads the stored behavior graphs of a behbnd (project over game), each as its own document, for the scoped
    /// Problems and Search: <paramref name="visit"/> gets each file's name and document, then the document is dropped.
    /// With <paramref name="onlyChanged"/>, only files whose bytes differ from the game's copy, or that the game
    /// lacks, are read. Doesn't touch the bank's own copies, so it can run off the UI thread.
    /// Returns the names of the files that couldn't be read.
    /// </summary>
    public List<string> ReadStoredBehaviorFiles(FileDictionaryEntry fileEntry, bool onlyChanged, Func<string, bool> include,
        Action<string, HavokDocument> visit, CancellationToken cancel)
    {
        var failed = new List<string>();
        var profile = HavokTypeUtils.GetProfile(Project);

        if (profile == null)
            return failed;

        using var binder = ReadContainer(fileEntry, false);

        if (binder == null)
            return failed;

        Dictionary<string, Memory<byte>> vanillaBytes = null;

        if (onlyChanged)
        {
            vanillaBytes = new(StringComparer.OrdinalIgnoreCase);

            var vanillaFS = Project.VFS.VanillaFS;
            using var vanilla = ReadContainer(fileEntry, false, p => vanillaFS.FileExists(p) ? vanillaFS.ReadFile(p) : null);

            if (vanilla != null)
            {
                foreach (var f in vanilla.Files)
                    vanillaBytes.TryAdd(f.Name, f.Bytes.ToArray());
            }
        }

        HavokCompendium compendium = null;
        var compendiumRead = false;

        foreach (var file in binder.Files)
        {
            if (cancel.IsCancellationRequested)
                break;

            if (!HavokBehaviorScan.IsBehaviorGraphPath(file.Name))
                continue;

            if (!include(file.Name))
                continue;

            if (vanillaBytes != null && vanillaBytes.TryGetValue(file.Name, out var original) && file.Bytes.Span.SequenceEqual(original.Span))
                continue;

            try
            {
                var bytes = IsDcxFile(file.Name) ? DCX.Decompress(file.Bytes).ToArray() : file.Bytes.ToArray();

                var usesCompendium = HavokFile.Sniff(bytes).UsesCompendium;

                if (usesCompendium && !compendiumRead)
                {
                    compendium = ReadCompendium(binder, profile);
                    compendiumRead = true;
                }

                visit(file.Name, HavokFile.Read(bytes, profile, usesCompendium ? compendium : null));
            }
            catch (Exception)
            {
                failed.Add(file.Name);
            }
        }

        return failed;
    }

    public static bool IsLooseFile(FileDictionaryEntry fileEntry)
    {
        return fileEntry != null &&
            (fileEntry.Path.EndsWith(".hkx", StringComparison.OrdinalIgnoreCase) ||
             fileEntry.Path.EndsWith(".hkx.dcx", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Write the container to the project, writing both the BHD and BDT for a BXF
    /// </summary>
    private void WriteContainer(FileDictionaryEntry fileEntry, IBinder binder) => PrepareContainer(fileEntry, binder)();

    /// <summary>
    /// Serialize the container; the returned action compresses and writes it, and no longer needs the binder
    /// </summary>
    private Action PrepareContainer(FileDictionaryEntry fileEntry, IBinder binder)
    {
        var projectFs = Project.VFS.ProjectFS;
        byte[] bhdBytes;
        byte[] bdtBytes;

        Action Compressed(byte[] bytes, DCX.Type compression) => () =>
            projectFs.WriteFile(fileEntry.Path, compression == DCX.Type.None ? bytes : DCX.Compress(bytes, compression));

        // A loose file is written as itself
        if (IsLooseFile(fileEntry))
        {
            return Compressed(binder.Files[0].Bytes.ToArray(), DCX.Type.None);
        }

        switch (binder)
        {
            case BND3 bnd3:
                return Compressed(bnd3.Write(DCX.Type.None), bnd3.Compression);

            case BND4 bnd4:
                return Compressed(bnd4.Write(DCX.Type.None), bnd4.Compression);

            case BXF3 bxf3:
                bxf3.Write(out bhdBytes, out bdtBytes);
                break;

            case BXF4 bxf4:
                bxf4.Write(out bhdBytes, out bdtBytes);
                break;

            default:
                throw new NotSupportedException($"Can't write a {binder.GetType().Name}");
        }

        return () => projectFs.WritePair(fileEntry.Path, bhdBytes, GetBdtPath(fileEntry.Path), bdtBytes);
    }

    /// <summary>
    /// The binder to read files from: the working binder when file actions have touched it (so staged files
    /// can be read), otherwise a fresh read from disk. Dispose it only when <paramref name="owned"/> is true.
    /// </summary>
    private IBinder GetBinderForRead(FileDictionaryEntry fileEntry, bool isCombined, out bool owned)
    {
        if (WorkingBinders.TryGetValue(fileEntry, out var workingBinder))
        {
            owned = false;
            return workingBinder;
        }

        owned = true;
        return ReadContainer(fileEntry, isCombined);
    }

    /// <summary>
    /// The working binder for the passed binder, read from disk the first time. Null if it can't be found.
    /// </summary>
    private IBinder GetWorkingBinder(FileDictionaryEntry fileEntry, bool isCombined)
    {
        if (WorkingBinders.TryGetValue(fileEntry, out var workingBinder))
            return workingBinder;

        workingBinder = ReadContainer(fileEntry, isCombined);

        if (workingBinder != null)
        {
            WorkingBinders[fileEntry] = workingBinder;
        }

        return workingBinder;
    }

    /// <summary>
    /// Forget the working binder, so the binder is read from disk again (only for binders without staged changes)
    /// </summary>
    private void DropWorkingBinder(FileDictionaryEntry fileEntry)
    {
        if (WorkingBinders.Remove(fileEntry, out var workingBinder))
        {
            workingBinder.Dispose();
        }
    }

    /// <summary>
    /// Create the undoable action for a file action. The change itself runs when the action is first executed
    /// (by the view's action manager), against the working binder, and is written to disk on Save.
    /// Returns null if the binder can't be read.
    /// </summary>
    private HavokBinderAction CreateBinderAction(HavokFileView.FileAction fileAction, bool isCombined, Func<IBinder, bool> modify)
    {
        // A loose file has no file list to change
        if (IsLooseFile(fileAction.BinderEntry))
        {
            Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_Loose_File", fileAction.BinderEntry.Filename));
            return null;
        }

        IBinder binder;

        try
        {
            binder = GetWorkingBinder(fileAction.BinderEntry, isCombined);
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileAction.BinderEntry.Path), ex);
            return null;
        }

        if (binder == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_Container", fileAction.BinderEntry.Path));
            return null;
        }

        return new HavokBinderAction(this, fileAction.BankDict, fileAction.BinderEntry, binder, modify);
    }

    /// <summary>
    /// Run a binder change (or its undo/redo) with every view's selection kept on the same files
    /// </summary>
    internal void RunBinderChange(FileDictionaryEntry fileEntry, Action change)
    {
        if (PreserveSelections != null)
        {
            PreserveSelections(fileEntry, change);
        }
        else
        {
            change();
        }

        if (!StagedBinders.TryGetValue(fileEntry, out var staged))
            StagedBinders[fileEntry] = staged = new EditState();

        staged.Set(true);
        FileListVersion++;
    }

    /// <summary>
    /// Bumped whenever a binder's file list in the bank is read or changed, so lists built from it know to rebuild
    /// </summary>
    public int FileListVersion { get; private set; }

    /// <summary>
    /// Record the binder's file list and the wrapper of each file
    /// </summary>
    internal HavokBinderSnapshot CaptureBinder(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry fileEntry, IBinder binder)
    {
        bankDict.TryGetValue(fileEntry, out var files);

        var snapshot = new HavokBinderSnapshot();

        foreach (var file in binder.Files)
        {
            // Every file gets a wrapper, so undo/redo always puts back the same wrapper objects
            HavokFileWrapper wrapper = null;

            if (files == null || !files.TryGetValue(file.Name, out wrapper))
            {
                wrapper = new HavokFileWrapper(file.Name);
            }

            snapshot.Files.Add(new HavokBinderSnapshot.FileState(file, wrapper, file.Name, file.Bytes, file.ID, file.Flags, file.CompressionType));
        }

        return snapshot;
    }

    /// <summary>
    /// Rebuild the binder's wrappers from its files after a change. Files that were already in the binder keep
    /// their wrapper (found by file object, so a renamed file keeps its edits); new files get a new wrapper.
    /// </summary>
    internal void SyncWrappers(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry fileEntry, IBinder binder, HavokBinderSnapshot before)
    {
        var fileWrappers = new Dictionary<BinderFile, HavokFileWrapper>(ReferenceEqualityComparer.Instance);

        foreach (var state in before.Files)
        {
            fileWrappers[state.File] = state.Wrapper;
        }

        var files = new Dictionary<string, HavokFileWrapper>();

        foreach (var file in binder.Files)
        {
            if (files.ContainsKey(file.Name))
                continue;

            if (!fileWrappers.TryGetValue(file, out var wrapper))
            {
                wrapper = new HavokFileWrapper(file.Name);
            }

            wrapper.Key = file.Name;
            files.Add(file.Name, wrapper);
        }

        bankDict[fileEntry] = files;
    }

    /// <summary>
    /// Put the binder and its wrappers back to a recorded state. Stored bytes are only restored for the files in
    /// <paramref name="restoreBytes"/> (those the action changed): other files keep their current bytes, which
    /// include any saves since. A loaded file that gets bytes restored is marked modified, so Save writes its
    /// current objects with the restored compression.
    /// </summary>
    internal void RestoreBinder(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry fileEntry, IBinder binder, HavokBinderSnapshot snapshot, HashSet<BinderFile> restoreBytes)
    {
        binder.Files.Clear();

        var files = new Dictionary<string, HavokFileWrapper>();

        foreach (var state in snapshot.Files)
        {
            state.File.Name = state.Name;
            state.File.ID = state.ID;
            state.File.Flags = state.Flags;
            state.File.CompressionType = state.CompressionType;

            if (restoreBytes.Contains(state.File))
            {
                state.File.Bytes = state.Bytes;

                if (state.Wrapper.IsLoaded())
                {
                    state.Wrapper.IsDirty = true;
                }
            }

            binder.Files.Add(state.File);

            // Like PopulateFiles, a duplicate name only gets the first file
            if (!files.ContainsKey(state.Name))
            {
                state.Wrapper.Key = state.Name;
                files.Add(state.Name, state.Wrapper);
            }
        }

        bankDict[fileEntry] = files;
    }

    private bool IsDcxFile(string name)
    {
        return name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The bytes of the binder file as the editor currently has it: re-serialized (and re-compressed the way it
    /// is stored) when it has unsaved changes, otherwise the stored bytes. Used by Paste and Export, so they
    /// produce what the editor shows. Written like Save: in the form the file was read, referring to the
    /// compendium it was read against.
    /// </summary>
    private Memory<byte> GetCurrentFileBytes(BinderFile file, Dictionary<string, HavokFileWrapper> files)
    {
        if (files == null || !files.TryGetValue(file.Name, out var fileWrapper) ||
            !fileWrapper.IsLoaded() || !fileWrapper.IsDirty)
        {
            return file.Bytes;
        }

        var fileBytes = HavokFile.Write(fileWrapper.Document);

        Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Used_Unsaved_Changes_Log",
            Path.GetFileName(file.Name)));

        return IsDcxFile(file.Name)
            ? DCX.Compress(fileBytes, GetExistingDCXType(file))
            : fileBytes;
    }
    #endregion

    #region Populate Internals
    public void PopulateFiles(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry fileEntry,
        bool isCombined,
        bool clearCache = false,
        Func<string, bool> include = null)
    {
        var pinned = GetPinnedWrappers?.Invoke() ?? new HashSet<HavokFileWrapper>();
        var pinnedBinders = GetPinnedBinders?.Invoke() ?? new HashSet<FileDictionaryEntry>();

        // Binders with unsaved changes (edits or staged file actions) are kept so the changes are not lost,
        // and binders with pinned files or file-action history are kept so undo and the views still apply to them
        if (clearCache)
        {
            foreach (var key in bankDict.Keys.ToList())
            {
                var binderFiles = bankDict[key];

                if (!IsBinderDirty(key, binderFiles) && !pinnedBinders.Contains(key) &&
                    !binderFiles.Values.Any(pinned.Contains))
                {
                    bankDict.Remove(key);
                    DropWorkingBinder(key);
                }
            }

            // A refreshed binder with nothing staged and no file-action history is read from disk again
            if (!IsStaged(fileEntry) && !pinnedBinders.Contains(fileEntry))
            {
                DropWorkingBinder(fileEntry);
            }
        }

        bankDict.TryGetValue(fileEntry, out var existingFiles);

        try
        {
            // The working copy, if file actions have touched the binder, so staged changes stay listed
            var binder = GetBinderForRead(fileEntry, isCombined, out var owned);

            if (binder == null)
                return;

            using var ownedBinder = owned ? binder : null;

            var files = new Dictionary<string, HavokFileWrapper>();

            foreach (var file in binder.Files)
            {
                if (files.ContainsKey(file.Name) || (include != null && !include(file.Name)))
                    continue;

                HavokFileWrapper fileWrapper = null;

                // Keep the existing state if the file has unsaved changes, is pinned (undo history or a view's selection),
                // or if the binder is not being refreshed
                if (existingFiles != null && existingFiles.TryGetValue(file.Name, out var existingWrapper))
                {
                    if (existingWrapper.IsDirty || !clearCache || pinned.Contains(existingWrapper))
                    {
                        fileWrapper = existingWrapper;
                    }
                }

                files.Add(file.Name, fileWrapper ?? new HavokFileWrapper(file.Name));
            }

            bankDict[fileEntry] = files;
            FileListVersion++;
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileEntry.Path), ex);
        }
    }
    #endregion

    #region Load Internals
    public void LoadHavokFile(
        Dictionary<FileDictionaryEntry, Dictionary<string, HavokFileWrapper>> bankDict,
        FileDictionaryEntry fileEntry,
        string internalFilePath,
        bool isCombined,
        string fileReadFailLocKey,
        string binderReadFailLocKey)
    {
        if (!bankDict.TryGetValue(fileEntry, out var files))
            return;

        if (!files.TryGetValue(internalFilePath, out var fileWrapper))
            return;

        // Keep the unsaved changes instead of replacing them with the stored version.
        // A loaded file is also kept: replacing its objects would leave the undo history pointing at the old ones.
        // (A binder refresh replaces the wrappers of loaded files that need re-reading.)
        if (fileWrapper.IsDirty || fileWrapper.IsLoaded())
            return;

        var profile = HavokTypeUtils.GetProfile(Project);

        if (profile == null)
            return;

        var name = Path.GetFileNameWithoutExtension(internalFilePath);

        try
        {
            // The working copy, if file actions have touched the binder, so staged files can be opened
            var binder = GetBinderForRead(fileEntry, isCombined, out var owned);

            if (binder == null)
                return;

            using var ownedBinder = owned ? binder : null;

            var file = binder.Files.FirstOrDefault(e => e.Name == internalFilePath);

            if (file == null)
                return;

            var fileBytes = IsDcxFile(file.Name)
                ? DCX.Decompress(file.Bytes).ToArray()
                : file.Bytes.ToArray();

            try
            {
                // Tagfiles that hold no types refer to the binder's compendium (AC6 collision and animations, ER
                // animations, Sekiro). The document keeps it only if the file refers to it, so Save writes it back alike.
                var compendium = HavokFile.Sniff(fileBytes).UsesCompendium
                    ? ReadCompendium(binder, profile)
                    : null;

                fileWrapper.Document = HavokFile.Read(fileBytes, profile, compendium);
            }
            catch (Exception ex) when (ex is InvalidDataException or NotSupportedException or EndOfStreamException)
            {
                Smithbox.LogError(this, LOC.Get(fileReadFailLocKey, name), ex);
            }
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get(binderReadFailLocKey, name), ex);
        }
    }

    /// <summary>
    /// The binder's type compendium, or null if it has none
    /// </summary>
    /// <summary>The field-level vanilla comparison of open files, for the Properties window's colours</summary>
    public HavokFieldCompare FieldCompare => _fieldCompare ??= new HavokFieldCompare(this);
    private HavokFieldCompare _fieldCompare;

    /// <summary>
    /// The game's copy of a file inside a binder, read as a document (with the game's binder's compendium); null if
    /// the game's binder or the file isn't there. Reads the game's binder, so call it off the UI thread.
    /// </summary>
    public HavokDocument ReadVanillaDocument(FileDictionaryEntry fileEntry, bool isCombined, string internalFilePath,
        Action<HavokReadStage> stage = null)
    {
        var profile = HavokTypeUtils.GetProfile(Project);
        if (profile == null)
            return null;

        stage?.Invoke(HavokReadStage.ReadBinder);

        var vanillaFS = Project.VFS.VanillaFS;
        var binder = ReadContainer(fileEntry, isCombined, p => vanillaFS.FileExists(p) ? vanillaFS.ReadFile(p) : null);

        var file = binder?.Files.FirstOrDefault(e => e.Name == internalFilePath);
        if (file == null)
            return null;

        stage?.Invoke(HavokReadStage.Decompress);

        var fileBytes = IsDcxFile(file.Name) ? DCX.Decompress(file.Bytes).ToArray() : file.Bytes.ToArray();

        stage?.Invoke(HavokReadStage.Parse);

        var compendium = HavokFile.Sniff(fileBytes).UsesCompendium ? ReadCompendium(binder, profile) : null;

        return HavokFile.Read(fileBytes, profile, compendium);
    }

    /// <summary>
    /// The file as stored in the project (or the game, if the project has no copy of the binder), read as a document:
    /// the saved file, without unsaved edits. Reads the binder on its own, so call it off the UI thread.
    /// </summary>
    public HavokDocument ReadStoredDocument(FileDictionaryEntry fileEntry, bool isCombined, string internalFilePath)
    {
        var profile = HavokTypeUtils.GetProfile(Project);
        if (profile == null)
            return null;

        using var binder = ReadContainer(fileEntry, isCombined);

        return ReadBinderDocument(binder, internalFilePath, profile, null);
    }

    /// <summary>
    /// A Havok file outside the project: a loose .hkx (DCX or not), or an entry of a binder (.behbnd.dcx ...), found by
    /// its path inside the binder, else by its file name. A file that needs a compendium uses its binder's, else the
    /// one of <paramref name="compendiumBinder"/> (the open file's binder). Call it off the UI thread.
    /// </summary>
    public HavokDocument ReadExternalDocument(string path, string internalFilePath, FileDictionaryEntry compendiumBinder)
    {
        var profile = HavokTypeUtils.GetProfile(Project);
        if (profile == null || !File.Exists(path))
            return null;

        var bytes = File.ReadAllBytes(path);
        var raw = DCX.Is(bytes) ? DCX.Decompress(bytes).ToArray() : bytes;

        HavokCompendium FallbackCompendium()
        {
            if (compendiumBinder == null)
                return null;

            using var own = ReadContainer(compendiumBinder, false);
            return own == null ? null : ReadCompendium(own, profile);
        }

        if (BND4.Is(raw) || BND3.Is(raw))
        {
            using IBinder binder = BND4.Is(raw) ? BND4.Read(raw) : BND3.Read(raw);
            return ReadBinderDocument(binder, internalFilePath, profile, FallbackCompendium);
        }

        var compendium = HavokFile.Sniff(raw).UsesCompendium ? FallbackCompendium() : null;

        return HavokFile.Read(raw, profile, compendium);
    }

    /// <summary>
    /// The behavior files (Behaviors/*.hkx) of a binder outside the project, or of a loose .hkx (its own name); empty if it
    /// can't be read
    /// </summary>
    public static List<string> ListExternalBehaviorFiles(string path)
    {
        try
        {
            var bytes = File.ReadAllBytes(path);
            var raw = DCX.Is(bytes) ? DCX.Decompress(bytes).ToArray() : bytes;

            if (!BND4.Is(raw) && !BND3.Is(raw))
                return new List<string> { Path.GetFileName(path) };

            using IBinder binder = BND4.Is(raw) ? BND4.Read(raw) : BND3.Read(raw);

            return binder.Files.Select(f => f.Name)
                .Where(HavokBehaviorScan.IsBehaviorGraphPath)
                .ToList();
        }
        catch (Exception e)
        {
            // Said, so an empty list isn't mistaken for a file with no behavior graphs
            Smithbox.LogError(typeof(HavokBank), LOC.Get("HAVOK_Data_Failed_to_List_External_Behaviors", path, e.Message), e);
            return new List<string>();
        }
    }

    private HavokDocument ReadBinderDocument(IBinder binder, string internalFilePath, HavokProfile profile, Func<HavokCompendium> fallbackCompendium)
    {
        var file = binder?.Files.FirstOrDefault(e => e.Name == internalFilePath)
            ?? binder?.Files.FirstOrDefault(e => string.Equals(Path.GetFileName(e.Name.Replace('\\', '/')),
                Path.GetFileName((internalFilePath ?? "").Replace('\\', '/')), StringComparison.OrdinalIgnoreCase));

        if (file == null)
            return null;

        var fileBytes = IsDcxFile(file.Name) ? DCX.Decompress(file.Bytes).ToArray() : file.Bytes.ToArray();

        HavokCompendium compendium = null;

        if (HavokFile.Sniff(fileBytes).UsesCompendium)
            compendium = ReadCompendium(binder, profile) ?? fallbackCompendium?.Invoke();

        return HavokFile.Read(fileBytes, profile, compendium);
    }

    private static HavokCompendium ReadCompendium(IBinder binder, HavokProfile profile)
    {
        var file = binder.Files.FirstOrDefault(e => e.Name.Contains(".compendium", StringComparison.OrdinalIgnoreCase));

        if (file == null)
            return null;

        var bytes = DCX.Is(file.Bytes) ? DCX.Decompress(file.Bytes).ToArray() : file.Bytes.ToArray();

        return HavokFile.ReadCompendium(bytes, profile);
    }
    #endregion

    #region Save Internals
    /// <summary>
    /// The binder as it is now, to write: its modified files (<paramref name="lists"/>: a category's files, and the
    /// selected one), and its staged file actions if it has any. Uses the working binder when file actions have
    /// touched it (and keeps it, so their undo history stays valid), otherwise a fresh read from disk. Null, with the
    /// reason logged, if there is nothing to write or it failed.
    /// </summary>
    /// <param name="written">Runs once the binder is written</param>
    private SaveJob PrepareBinder(FileDictionaryEntry fileEntry, List<(Dictionary<string, HavokFileWrapper> Files, string Selected)> lists,
        bool isCombined, Action written)
    {
        var targets = lists.SelectMany(l => l.Files.Values).Where(e => e.IsLoaded() && e.IsDirty).Distinct().ToList();
        var hasStagedChanges = IsStaged(fileEntry);

        foreach (var (files, selectedFilePath) in lists)
        {
            if (AllowUnmodifiedSave() && selectedFilePath != null && files.TryGetValue(selectedFilePath, out var selectedWrapper)
                && selectedWrapper.IsLoaded() && !selectedWrapper.IsDirty)
            {
                targets.Add(selectedWrapper);
            }
        }

        if (targets.Count == 0 && !hasStagedChanges)
        {
            Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", fileEntry.Filename));
            return null;
        }

        // Container
        IBinder binder;
        bool owned;

        try
        {
            binder = GetBinderForRead(fileEntry, isCombined, out owned);
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileEntry.Path), ex);
            return null;
        }

        if (binder == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_Container", fileEntry.Path));
            return null;
        }

        // Before serializing: a file action or an edit made while the binder is written stays unsaved
        StagedBinders.TryGetValue(fileEntry, out var staged);
        var stagedVersion = staged?.BeginSave() ?? 0;

        // Binder Files
        var writtenFiles = new List<(HavokFileWrapper Wrapper, long Version)>();
        var compress = new List<Action>();

        foreach (var target in targets)
        {
            var version = target.Edits.BeginSave();

            if (HandleBinderFile(binder, target, compress))
            {
                writtenFiles.Add((target, version));
            }
        }

        // Staged file actions are written even when no file failed or was edited
        if (writtenFiles.Count == 0 && !hasStagedChanges)
        {
            if (owned)
                binder.Dispose();

            return null;
        }

        Action write;

        if (owned)
        {
            // Read for this save, so the worker has it to itself
            write = () =>
            {
                using (binder)
                {
                    foreach (var action in compress)
                        action();

                    WriteContainer(fileEntry, binder);
                }
            };
        }
        else
        {
            // The views and file actions go on using the working binder, so only its bytes go to the worker
            try
            {
                foreach (var action in compress)
                    action();

                write = PrepareContainer(fileEntry, binder);
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", fileEntry.Path), ex);
                return null;
            }
        }

        return new SaveJob(write, error =>
        {
            // The saved files changed: their vanilla status is worked out again
            EntryStatuses.TryRemove(fileEntry, out _);

            if (error != null)
            {
                Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", fileEntry.Path), error);
                return;
            }

            foreach (var (wrapper, version) in writtenFiles)
                wrapper.Edits.ClearIfUnchanged(version);

            staged?.ClearIfUnchanged(stagedVersion);

            Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", fileEntry.Filename));
            written();
        })
        {
            Files = (Project.VFS.ProjectFS, isCombined ? [fileEntry.Path, GetBdtPath(fileEntry.Path)] : [fileEntry.Path])
        };
    }

    /// <summary>
    /// Write the Havok file into its binder file. One stored compressed is compressed by an action added to
    /// <paramref name="compress"/>, to run before the binder is written. Returns false if the file failed to write.
    /// </summary>
    private bool HandleBinderFile(IBinder binder, HavokFileWrapper fileWrapper, List<Action> compress)
    {
        var file = binder.Files.FirstOrDefault(e => e.Name == fileWrapper.Key);

        if (file == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_Internal_File", fileWrapper.Key));
            return false;
        }

        // Internal File
        try
        {
            // In the form the file was read: container, SDK, header and compendium reference
            var fileBytes = HavokFile.Write(fileWrapper.Document);

            if (IsDcxFile(file.Name))
            {
                // Keep the compression the file already uses
                var compression = GetExistingDCXType(file);
                compress.Add(() => file.Bytes = DCX.Compress(fileBytes, compression));
            }
            else
            {
                file.Bytes = fileBytes;
            }
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", file.Name), ex);
            return false;
        }

        return true;
    }

    #endregion

    #region File Manipulation
    // File actions return an undoable action (or null if there is nothing to do), which the view executes.
    // The change is made on the binder's working copy and written to disk on Save. Export is immediate.
    public HavokBinderAction PasteHavokFile(HavokFileView.FileAction fileAction)
    {
        return PasteFiles(fileAction, false);
    }

    public HavokBinderAction PasteCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return PasteFiles(fileAction, true);
    }

    public HavokBinderAction DeleteHavokFile(HavokFileView.FileAction fileAction)
    {
        return DeleteFiles(fileAction, false);
    }

    public HavokBinderAction DeleteCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return DeleteFiles(fileAction, true);
    }

    public HavokBinderAction RenameHavokFile(HavokFileView.FileAction fileAction)
    {
        return RenameFile(fileAction, false);
    }

    public HavokBinderAction RenameCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return RenameFile(fileAction, true);
    }

    public HavokBinderAction InsertHavokFile(HavokFileView.FileAction fileAction)
    {
        return InsertFiles(fileAction, false);
    }

    public HavokBinderAction InsertCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return InsertFiles(fileAction, true);
    }

    public void ExportHavokFile(HavokFileView.FileAction fileAction)
    {
        ExportFiles(fileAction, false);
    }

    public void ExportCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        ExportFiles(fileAction, true);
    }

    private HavokBinderAction PasteFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.ClipboardBinder == null)
            return null;

        if (fileAction.ClipboardFiles.Count == 0)
            return null;

        if (!fileAction.BankDict.ContainsKey(fileAction.BinderEntry))
            return null;

        // The copied files are read now, as the editor has them: from the source's working copy if it has one
        // (so staged files can be copied), and re-serialized if they have unsaved changes
        var copies = new List<(BinderFile Source, Memory<byte> Bytes)>();

        try
        {
            var sourceBinder = GetBinderForRead(fileAction.ClipboardBinder, isCombined, out var owned);

            if (sourceBinder == null)
                return null;

            try
            {
                fileAction.BankDict.TryGetValue(fileAction.ClipboardBinder, out var sourceFiles);

                foreach (var file in sourceBinder.Files)
                {
                    if (!fileAction.ClipboardFiles.Contains(file.Name))
                        continue;

                    copies.Add((file, GetCurrentFileBytes(file, sourceFiles)));
                }
            }
            finally
            {
                if (owned)
                    sourceBinder.Dispose();
            }
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileAction.ClipboardBinder.Path), ex);
            return null;
        }

        if (copies.Count == 0)
            return null;

        return CreateBinderAction(fileAction, isCombined, targetBinder =>
        {
            // Get names for unique naming of pasted file
            var currentNames = targetBinder.Files.Select(e => e.Name).ToList();

            var newIdBase = HavokBinderUtils.GetNextFileId(targetBinder.Files);

            // Add in new BinderFiles to target (current binder selection)
            foreach (var (file, bytes) in copies)
            {
                var newName = HavokBinderUtils.GetUniqueFileName(file.Name, currentNames, "hkx");

                var newBinderFile = new BinderFile
                {
                    Flags = file.Flags,
                    ID = newIdBase,
                    Name = newName,
                    Bytes = bytes,
                    CompressionType = file.CompressionType
                };

                currentNames.Add(newName);
                targetBinder.Files.Add(newBinderFile);

                newIdBase = newIdBase + 1;

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Paste_Log", newName, fileAction.BinderEntry.Filename));
            }

            return true;
        });
    }

    private HavokBinderAction DeleteFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.MultipleFilePaths.Count == 0)
            return null;

        if (!fileAction.BankDict.TryGetValue(fileAction.BinderEntry, out var files))
            return null;

        if (fileAction.MultipleFilePaths.Any(e => !files.ContainsKey(e)))
            return null;

        // Copied, as the view replaces its selection list
        var targets = fileAction.MultipleFilePaths.ToList();

        return CreateBinderAction(fileAction, isCombined, binder =>
        {
            var anyRemoved = false;

            foreach (var entry in targets)
            {
                var file = binder.Files.FirstOrDefault(e => e.Name == entry);

                if (file == null)
                    continue;

                binder.Files.Remove(file);
                anyRemoved = true;

                var logName = Path.GetFileNameWithoutExtension(file.Name);

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Delete_Log", logName, fileAction.BinderEntry.Filename));
            }

            return anyRemoved;
        });
    }

    private HavokBinderAction RenameFile(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (!fileAction.BankDict.TryGetValue(fileAction.BinderEntry, out var files))
            return null;

        if (!files.ContainsKey(fileAction.FilePath))
            return null;

        // The new name must be a plain file name that no other file in the binder uses
        var newName = fileAction.NewFilename?.Trim() ?? "";

        if (newName == "" ||
            newName.IndexOfAny(Path.GetInvalidFileNameChars()) != -1 ||
            newName.Contains('/') || newName.Contains('\\'))
        {
            Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_Rename_Invalid_Name", fileAction.NewFilename ?? ""));
            return null;
        }

        var newPath = HavokBinderUtils.ReplaceFileName(fileAction.FilePath, newName);

        if (string.Equals(newPath, fileAction.FilePath, StringComparison.Ordinal))
            return null;

        if (files.Keys.Any(e => e != fileAction.FilePath && string.Equals(e, newPath, StringComparison.OrdinalIgnoreCase)))
        {
            Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_Rename_Name_Taken", newName, fileAction.BinderEntry.Filename));
            return null;
        }

        var oldPath = fileAction.FilePath;

        return CreateBinderAction(fileAction, isCombined, binder =>
        {
            var anyRenamed = false;

            foreach (var file in binder.Files)
            {
                if (file.Name != oldPath)
                    continue;

                var name = Path.GetFileNameWithoutExtension(file.Name);

                file.Name = HavokBinderUtils.ReplaceFileName(file.Name, newName);

                var logName = Path.GetFileNameWithoutExtension(file.Name);

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Rename_Log", name, logName));

                anyRenamed = true;
            }

            return anyRenamed;
        });
    }

    private HavokBinderAction InsertFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.Inserts.Count == 0)
            return null;

        if (!fileAction.BankDict.TryGetValue(fileAction.BinderEntry, out var files))
            return null;

        // The new files copy the folder, flags and compression of an existing file
        if (files.Count == 0)
        {
            Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_Insert_Empty_Binder", fileAction.BinderEntry.Filename));
            return null;
        }

        var inserts = fileAction.Inserts.ToList();

        return CreateBinderAction(fileAction, isCombined, binder =>
        {
            if (binder.Files.Count == 0)
                return false;

            var currentNames = binder.Files.Select(e => e.Name).ToList();

            foreach (var entry in inserts)
            {
                var lastFile = binder.Files.Last();

                var filename = Path.GetFileName(entry.FilePath);
                var insertFile = HavokBinderUtils.GetInsertFile(fileAction, lastFile, filename, entry.FileData);

                // Same rules as paste: a unique name and an unused ID
                insertFile.Name = HavokBinderUtils.GetUniqueFileName(insertFile.Name, currentNames, "hkx");
                insertFile.ID = HavokBinderUtils.GetNextFileId(binder.Files);

                currentNames.Add(insertFile.Name);
                binder.Files.Add(insertFile);

                var logName = Path.GetFileNameWithoutExtension(insertFile.Name);

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Insert_Log", logName, fileAction.BinderEntry.Path));
            }

            return true;
        });
    }

    private void ExportFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.MultipleFilePaths.Count == 0)
            return;

        if (!fileAction.BankDict.TryGetValue(fileAction.BinderEntry, out var files))
            return;

        if (fileAction.MultipleFilePaths.Any(e => !files.ContainsKey(e)))
            return;

        try
        {
            // The working copy if there is one, so staged files can be exported
            var binder = GetBinderForRead(fileAction.BinderEntry, isCombined, out var owned);

            if (binder == null)
                return;

            try
            {
                // Files with unsaved changes are exported as the editor has them

                foreach (var entry in fileAction.MultipleFilePaths)
                {
                    foreach (var file in binder.Files)
                    {
                        if (file.Name != entry)
                            continue;

                        // The file keeps its own name and extensions
                        var exportFolder = fileAction.ExportFolder ?? Project.Descriptor.ProjectPath;
                        var exportPath = Path.Join(exportFolder, Path.GetFileName(file.Name));

                        if (File.Exists(exportPath))
                        {
                            Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Export_Replaced_Log", exportPath));
                        }

                        File.WriteAllBytes(exportPath, GetCurrentFileBytes(file, files).ToArray());

                        Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Export_Log", exportPath));
                    }
                }
            }
            finally
            {
                if (owned)
                    binder.Dispose();
            }
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("HAVOK_Data_AddFile_Binder_Write_FAIL", fileAction.BinderEntry.Path), ex);
        }
    }
    #endregion

    #region Compress
    /// <summary>
    /// Used when the binder has no existing .dcx entries to copy the compression type from.
    /// Matches what the Save functions use when re-compressing .dcx entries.
    /// </summary>
    private const DCX.Type FallbackDCXType = DCX.Type.DCX_KRAK;

    /// <summary>
    /// Match the compression type of an existing .dcx entry in the binder, so the new
    /// entries are compressed the same way the game's own files are.
    /// </summary>
    private DCX.Type DetectBinderDCXType(IEnumerable<BinderFile> files)
    {
        foreach (var file in files)
        {
            if (!IsDcxFile(file.Name))
                continue;

            try
            {
                DCX.Decompress(file.Bytes.ToArray(), out var type);

                if (type != DCX.Type.Unknown && type != DCX.Type.None && type != DCX.Type.Zlib)
                    return type;
            }
            catch
            {
                // Not a readable DCX, try the next one
            }
        }

        return GetGameDefaultDCXType();
    }

    /// <summary>
    /// The compression the project's game uses for Havok files, for when it can't be read from an existing file
    /// </summary>
    private DCX.Type GetGameDefaultDCXType()
    {
        if (Project.Descriptor.ProjectType is ProjectType.AC6)
        {
            return DCX.Type.DCX_KRAK_MAX;
        }
        else if(Project.Descriptor.ProjectType is ProjectType.ER
            or ProjectType.NR
            or ProjectType.DB_NT
            or ProjectType.DB)
        {
            return DCX.Type.DCX_KRAK;
        }
        else if (Project.Descriptor.ProjectType is ProjectType.DS1
            or ProjectType.DS1R
            or ProjectType.DS2
            or ProjectType.DS2S)
        {
            return DCX.Type.DCX_DFLT_10000_24_9;
        }
        else if (Project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.BB)
        {
            return DCX.Type.DCX_DFLT_10000_44_9;
        }
        else if (Project.Descriptor.ProjectType is ProjectType.SDT)
        {
            return DCX.Type.DCX_DFLT_11000_44_9;
        }
        else if (Project.Descriptor.ProjectType is ProjectType.DES)
        {
            return DCX.Type.DCX_EDGE;
        }

        return FallbackDCXType;
    }

    /// <summary>
    /// DCX compresses every targeted file that isn't already compressed, and appends '.dcx' to its name.
    /// Returns the number of files changed.
    /// </summary>
    private int CompressBinderFiles(IEnumerable<BinderFile> files, List<string> targets)
    {
        var dcxType = DetectBinderDCXType(files);
        var count = 0;

        foreach (var file in files)
        {
            if (!targets.Contains(file.Name))
                continue;

            var name = Path.GetFileNameWithoutExtension(file.Name);

            var rawBytes = file.Bytes.ToArray();

            if (IsDcxFile(file.Name) || DCX.Is((Memory<byte>)rawBytes))
            {
                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Compress_Skipped_Log", name));
                continue;
            }

            try
            {
                file.Bytes = DCX.Compress(rawBytes, dcxType);
                file.Name = $"{file.Name}.dcx";

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_Compress_Log", name, dcxType.ToString()));
                count++;
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_Compress_FAIL", name), ex);
            }
        }

        return count;
    }

    public HavokBinderAction CompressHavokFile(HavokFileView.FileAction fileAction)
    {
        return CompressFiles(fileAction, false);
    }

    public HavokBinderAction CompressCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return CompressFiles(fileAction, true);
    }

    private HavokBinderAction CompressFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.MultipleFilePaths.Count == 0)
            return null;

        if (!fileAction.BankDict.ContainsKey(fileAction.BinderEntry))
            return null;

        var targets = fileAction.MultipleFilePaths.ToList();

        return CreateBinderAction(fileAction, isCombined, binder =>
            CompressBinderFiles(binder.Files, targets) > 0);
    }

    /// <summary>
    /// The compression type the entry currently uses, so saving doesn't silently change it.
    /// Falls back to the default if the entry can't be read as DCX.
    /// </summary>
    private DCX.Type GetExistingDCXType(BinderFile file)
    {
        try
        {
            DCX.Decompress(file.Bytes.ToArray(), out var type);

            if (type != DCX.Type.Unknown && type != DCX.Type.None && type != DCX.Type.Zlib)
                return type;
        }
        catch
        {
            // Not a readable DCX, use the game's default
        }

        return GetGameDefaultDCXType();
    }

    /// <summary>
    /// Re-compresses every targeted .dcx file with the new type. File names are unchanged.
    /// Returns the number of files changed.
    /// </summary>
    private int ChangeCompressionBinderFiles(IEnumerable<BinderFile> files, List<string> targets, DCX.Type newType)
    {
        var count = 0;

        foreach (var file in files)
        {
            if (!targets.Contains(file.Name))
                continue;

            var name = Path.GetFileNameWithoutExtension(file.Name);

            if (!IsDcxFile(file.Name))
            {
                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_ChangeCompression_Skipped_Log", name));
                continue;
            }

            try
            {
                var decompressed = DCX.Decompress(file.Bytes.ToArray(), out var oldType);

                if (oldType == newType)
                    continue;

                file.Bytes = DCX.Compress(decompressed, newType);

                Smithbox.Log(this, LOC.Get("HAVOK_FileView_ContextAction_ChangeCompression_Log", name, oldType.ToString(), newType.ToString()));
                count++;
            }
            catch (Exception ex)
            {
                Smithbox.LogError(this, LOC.Get("HAVOK_FileView_ContextAction_ChangeCompression_FAIL", name), ex);
            }
        }

        return count;
    }

    public HavokBinderAction ChangeCompressionHavokFile(HavokFileView.FileAction fileAction)
    {
        return ChangeCompressionFiles(fileAction, false);
    }

    public HavokBinderAction ChangeCompressionCombinedHavokFile(HavokFileView.FileAction fileAction)
    {
        return ChangeCompressionFiles(fileAction, true);
    }

    private HavokBinderAction ChangeCompressionFiles(HavokFileView.FileAction fileAction, bool isCombined)
    {
        if (fileAction.MultipleFilePaths.Count == 0 || fileAction.NewCompressionType == DCX.Type.Unknown)
            return null;

        if (!fileAction.BankDict.ContainsKey(fileAction.BinderEntry))
            return null;

        var targets = fileAction.MultipleFilePaths.ToList();
        var newType = fileAction.NewCompressionType;

        return CreateBinderAction(fileAction, isCombined, binder =>
            ChangeCompressionBinderFiles(binder.Files, targets, newType) > 0);
    }
    #endregion

    #region Dispose
    public void Dispose()
    {
        foreach (var workingBinder in WorkingBinders.Values)
        {
            workingBinder.Dispose();
        }

        WorkingBinders.Clear();
        StagedBinders.Clear();
        GC.SuppressFinalize(this);
    }
    #endregion
}
