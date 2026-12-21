using Andre.IO.VFS;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Editors.TextEditor;

public class TextBank : IDisposable
{
    public ProjectEntry Project;

    public VirtualFileSystem TargetFS = EmptyVirtualFileSystem.Instance;

    public string Name;

    public ConcurrentDictionary<FileDictionaryEntry, TextContainerWrapper> Containers = new();

    /// <summary>
    /// The text files to load. Normally the owning project's; for an auxiliary bank,
    /// the auxiliary project's, so files that only exist there are loaded too.
    /// </summary>
    private FileDictionary SourceFiles;

    public TextBank(string name, ProjectEntry project, VirtualFileSystem targetFs, FileDictionary sourceFiles = null)
    {
        Project = project;
        Name = name;
        TargetFS = targetFs;
        SourceFiles = sourceFiles;
    }

    public async Task<bool> Setup()
    {
        var tasks = new List<Task>();

        var files = SourceFiles;

        // Fall back to the owning project's list if the source list wasn't populated
        if (files?.Entries == null || files.Entries.Count == 0)
            files = Project.Locator.TextFiles;

        foreach (var entry in files.Entries)
        {
            if (entry.Extension == "msgbnd")
            {
                tasks.Add(Task.Run(() => LoadFmgContainer(entry)));
            }

            if (entry.Extension == "fmg")
            {
                tasks.Add(Task.Run(() => LoadFmg(entry)));
            }
        }

        await Task.WhenAll(tasks);

        return true;
    }

    /// <summary>
    /// Load FMG container
    /// </summary>
    public void LoadFmgContainer(FileDictionaryEntry entry)
    {
        var containerType = TextContainerType.BND;
        var containerCategory = TextUtils.GetLanguageCategory(Project, entry.Path);

        // Skip obsolete containers
        if (TextUtils.IsObsoleteContainer(Project, entry))
        {
            return;
        }

        if (TargetFS.FileExists(entry.Path))
        {
            try
            {
                var containerBytes = TargetFS.ReadFile(entry.Path);

                DCX.Type compressionType;
                var reader = new BinaryReaderEx(false, containerBytes.Value);
                SFUtil.GetDecompressedBR(reader, out compressionType);

                // Create the Text Container wrapper and and add it to the bank
                TextContainerWrapper containerWrapper = new(Project)
                {
                    FileEntry = entry,

                    CompressionType = compressionType,
                    ContainerType = containerType,
                    ContainerDisplayCategory = containerCategory,
                    FmgWrappers = new()
                };

                if (containerCategory == CFG.Current.TextEditor.TextEditor_Primary_Category)
                {
                    // Leave a container that can't be read out of the bank, as before
                    // (LoadFmgWrappers logs why)
                    if (!LoadFmgWrappers(containerWrapper, containerBytes))
                        return;
                }

                if (containerWrapper != null)
                {
                    Containers.TryAdd(entry, containerWrapper);
                }
            }
            catch (Exception e)
            {
                var filename = Path.GetFileNameWithoutExtension(entry.Path);

                Smithbox.LogError(this,
                    LOC.Get("TEXT_Data_Load_FMG_Container_FAIL", filename, entry.Path, Name), e);
            }
        }
        else
        {
            Smithbox.LogError(this,
                LOC.Get("TEXT_Data_Find_FMG_Container_FAIL", entry.Path, Name));
        }
    }

    public void LoadAllFmgWrappers(FmgWrapperLoadType type)
    {
        foreach (var entry in Containers)
        {
            if (type is FmgWrapperLoadType.PrimaryLanguage)
            {
                if (entry.Value.ContainerDisplayCategory != CFG.Current.TextEditor.TextEditor_Primary_Category)
                {
                    continue;
                }
            }

            LoadFmgWrappers(entry.Value);
        }
    }

