#nullable enable
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>A cut that can start a new one: it has the player and one camera. What the starter list shows.</summary>
public sealed record CutsceneStarterSource(string FileName, string CutName, int Duration, float Framerate, int OtherActors);

/// <summary>
/// A starter cut: a cut stripped down to the player (c0000_0000), one camera, and the HKTs and offset.sib they hang
/// from, with the Havok files of those HKTs. It plays straight away, so a modder can move it, key the camera and add
/// events, instead of starting from an empty cut that can't hold a camera or an actor (their events need the cut's
/// Havok data, which only a copied cut brings).
/// <para>The Havok files are taken whole: the other actors' clips stay in them, but no resource of the new cut binds
/// them.</para>
/// </summary>
public static class CutsceneStarter
{
    public const string PlayerName = "c0000_0000";

    public static bool IsPlayer(MQB.Resource r) =>
        r.Type == CutsceneResourceTypes.Model && string.Equals(r.Name, PlayerName, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Whether a cut can be a starter: its events show the player and exactly one camera, both under an HKT. Gives the
    /// number of other actors it shows, null if it can't.
    /// </summary>
    public static int? Describe(MQB mqb, MQB.Cut cut)
    {
        var shown = new HashSet<int>();
        foreach (var t in cut.Timelines)
            foreach (var e in t.Events)
                if (e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count)
                    shown.Add(e.ResourceIndex);

        var cameras = shown.Where(i => mqb.Resources[i].Type == CutsceneResourceTypes.Camera).ToList();
        var players = shown.Where(i => IsPlayer(mqb.Resources[i])).ToList();
        if (cameras.Count != 1 || players.Count != 1)
            return null;

        if (!UnderHkt(mqb.Resources, cameras[0]) || !UnderHkt(mqb.Resources, players[0]))
            return null;

        return shown.Count(i => mqb.Resources[i].Type == CutsceneResourceTypes.Model) - 1;
    }

    private static bool UnderHkt(IReadOnlyList<MQB.Resource> resources, int index)
    {
        // Bounded, in case a file's parents loop
        for (int i = resources[index].ParentIndex, steps = 0; i >= 0 && i < resources.Count && steps < resources.Count; i = resources[i].ParentIndex, steps++)
            if (resources[i].Type == CutsceneResourceTypes.Animation)
                return true;
        return false;
    }

    /// <summary>
    /// A copied cut cut down to a starter: the events of the player, the camera and their HKTs and offsets, the
    /// timelines that hold them (and those timelines' parents), those resources, and the Havok folders of the kept
    /// HKTs. Null if the cut has no player or not exactly one camera.
    /// </summary>
    public static CutsceneCutClipboard? Strip(CutsceneCutClipboard clip)
    {
        var resources = clip.Resources;
        var shown = clip.Cut.Timelines.SelectMany(t => t.Events).Select(e => e.ResourceIndex).Where(resources.ContainsKey).ToHashSet();

        var cameras = shown.Where(i => resources[i].Copy.Type == CutsceneResourceTypes.Camera).ToList();
        var players = shown.Where(i => IsPlayer(resources[i].Copy)).ToList();
        if (cameras.Count != 1 || players.Count != 1)
            return null;

        // The player, the camera, and what they hang from
        var kept = new HashSet<int>();
        foreach (var start in new[] { players[0], cameras[0] })
            for (var i = start; resources.ContainsKey(i) && kept.Add(i);)
                i = resources[i].Copy.ParentIndex;

        // The timelines holding their events, and those timelines' parents, in their order
        var timelines = clip.Cut.Timelines;
        var keepTimeline = new bool[timelines.Count];
        for (var t = 0; t < timelines.Count; t++)
        {
            if (!timelines[t].Events.Any(e => kept.Contains(e.ResourceIndex)))
                continue;

            for (int p = t, steps = 0; p >= 0 && p < timelines.Count && !keepTimeline[p] && steps < timelines.Count; p = timelines[p].ParentIndex, steps++)
                keepTimeline[p] = true;
        }

        // An HKT's offset.sib is tied to it by the timeline tree alone (its resource has no parent, nor the HKT's): the
        // offset.sib events of the kept timelines are kept, with their resources
        for (var t = 0; t < timelines.Count; t++)
            if (keepTimeline[t])
                foreach (var e in timelines[t].Events)
                    if (resources.TryGetValue(e.ResourceIndex, out var r) && r.Copy.Type == CutsceneResourceTypes.Offset)
                        kept.Add(e.ResourceIndex);

        var newIndex = new Dictionary<int, int>();
        for (var t = 0; t < timelines.Count; t++)
            if (keepTimeline[t])
                newIndex[t] = newIndex.Count;

        var cut = new MQB.Cut
        {
            Name = clip.Cut.Name,
            Unk44 = clip.Cut.Unk44,
            Duration = clip.Cut.Duration,
            Timelines = Enumerable.Range(0, timelines.Count).Where(t => keepTimeline[t]).Select(t => new MQB.Timeline
            {
                ParentIndex = newIndex.GetValueOrDefault(timelines[t].ParentIndex, -1),
                Parameters = timelines[t].Parameters,
                Events = timelines[t].Events.Where(e => kept.Contains(e.ResourceIndex)).ToList()
            }).ToList()
        };

        var keptResources = new SortedDictionary<int, (MQB.Resource Original, MQB.Resource Copy)>();
        foreach (var i in kept)
            keptResources[i] = resources[i];

        var folders = kept.Where(i => resources[i].Copy.Type == CutsceneResourceTypes.Animation)
            .Select(i => CutsceneFile.CutFolderOf(resources[i].Copy.Path))
            .OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var havok = new Dictionary<string, CutsceneFile.CutHavok>(StringComparer.OrdinalIgnoreCase);
        foreach (var (folder, h) in clip.Havok)
            if (folders.Contains(folder))
                havok[folder] = h;

        return new CutsceneCutClipboard
        {
            SourceFile = clip.SourceFile,
            SourceName = clip.SourceName,
            Framerate = clip.Framerate,
            Cut = cut,
            Resources = keptResources,
            Havok = havok
        };
    }

    /// <summary>A starter from a source cut, read now (the source is loaded if it wasn't). Null with the reason logged.</summary>
    public static CutsceneCutClipboard? From(CutsceneData data, CutsceneStarterSource source)
    {
        var project = data.Project;
        var file = data.Files.FirstOrDefault(f => string.Equals(f.Name, source.FileName, StringComparison.OrdinalIgnoreCase));
        if (file == null || !file.Load(project))
        {
            Smithbox.LogError(typeof(CutsceneStarter), LOC.Get("CUTSCENE_Starter_Source_Missing", source.FileName, source.CutName));
            return null;
        }

        var cut = file.Mqb!.Cuts.FirstOrDefault(c => string.Equals(c.Name, source.CutName, StringComparison.OrdinalIgnoreCase));
        var starter = cut != null ? Strip(CutsceneCutOps.Copy(project, file, cut)) : null;
        if (starter == null)
            Smithbox.LogError(typeof(CutsceneStarter), LOC.Get("CUTSCENE_Starter_Source_Missing", source.FileName, source.CutName));

        return starter;
    }
}

/// <summary>
/// The project's cuts that can start a new one (<see cref="CutsceneStarter.Describe" />), read in the background the
/// first time they are asked for. Only the MQBs are read. Fewest other actors first, then shortest.
/// </summary>
public class CutsceneStarterIndex
{
    private readonly ProjectEntry Project;
    private readonly Func<IReadOnlyList<CutsceneFile>> GetFiles;
    private Task<List<CutsceneStarterSource>>? Build;

