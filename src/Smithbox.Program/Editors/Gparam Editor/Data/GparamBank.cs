using Andre.IO.VFS;
using Org.BouncyCastle.Crypto;
using SoulsFormats;
using System.Reflection;

namespace StudioCore.Editors.GparamEditor;

public class GparamBank : IDisposable
{
    public ProjectEntry Project;

    public VirtualFileSystem TargetFS = EmptyVirtualFileSystem.Instance;

    public string Name;

    public Dictionary<FileDictionaryEntry, GparamWrapper> Entries = new();

    public GparamBank(string name, ProjectEntry project, VirtualFileSystem targetFs)
    {
        Project = project;
        Name = name;
        TargetFS = targetFs;
    }

    public async Task<bool> Setup()
    {
        await Task.Yield();

        Task<bool> gparamTask = SetupGraphicsParams();
        bool gparamTaskResult = await gparamTask;

        return true;
    }

    public async Task<bool> SetupGraphicsParams()
    {
        await Task.Yield();

        Entries = new();

        foreach (var entry in Project.Locator.GparamFiles.Entries)
        {
            Entries.Add(entry, new GparamWrapper(entry));
        }

        return true;
    }

    /// <summary>
    /// Mark the wrapper that holds the passed GPARAM as modified
    /// </summary>
    public void MarkAsDirty(GPARAM gparam)
    {
        if (gparam == null)
            return;

        var wrapper = Entries.Values.FirstOrDefault(e => e.Gparam == gparam);

        if (wrapper != null)
        {
            wrapper.IsDirty = true;
        }
    }

    public async Task<bool> LoadGraphicsParam(FileDictionaryEntry fileEntry)
    {
        await Task.Yield();

        return LoadGraphicsParamNow(fileEntry);
    }

    /// <summary>
    /// Drop the file's loaded GPARAM and read it again from the file system, e.g. after the project copy was deleted
    /// and the vanilla one should show
    /// </summary>
    public bool ReloadGraphicsParam(FileDictionaryEntry fileEntry)
    {
        if (!Entries.TryGetValue(fileEntry, out var wrapper))
            return false;

        wrapper.Gparam = null;
        wrapper.IsDirty = false;

        return LoadGraphicsParamNow(fileEntry);
    }

    /// <summary>
    /// Load the file's GPARAM on the calling thread. Selection uses this: none of the work is asynchronous, and
    /// loading on the caller keeps the selection from being set out of order or against the previous file.
    /// </summary>
    public bool LoadGraphicsParamNow(FileDictionaryEntry fileEntry)
    {
        // If already loaded, just ignore
        if (Entries.Any(e => e.Key.Filename == fileEntry.Filename && e.Key.Extension == fileEntry.Extension && e.Value.IsLoaded()))
        {
            return true;
        }

        var key = Entries.Keys.FirstOrDefault(e => e.Filename == fileEntry.Filename && e.Extension == fileEntry.Extension);

        if (key == null)
            return false;

        if (!TryReadGraphicsParam(key, out var gparam))
            return false;

        if (gparam != null)
        {
            Entries[key].Gparam = gparam;
            Entries[key].IsDirty = false;
        }

        return true;
    }

    /// <summary>
    /// Read the file's GPARAM from the file system without storing it in the bank, so the search can read files
    /// that aren't open, off the main thread, without opening them. Returns false on failure (logged); the GPARAM is
    /// null if a container doesn't hold the file.
    /// </summary>
    public bool TryReadGraphicsParam(FileDictionaryEntry key, out GPARAM gparam)
    {
        gparam = null;

        // Container
        if (key.Extension == "gparambnd")
        {
            if (!TargetFS.FileExists(key.Path))
            {
                Smithbox.LogError(this,
                    LOC.Get("EDITOR_Data_Failed_Locate_Container", key.Path));

                return false;
            }

            var bnd = TargetFS.ReadFile(key.Path);

            var binder = new BND4Reader(bnd.Value);

            var file = binder.Files.FirstOrDefault(e => Path.GetFileNameWithoutExtension(e.Name) == key.Filename);

            // Internal File
            if (file == null)
                return true;

            try
            {
                var gparamData = binder.ReadFile(file);

                gparam = GPARAM.Read(gparamData);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("EDITOR_Data_Failed_Read_Internal_File", file.Name), e);

                return false;
            }

            return true;
        }

        // External File
        if (!TargetFS.FileExists(key.Path))
        {
            Smithbox.LogError(this,
                LOC.Get("EDITOR_Data_Failed_Locate_External_File", key.Path));

            return false;
        }

        try
        {
            var gparamData = TargetFS.ReadFile(key.Path);

            gparam = GPARAM.Read(gparamData.Value);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this,
                LOC.Get("EDITOR_Data_Failed_Read_External_File", key.Path), e);

