using StudioCore.Application;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The maps pinned in the Map List, saved per project in .smithbox/MSB/Pinned Maps.json. One store per project,
/// shared by every view, so a pin made in one view's list shows in the others.
/// </summary>
public class PinnedMapStore
{
    private static readonly ConditionalWeakTable<ProjectEntry, PinnedMapStore> Stores = new();

    public static PinnedMapStore For(ProjectEntry project) => Stores.GetValue(project, p => new PinnedMapStore(p));

    private readonly ProjectEntry Project;
    private HashSet<string> _maps;

    /// <summary>
    /// Changes whenever a map is pinned or unpinned, so the lists can rebuild
    /// </summary>
    public int Version { get; private set; }

    private PinnedMapStore(ProjectEntry project)
    {
        Project = project;
    }

    private string FilePath => Path.Combine(Project.Descriptor.ProjectPath, ".smithbox", "MSB", "Pinned Maps.json");

    private HashSet<string> Maps => _maps ??= Load();

    public int Count => Maps.Count;

    public bool IsPinned(string mapID) => Maps.Contains(mapID);

    public void Pin(IEnumerable<string> mapIDs)
    {
        var changed = false;

        foreach (var mapID in mapIDs)
            changed |= Maps.Add(mapID);

        if (changed)
            Changed();
    }

    public void Unpin(IEnumerable<string> mapIDs)
    {
        var changed = false;

        foreach (var mapID in mapIDs)
            changed |= Maps.Remove(mapID);

        if (changed)
            Changed();
    }

    public void Clear()
    {
        if (Maps.Count == 0)
            return;

        Maps.Clear();
        Changed();
    }

    private void Changed()
    {
        Version++;
        Save();
    }

    private HashSet<string> Load()
    {
        var path = FilePath;

        if (!File.Exists(path))
            return new HashSet<string>();

        try
        {
            var text = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize(text, MapEditorJsonSerializerContext.Default.PinnedMapList);

            return new HashSet<string>(data?.Maps?.Where(e => !string.IsNullOrEmpty(e)) ?? Enumerable.Empty<string>());
        }
        catch (Exception e)
        {
            Smithbox.LogError<PinnedMapStore>(LOC.Get("MAP_List_Pins_Read_Failed", path), e);
            return new HashSet<string>();
        }
    }

    private void Save()
    {
        var path = FilePath;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            var data = new PinnedMapList { Maps = Maps.OrderBy(e => e, StringComparer.Ordinal).ToList() };
            var text = JsonSerializer.Serialize(data, MapEditorJsonSerializerContext.Default.PinnedMapList);

            StudioCore.Application.ConfigFiles.Write(path, text);
        }
        catch (Exception e)
        {
            Smithbox.LogError<PinnedMapStore>(LOC.Get("MAP_List_Pins_Write_Failed", path), e);
        }
    }
}