    public CutsceneStarterIndex(ProjectEntry project, Func<IReadOnlyList<CutsceneFile>> getFiles)
    {
        Project = project;
        GetFiles = getFiles;
    }

    public bool IsReady => Build is { IsCompletedSuccessfully: true };
    public bool IsBuilding => Build is { IsCompleted: false };

    public void Start()
    {
        if (Build != null)
            return;

        var files = GetFiles().Where(f => !f.IsNew).ToList();
        var project = Project;

        Build = Task.Run(() =>
        {
            var sources = new List<CutsceneStarterSource>();
            foreach (var file in files)
            {
                // A loaded cutscene's MQB can be edited meanwhile on the main thread: one that changes under the read
                // is skipped
                try
                {
                    var mqb = file.ReadMqbOnly(project);
                    if (mqb == null)
                        continue;

                    foreach (var cut in mqb.Cuts)
                        if (CutsceneStarter.Describe(mqb, cut) is { } others)
                            sources.Add(new CutsceneStarterSource(file.Name, cut.Name, cut.Duration, mqb.Framerate > 0 ? mqb.Framerate : 30, others));
                }
                catch (InvalidOperationException)
                {
                }
            }

            return sources.OrderBy(s => s.OtherActors).ThenBy(s => s.Duration)
                .ThenBy(s => s.FileName, StringComparer.OrdinalIgnoreCase).ThenBy(s => s.CutName, StringComparer.OrdinalIgnoreCase).ToList();
        });
    }

    /// <summary>The sources, empty until they are read</summary>
    public IReadOnlyList<CutsceneStarterSource> Sources => IsReady ? Build!.Result : Array.Empty<CutsceneStarterSource>();
}