            return false;
        }

        return true;
    }

    // One file is written at a time: of two overlapping saves of a file, the older one could finish last and leave
    // its bytes on disk after the newer one had marked the file as saved
    private readonly SemaphoreSlim _saveGate = new(1, 1);

    private int _saving;

    /// <summary>Whether any save is running, including one started with Ctrl+S or by autosave</summary>
    public bool IsSaving => Volatile.Read(ref _saving) > 0;

    public async Task<bool> SaveAllGraphicsParams()
    {
        // Taken on the calling thread: the list can change while the save runs
        var entries = Entries.ToList();

        Interlocked.Increment(ref _saving);

        try
        {
            await Task.Yield();

            foreach (var entry in entries)
            {
                // Only save the files that have been modified
                if (!entry.Value.IsLoaded() || !entry.Value.IsDirty)
                    continue;

                await SaveGraphicsParam(entry.Key, entry.Value);
            }
        }
        finally
        {
            Interlocked.Decrement(ref _saving);
        }

        return true;
    }

    public async Task<bool> SaveGraphicsParam(FileDictionaryEntry fileEntry, GparamWrapper wrapper)
    {
        Interlocked.Increment(ref _saving);

        try
        {
            await Task.Yield();
            await _saveGate.WaitAsync();

            try
            {
                return SaveGraphicsParamCore(fileEntry, wrapper);
            }
            finally
            {
                _saveGate.Release();
            }
        }
        finally
        {
            Interlocked.Decrement(ref _saving);
        }
    }

    private bool SaveGraphicsParamCore(FileDictionaryEntry fileEntry, GparamWrapper wrapper)
    {
        if (!wrapper.IsLoaded())
            return false;

        if (!CFG.Current.GparamEditor.GparamEditor_Allow_Unmodified_Save)
        {
            if (!wrapper.IsDirty)
            {
                Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", fileEntry.Filename));
                return false;
            }
        }

        var saved = fileEntry.Extension == "gparambnd"
            ? HandleContainerFile(fileEntry, wrapper)
            : HandleExternalFile(fileEntry, wrapper);

        // The Map Editor keeps its own copies of the GPARAMs it reads
        if (saved)
        {
            Project.Handler.MapData?.FogVolumeBank?.ClearSettingsCache();
            Project.Handler.MapData?.GparamLightingBank?.ClearCache();

            // So does the Model and Time Act Editors' viewport environment
            // and loads its volumes again with the saved GPARAM
            Project.Handler.ExistingViewportEnvironment?.Invalidate();
        }

        return saved;
    }

    private bool HandleContainerFile(FileDictionaryEntry fileEntry, GparamWrapper wrapper)
    {
        if (!TargetFS.FileExists(fileEntry.Path))
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_Container", fileEntry.Path));
            return false;

        }

        // Container
        var containerFileData = TargetFS.ReadFile(fileEntry.Path);

        if(containerFileData == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileEntry.Path));
            return false;
        }

        // Binder
        var binder = BND4.Read(containerFileData.Value);

        if (binder == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", fileEntry.Path));
            return false;
        }

        // Read before serializing, so an edit made while the binder is written stays unsaved
        var version = wrapper.Edits.BeginSave();

        // Binder Files
        foreach (var curFile in binder.Files)
        {
            // A GPARAM that failed to serialize would leave the old bytes in the binder: don't write it or clear
            // the dirty state, so the edits stay listed as unsaved (HandleBinderFile has logged the error)
            if (!HandleBinderFile(fileEntry, wrapper, binder, curFile))
            {
                return false;
            }
        }

        // Save Binder
        try
        {
            var writeFile = binder.Write();

            Project.VFS.ProjectFS.WriteFile(fileEntry.Path, writeFile);

            wrapper.Edits.ClearIfUnchanged(version);

            Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", fileEntry.Filename));
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", fileEntry.Path), ex);
            return false;
        }

        return true;
    }

    /// <returns>False if the GPARAM failed to serialize</returns>
    private bool HandleBinderFile(FileDictionaryEntry fileEntry, GparamWrapper wrapper, BND4 binder, BinderFile file)
    {
        var filename = Path.GetFileNameWithoutExtension(file.Name);

        if (filename != fileEntry.Filename)
            return true;

        // Internal File
        try
        {
            file.Bytes = wrapper.Gparam.Write();
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", file.Name), ex);
            return false;
        }

        return true;
    }

    private bool HandleExternalFile(FileDictionaryEntry fileEntry, GparamWrapper wrapper)
    {
        if (!TargetFS.FileExists(fileEntry.Path))
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_External_File", fileEntry.Path));
            return false;
        }

        // External File
        try
        {
            // Read before serializing, so an edit made while the file is written stays unsaved
            var version = wrapper.Edits.BeginSave();
            var fileData = wrapper.Gparam.Write();

            Project.VFS.ProjectFS.WriteFile(fileEntry.Path, fileData);

            wrapper.Edits.ClearIfUnchanged(version);

            Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", fileEntry.Filename));
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", fileEntry.Path), e);
            return false;
        }

        return true;
    }

    #region Dispose
    public void Dispose()
    {
        Entries.Clear();

        Entries = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}
