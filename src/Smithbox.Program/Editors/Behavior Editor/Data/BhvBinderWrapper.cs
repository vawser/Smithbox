using Andre.IO.VFS;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Logger;

namespace StudioCore.Editors.BehaviorEditor;

/// <summary>
/// A behbnd and its .bhv files. Saving reads the project's copy of the binder again and replaces only the bytes of
/// changed .bhv entries, so the other entries (tae_action .tae files), IDs, flags, order and compression stay as
/// they are; P0 found every AC6 behbnd rewrites byte-identical (Claude/Documentation/Behavior.md (AC6 Behavior Editor)).
/// </summary>
public class BhvBinderWrapper
{
    public ProjectEntry Project;
    public VirtualFileSystem TargetFS;

    /// <summary>The behbnd's name without extensions, e.g. c0200</summary>
    public string Name { get; }

    public string FilePath { get; }

    /// <summary>The .bhv files, in binder order</summary>
    public List<BhvFileWrapper> Files { get; } = new();

    /// <summary>.bhv entries that failed to read; shown greyed, and saved as they were</summary>
    public List<string> UnreadableFiles { get; } = new();

    /// <summary>How many entries of other types (the tae_action .tae files) the binder holds</summary>
    public int OtherEntryCount { get; private set; }

    public BhvBinderWrapper(ProjectEntry project, FileDictionaryEntry dictEntry, VirtualFileSystem targetFS)
    {
        Project = project;
        TargetFS = targetFS;
        Name = dictEntry.Filename;
        FilePath = dictEntry.Path;
    }

    public bool IsDirty() => Files.Any(f => f.IsDirty);

    // ---- vanilla comparison (the file list's colours)

    // Each .bhv entry's bytes as last read or saved, by entry name
    private Dictionary<string, byte[]> SavedEntryBytes = new(StringComparer.OrdinalIgnoreCase);

    // The game's .bhv entries of this binder, by entry name, read in the background the first time a file of a
    // modified binder is drawn. The game's data doesn't change, so it is kept once read.
    private Dictionary<string, byte[]> VanillaEntries;
    private int VanillaEntriesRequested;

    /// <summary>How the saved binder compares with the game's copy (Added / Modified / Unchanged)</summary>
    public VanillaStatus VanillaStatus => Project.VFS.FileStatus(FilePath);

    /// <summary>
    /// How a .bhv file's saved bytes compare with the game's entry of the same name: every file of an added binder
    /// is Added, of an unchanged binder Unchanged; in a modified binder, Added when the game's binder lacks the entry,
    /// Modified when its bytes differ. None while the game's binder is being read.
    /// </summary>
    public VanillaStatus FileStatus(BhvFileWrapper file)
    {
        var binder = VanillaStatus;

        if (binder != VanillaStatus.Modified)
            return binder;

        var entries = Volatile.Read(ref VanillaEntries);
        if (entries == null)
        {
            if (Interlocked.Exchange(ref VanillaEntriesRequested, 1) == 0)
                Task.Run(ReadVanillaEntries);
            return VanillaStatus.None;
        }

        if (!entries.TryGetValue(file.Key, out var vanilla))
            return VanillaStatus.Added;

        if (!SavedEntryBytes.TryGetValue(file.Key, out var saved))
            return VanillaStatus.None;

        return saved.AsSpan().SequenceEqual(vanilla) ? VanillaStatus.Unchanged : VanillaStatus.Modified;
    }

    private void ReadVanillaEntries()
    {
        var entries = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);

        try
        {
            var data = Project.VFS.VanillaFS.ReadFile(FilePath);
            if (data != null)
            {
                var binder = BND4.Read(data.Value);
                foreach (var entry in binder.Files.Where(e => e.Name.EndsWith(".bhv", StringComparison.OrdinalIgnoreCase)))
                    entries.TryAdd(entry.Name, entry.Bytes.ToArray());
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, $"Failed to read the game's copy of {FilePath} for vanilla comparison", LogPriority.Low, e);
        }

        Volatile.Write(ref VanillaEntries, entries);
    }

    public async Task<bool> Load()
    {
        await Task.Yield();

        if (!TargetFS.FileExists(FilePath))
        {
            Smithbox.LogError(this, LOC.Get("BHV_Data_Log_Failed_to_Find_File", FilePath));
            return false;
        }

        try
        {
            var binder = BND4.Read(TargetFS.ReadFileOrThrow(FilePath));

            foreach (var entry in binder.Files)
            {
                if (!entry.Name.EndsWith(".bhv", StringComparison.OrdinalIgnoreCase))
                {
                    OtherEntryCount++;
                    continue;
                }

                try
                {
                    Files.Add(new BhvFileWrapper(this, entry.Name, entry.ID, BHV.Read(entry.Bytes)));
                    SavedEntryBytes.TryAdd(entry.Name, entry.Bytes.ToArray());
                }
                catch (Exception e)
                {
                    UnreadableFiles.Add(entry.Name);
                    Smithbox.LogError(this, LOC.Get("BHV_Data_Log_Failed_to_Read_BHV", entry.Name, Name), e);
                }
            }

            return true;
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("BHV_Data_Log_Failed_to_Read_File", FilePath), e);
            return false;
        }
    }

    /// <summary>
    /// The changed .bhv files, serialized here, to write into the project's copy of the binder. Null if there are
    /// none, or, with the reason logged, if one can't be serialized.
    /// Doesn't need a view, so the unsaved changes prompt can save every binder.
    /// </summary>
    public SaveJob PrepareSave()
    {
        var written = new List<(BhvFileWrapper File, long State, byte[] Bytes)>();

        try
        {
            foreach (var file in Files.Where(f => f.IsDirty))
                written.Add((file, file.Edits.BeginSave(), file.BHV.Write()));
        }
        catch (Exception ex)
        {
            Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", FilePath), ex);
            return null;
        }

        if (written.Count == 0)
            return null;

        return new SaveJob(() =>
        {
            var data = TargetFS.ReadFile(FilePath)
                ?? throw new InvalidDataException(LOC.Get("EDITOR_Data_Failed_Read_Container", FilePath));
            var binder = BND4.Read(data);

            foreach (var (file, _, bytes) in written)
            {
                var entry = binder.Files.FirstOrDefault(e => e.Name == file.Key)
                    ?? throw new InvalidDataException(LOC.Get("BHV_Data_Log_Entry_Missing", file.Key, FilePath));
                entry.Bytes = bytes;
            }

            // Keeps the binder's own compression (DCX_KRAK_MAX for AC6), read with it
            Project.VFS.ProjectFS.WriteFile(FilePath, binder.Write());
        },
        error =>
        {
            if (error != null)
            {
                Smithbox.LogError(this, LOC.Get("EDITOR_Data_Failed_Write_Container", FilePath), error);
                return;
            }

            foreach (var (file, state, bytes) in written)
            {
                file.Edits.EndSave(state);

                // The saved bytes, for the vanilla comparison
                SavedEntryBytes[file.Key] = bytes;
            }

            Smithbox.Log(this, LOC.Get("EDITOR_Data_Save_File", FilePath));
        })
        {
            Files = (Project.VFS.ProjectFS, [FilePath])
        };
    }
}
