#nullable enable
using SoulsFormats;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Adding and removing a cut's actors (MQB resource type 1), as undoable edits written on save.
/// <para>An actor is a resource under its HKT's resource, shown by an event in a timeline under the HKT's timeline;
/// what belongs to it (effects on its dummy polys, its own settings) hangs from it by resource parent or by timeline.
/// Its clip is the binding of its name in the HKT's Havok file.</para>
/// </summary>
public static class CutsceneActorOps
{
    /// <summary>An actor event to copy an added actor's settings from: its resource, the event, and its timeline's parameters</summary>
    public sealed record ActorTemplate(MQB.Resource Resource, MQB.Event Event, List<MQB.Parameter> TimelineParameters);

    /// <summary>
    /// An actor of the cut to copy settings from (one that isn't the player first), else of another cut of the file,
    /// else of another cutscene of the project. Every actor event has the same parameters (ZSortOffset; its timeline
    /// areaNo, blockNo, mapNo, altNo, paintRenderTargetSize, equipDispType, EventFlagId).
    /// </summary>
    public static ActorTemplate? FindTemplate(CutsceneData data, MQB mqb, MQB.Cut cut)
    {
        ActorTemplate? From(MQB m, IEnumerable<MQB.Cut> cuts)
        {
            ActorTemplate? player = null;
            foreach (var c in cuts)
                foreach (var t in c.Timelines)
                    foreach (var e in t.Events)
                    {
                        if (e.ResourceIndex < 0 || e.ResourceIndex >= m.Resources.Count || m.Resources[e.ResourceIndex].Type != CutsceneResourceTypes.Model)
                            continue;
                        var template = new ActorTemplate(CutsceneMqbOps.Clone(m.Resources[e.ResourceIndex]), CutsceneMqbOps.Clone(e),
                            t.Parameters.Select(CutsceneMqbOps.Clone).ToList());
                        if (!CutsceneStarter.IsPlayer(m.Resources[e.ResourceIndex]))
                            return template;
                        player ??= template;
                    }
            return player;
        }

        var found = From(mqb, new[] { cut }) ?? From(mqb, mqb.Cuts);
        if (found != null)
            return found;

        foreach (var file in data.Files)
        {
            try
            {
                if (file.ReadMqbOnly(data.Project) is { } other && other != mqb && From(other, other.Cuts) is { } t)
                    return t;
            }
            catch (System.InvalidOperationException)
            {
            }
        }

        return null;
    }

    /// <summary>
    /// Adds an actor to a cut: a resource of its name under the HKT's resource, shown by an event over the HKT event's
    /// frames in a new timeline under the HKT's (settings from <paramref name="template" />, one key at the origin, as
    /// vanilla actor events have), and the Havok file with its skeleton and clip, both as worked on and as the base a
    /// save's camera bake starts from. One undo step.
    /// </summary>
    public static CutsceneEditAction Add(ProjectEntry project, CutsceneFile file, MQB.Cut cut, int hktResource, MQB.Event hktEvent,
        string name, ActorTemplate template, byte[] havok, byte[] baseHavok)
    {
        var mqb = file.Mqb!;
        var hkt = mqb.Resources[hktResource];

        var resource = CutsceneMqbOps.Clone(template.Resource);
        resource.Name = name;
        resource.ParentIndex = hktResource;
        resource.Path = "";

        var e = CutsceneMqbOps.Clone(template.Event);
        e.ID = CutsceneMqbOps.NextEventId(mqb);
        e.StartFrame = hktEvent.StartFrame;
        e.Duration = hktEvent.Duration;
        e.Unk18 = hktEvent.Duration;
        e.Unk1C = hktEvent.Duration;
        e.Transforms = new List<MQB.Transform> { new() { Frame = hktEvent.StartFrame, Scale = System.Numerics.Vector3.One } };

        var add = CutsceneMqbOps.AddEvent(file, cut, e, CutsceneMqbOps.TimelineOf(cut, hktEvent),
            template.TimelineParameters.Select(CutsceneMqbOps.Clone).ToList(), resource);

        var oldHavok = file.GetHavokFile(hkt);
        var oldBase = file.GetBaseHavokFile(project, hkt);

        return new CutsceneEditAction(file,
            () =>
            {
                file.SetHavokFile(hkt, havok);
                file.SetBaseHavokFile(project, hkt, baseHavok);
                add.Execute();
            },
            () =>
            {
                add.Undo();
                if (oldHavok != null)
                    file.SetHavokFile(hkt, oldHavok);
                if (oldBase != null)
                    file.SetBaseHavokFile(project, hkt, oldBase);
            });
    }