    public async Task LoadFmgWrappersAsync(TextContainerWrapper container)
    {
        try
        {
            await Task.Run(() => LoadFmgWrappers(container));
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("TEXT_Data_Load_FMG_Wrapper_FAIL"), ex);
        }
    }

    /// <summary>
    /// Read the container's FMGs into its wrappers. Returns false (and logs why) if the file is
    /// missing or can't be read. It used to throw, and the callers on the UI thread (selecting a
    /// container, Search/Replace, Language Sync, changing the primary language) didn't catch it,
    /// so one corrupt file broke the editor.
    /// </summary>
    /// <remarks>
    /// Locked per container, as the background preload (PreloadOtherLanguages) can be loading the
    /// same container when a tool asks for it.
    /// </remarks>
    public bool LoadFmgWrappers(TextContainerWrapper container, Memory<byte>? preloadedBytes = null)
    {
        try
        {
            lock (container)
            {
                return ReadFmgWrappers(container, preloadedBytes);
            }
        }
        catch (Exception e)
        {
            var filename = Path.GetFileNameWithoutExtension(container.FileEntry.Path);

            Smithbox.LogError(this,
                LOC.Get("TEXT_Data_Load_FMG_Container_FAIL", filename, container.FileEntry.Path, Name), e);

            return false;
        }
    }

    private bool ReadFmgWrappers(TextContainerWrapper container, Memory<byte>? preloadedBytes)
    {
        if (preloadedBytes != null || TargetFS.FileExists(container.FileEntry.Path))
        {
            // Startup passes the bytes it already read for the compression type (the file was read twice)
            var containerBytes = preloadedBytes ?? TargetFS.ReadFile(container.FileEntry.Path);

            // Populate the Text Fmg wrappers with their contents
            List<TextFmgWrapper> fmgWrappers = new List<TextFmgWrapper>();

            if (Project.Descriptor.ProjectType is ProjectType.DS1 or ProjectType.DS1R or ProjectType.DES)
            {
                using (IBinder binder = BND3.Read(containerBytes.Value))
                {
                    foreach (var file in binder.Files)
                    {
                        if (file.Name.Contains(".fmg"))
                        {
                            var fmgName = Path.GetFileName(file.Name);
                            var id = file.ID;
                            var fmg = FMG.Read(file.Bytes);
                            fmg.Name = fmgName;

                            TextFmgWrapper fmgInfo = new();
                            fmgInfo.ID = id;
                            fmgInfo.Name = fmgName;
                            fmgInfo.File = fmg;
                            fmgInfo.Parent = container;

                            fmgWrappers.Add(fmgInfo);
                        }
                    }
                }
            }
            else
            {
                using (IBinder binder = BND4.Read(containerBytes.Value))
                {
                    foreach (var file in binder.Files)
                    {
                        if (file.Name.Contains(".fmg"))
                        {
                            var fmgName = Path.GetFileName(file.Name);
                            var id = file.ID;
                            var fmg = FMG.Read(file.Bytes);
                            fmg.Name = fmgName;

                            TextFmgWrapper fmgInfo = new();
                            fmgInfo.ID = id;
                            fmgInfo.Name = fmgName;
                            fmgInfo.File = fmg;
                            fmgInfo.Parent = container;

                            fmgWrappers.Add(fmgInfo);
                        }
                    }
                }
            }

            container.FmgWrappers = fmgWrappers;

            // Newly loaded text can satisfy lookups that were cached as misses
            TextFinder.InvalidateCache();

            return true;
        }
        else
        {
            Smithbox.LogError(this, LOC.Get("TEXT_Data_Find_FMG_Wrapper_FAIL", container.FileEntry.Path));

            return false;
        }
    }

    private volatile bool _disposed;

    /// <summary>
    /// Load every container whose FMGs aren't loaded yet (the languages other than the primary
    /// one), for a worker thread after startup. Replace/Search over all categories and Language
    /// Sync loaded them on the UI thread the first time, freezing the editor for seconds.
    /// </summary>
    /// <remarks>
    /// Never replaces loaded FMGs: a container is only filled if it is still empty once its lock
    /// is held, so text loaded and edited in the meantime is never overwritten.
    /// Skips the containers the game doesn't use (e.g. ER base and DLC1); tools still load those
    /// on demand. Sequential, to keep the load light while the user works.
    /// </remarks>
    public void PreloadOtherLanguages()
    {
        var containers = Containers?.Values.ToList();

        if (containers == null)
            return;

        var loaded = 0;

        foreach (var container in containers)
        {
            if (_disposed)
                return;

            if (container.FmgWrappers?.Count > 0 || container.IsContainerUnused())
                continue;

            try
            {
                lock (container)
                {
                    // Filled by a tool while this waited for the lock
                    if (container.FmgWrappers?.Count > 0)
                        continue;

                    if (ReadFmgWrappers(container, null))
                        loaded++;
                }
            }
            catch (Exception e)
            {
                var filename = Path.GetFileNameWithoutExtension(container.FileEntry.Path);

                Smithbox.LogError(this,
                    LOC.Get("TEXT_Data_Load_FMG_Container_FAIL", filename, container.FileEntry.Path, Name), e);
            }
        }

        if (loaded > 0)
        {
            Smithbox.Log(this, LOC.Get("TEXT_Data_Other_Languages_Preloaded", loaded));
        }
    }

    /// <summary>
    /// Load FMG file
    /// </summary>
    public void LoadFmg(FileDictionaryEntry entry)
    {
        var containerType = TextContainerType.Loose;
        var containerCategory = TextUtils.GetLanguageCategory(Project, entry.Path);

        if (TargetFS.FileExists(entry.Path))
        {
            try
            {
                // Get compression type
                var fmgFileBytes = TargetFS.ReadFile(entry.Path);

                DCX.Type compressionType;
                var reader = new BinaryReaderEx(false, fmgFileBytes.Value);
                SFUtil.GetDecompressedBR(reader, out compressionType);

                List<TextFmgWrapper> fmgWrappers = new List<TextFmgWrapper>();

                var id = -1;
                var fmg = FMG.Read(fmgFileBytes.Value);
                fmg.Name = entry.Filename; // Assign this to make it easier to grab FMGs

                TextContainerWrapper containerWrapper = new(Project)
                {
                    FileEntry = entry,

                    CompressionType = compressionType,
                    ContainerType = containerType,
                    ContainerDisplayCategory = containerCategory
                };

                TextFmgWrapper fmgInfo = new()
                {
                    ID = id,
                    Name = entry.Filename,
                    File = fmg,
                    Parent = containerWrapper
                };

                fmgWrappers.Add(fmgInfo);

                containerWrapper.FmgWrappers = fmgWrappers;

                if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
                {
                    containerWrapper.ContainerDisplaySubCategory = TextUtils.GetSubCategory(entry.Path);
                }

                Containers.TryAdd(entry, containerWrapper);

                TextFinder.InvalidateCache();
            }
            catch (Exception e)
            {
                var filename = Path.GetFileNameWithoutExtension(entry.Path);

                Smithbox.LogError(this,
                    LOC.Get("TEXT_Data_Load_FMG_FAIL", filename, entry.Path, Name), e);
            }
        }
        else
        {
            Smithbox.LogError(this,
                LOC.Get("TEXT_Data_Find_File_VFS_FAIL", entry.Path, Name));
        }
    }

    /// <summary>
    /// The files to write for every modified FMG container: serialized here, for a <see cref="BackgroundSave"/> to
    /// compress and write.
    /// </summary>
    /// <remarks>
    /// On the UI thread, as FMG.Write sorts each FMG's entry list in place, which would race the UI drawing and editing
    /// the same lists. An edit made while the files are written keeps its FMG marked as modified.
    /// </remarks>
    public List<SaveJob> PrepareTextFiles()
    {
        return Containers
            .Where(e => e.Value.IsDirty())
            .Select(e => PrepareContainer(e.Key, e.Value))
            .Where(e => e != null)
            .ToList();
    }

    /// <summary>
    /// The file to write for one container (a loose FMG in DS2), or null if there is nothing to save or it can't be
    /// saved, which is logged.
    /// </summary>
    public SaveJob PrepareContainer(FileDictionaryEntry entry, TextContainerWrapper containerWrapper)
    {
        if (entry == null || containerWrapper == null || containerWrapper.FmgWrappers == null)
            return null;

        if (!CFG.Current.TextEditor.TextEditor_Allow_Unmodified_Save)
        {
            if (!containerWrapper.IsDirty())
            {
                Smithbox.Log(this, LOC.Get("EDITOR_Data_Skip_File_Save", entry.Filename));
                return null;
            }
        }

        if (Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
            return PrepareLooseFmg(entry, containerWrapper);

        if (!TargetFS.FileExists(entry.Path))
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_Container", entry.Path));
            return null;
        }

        try
        {
            var data = TargetFS.ReadFile(entry.Path)
                ?? throw new FileNotFoundException(entry.Path);

            if (Project.Descriptor.ProjectType is ProjectType.DS1 or ProjectType.DS1R or ProjectType.DES)
            {
                using var bnd3 = BND3.Read(data);
                return PrepareBinder(entry, containerWrapper, bnd3, () => bnd3.Write(DCX.Type.None));
            }

            using var bnd4 = BND4.Read(data);
            return PrepareBinder(entry, containerWrapper, bnd4, () => bnd4.Write(DCX.Type.None));
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Read_Container", entry.Path), ex);
            return null;
        }
    }

    private SaveJob PrepareBinder(FileDictionaryEntry entry, TextContainerWrapper containerWrapper, IBinder binder, Func<byte[]> write)
    {
        var versions = BeginSave(containerWrapper);
        var isFilesWritten = true;

        foreach (var curFile in binder.Files)
        {
            if (!HandleBinderFile(curFile, containerWrapper))
                isFilesWritten = false;
        }

        byte[] bytes;

        try
        {
            bytes = write();
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", entry.Path), ex);
            return null;
        }

        var compression = containerWrapper.CompressionType;
        var projectFs = Project.VFS.ProjectFS;

        return new SaveJob(
            () => projectFs.WriteFile(entry.Path, compression == DCX.Type.None ? bytes : DCX.Compress(bytes, compression)),
            error =>
            {
                if (error != null)
                {
                    Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", entry.Path), error);
                    return;
                }

                // Only clear the dirty state if every FMG was written successfully
                if (isFilesWritten)
                    ClearSaved(versions);

                Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", entry.Filename));
            }) { Files = (projectFs, [entry.Path]) };
    }

    private SaveJob PrepareLooseFmg(FileDictionaryEntry entry, TextContainerWrapper containerWrapper)
    {
        var fmgWrapper = containerWrapper.FmgWrappers.FirstOrDefault();

        if (fmgWrapper == null)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Locate_External_File", entry.Path));
            return null;
        }

        try
        {
            var versions = BeginSave(containerWrapper);
            var bytes = fmgWrapper.File.Write();
            var projectFs = Project.VFS.ProjectFS;

            return new SaveJob(() => projectFs.WriteFile(entry.Path, bytes), error =>
            {
                if (error != null)
                {
                    Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", entry.Path), error);
                    return;
                }

                ClearSaved(versions);
                Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", entry.Filename));
            }) { Files = (projectFs, [entry.Path]) };
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", entry.Path), e);
            return null;
        }
    }

    // Each FMG's edit version before it is serialized: one edited while the file is written stays modified
    private static List<(EditState Edits, long Version)> BeginSave(TextContainerWrapper containerWrapper)
        => containerWrapper.FmgWrappers.Select(e => (e.Edits, e.Edits.BeginSave())).ToList();

    private static void ClearSaved(List<(EditState Edits, long Version)> versions)
    {
        foreach (var (edits, version) in versions)
            edits.ClearIfUnchanged(version);
    }

    /// <summary>
    /// Write the matching FMG into the binder file. Returns false if the FMG failed to write.
    /// </summary>
    private bool HandleBinderFile(BinderFile file, TextContainerWrapper containerWrapper)
    {
        if (!file.Name.Contains(".fmg"))
            return true;

        var fmgWrapper = containerWrapper.FmgWrappers.FirstOrDefault(e => e.ID == file.ID);

        if (fmgWrapper == null)
            return true;

        // Internal File
        try
        {
            file.Bytes = fmgWrapper.File.Write();
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_File", file.Name), ex);
            return false;
        }

        return true;
    }

    #region Dispose
    public void Dispose()
    {
        // Stops a background preload that is still running
        _disposed = true;

        Containers.Clear();

        Containers = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}

public enum FmgWrapperLoadType
{
    All,
    PrimaryLanguage
}