    /// <summary>
    /// An actor moved: the HKT's Havok file with the actor's clip written again, both as worked on and as the base a
    /// save's camera bake starts from (<see cref="CutsceneActorBuilder.MoveRoot" />). One undo step; the shown cut
    /// reads its actors' clips again (<see cref="CutsceneFile.ActorClipVersion" />).
    /// </summary>
    public static CutsceneEditAction Move(ProjectEntry project, CutsceneFile file, MQB.Resource hkt, byte[] havok, byte[] baseHavok)
    {
        var oldHavok = file.GetHavokFile(hkt);
        var oldBase = file.GetBaseHavokFile(project, hkt);

        return new CutsceneEditAction(file,
            () =>
            {
                file.SetHavokFile(hkt, havok);
                file.SetBaseHavokFile(project, hkt, baseHavok);
                file.ActorClipVersion++;
            },
            () =>
            {
                if (oldHavok != null)
                    file.SetHavokFile(hkt, oldHavok);
                if (oldBase != null)
                    file.SetBaseHavokFile(project, hkt, oldBase);
                file.ActorClipVersion++;
            });
    }

    /// <summary>
    /// Takes an actor out of a cut: the events of it and of what hangs from it (by resource or by timeline), and then
    /// every resource of those that no event of the file uses any more. Timelines stay, emptied, as vanilla files have
    /// them. Its clip stays in the Havok file, bound to nothing. Null if the cut doesn't show it.
    /// </summary>
    public static CutsceneEditAction? Remove(CutsceneFile file, MQB.Cut cut, int actor)
    {
        var mqb = file.Mqb!;
        var resources = mqb.Resources;
        if (actor < 0 || actor >= resources.Count)
            return null;

        // The actor and every resource under it
        bool Under(int index)
        {
            for (int i = index, steps = 0; i >= 0 && i < resources.Count && steps <= resources.Count; i = resources[i].ParentIndex, steps++)
                if (i == actor)
                    return true;
            return false;
        }

        // Its timelines, and every timeline under them
        var timelines = cut.Timelines;
        var actorTimelines = Enumerable.Range(0, timelines.Count).Where(t => timelines[t].Events.Any(e => e.ResourceIndex == actor)).ToHashSet();
        if (actorTimelines.Count == 0)
            return null;

        bool UnderTimeline(int t)
        {
            for (int i = t, steps = 0; i >= 0 && i < timelines.Count && steps <= timelines.Count; i = timelines[i].ParentIndex, steps++)
                if (actorTimelines.Contains(i))
                    return true;
            return false;
        }

        var removedEvents = new List<(MQB.Timeline Timeline, MQB.Event Event)>();
        for (var t = 0; t < timelines.Count; t++)
            foreach (var e in timelines[t].Events)
                if (UnderTimeline(t) || Under(e.ResourceIndex))
                    removedEvents.Add((timelines[t], e));

        var removedSet = removedEvents.Select(x => x.Event).ToHashSet();

        // Resources no event left uses, among those of the removed events and the actor's own
        var stillUsed = mqb.Cuts.SelectMany(c => c.Timelines).SelectMany(t => t.Events)
            .Where(e => !removedSet.Contains(e)).Select(e => e.ResourceIndex).ToHashSet();
        var candidates = removedEvents.Select(x => x.Event.ResourceIndex)
            .Concat(Enumerable.Range(0, resources.Count).Where(Under))
            .Where(i => i >= 0 && i < resources.Count && !stillUsed.Contains(i))
            .ToHashSet();

        // Nor one a kept resource is parented to
        for (var changed = true; changed;)
        {
            changed = false;
            for (var i = 0; i < resources.Count; i++)
                if (!candidates.Contains(i) && candidates.Remove(resources[i].ParentIndex))
                    changed = true;
        }

        // As they are, to put back
        var oldResources = resources.ToList();
        var parents = oldResources.ToDictionary(r => r, r => r.ParentIndex);
        var eventIndices = mqb.Cuts.SelectMany(c => c.Timelines).SelectMany(t => t.Events).ToDictionary(e => e, e => e.ResourceIndex);
        var oldEvents = removedEvents.Select(x => x.Timeline).Distinct().ToDictionary(t => t, t => t.Events.ToList());

        var map = new Dictionary<int, int>();
        for (int i = 0, n = 0; i < oldResources.Count; i++)
            if (!candidates.Contains(i))
                map[i] = n++;

        return new CutsceneEditAction(file,
            () =>
            {
                foreach (var (timeline, events) in oldEvents)
                    timeline.Events = events.Where(e => !removedSet.Contains(e)).ToList();

                mqb.Resources = oldResources.Where((_, i) => !candidates.Contains(i)).ToList();
                foreach (var r in mqb.Resources)
                    r.ParentIndex = map.GetValueOrDefault(parents[r], -1);
                foreach (var (e, ri) in eventIndices)
                    if (map.TryGetValue(ri, out var moved))
                        e.ResourceIndex = moved;
            },
            () =>
            {
                mqb.Resources = oldResources.ToList();
                foreach (var (r, parent) in parents)
                    r.ParentIndex = parent;
                foreach (var (e, ri) in eventIndices)
                    e.ResourceIndex = ri;
                foreach (var (timeline, events) in oldEvents)
                    timeline.Events = events.ToList();
            });
    }
}
