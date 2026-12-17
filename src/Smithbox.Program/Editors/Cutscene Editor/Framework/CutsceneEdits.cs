#nullable enable
using SoulsFormats;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// An undoable change to a cutscene's MQB, as a pair of closures. Marks the file changed, and puts its changed state
/// back on undo.
/// </summary>
public class CutsceneEditAction : EditorAction
{
    private readonly CutsceneFile File;
    private readonly Action Do;
    private readonly Action UndoChange;
    private readonly bool WasDirty;

    public CutsceneEditAction(CutsceneFile file, Action execute, Action undo)
    {
        File = file;
        Do = execute;
        UndoChange = undo;
        WasDirty = file.IsDirty;
    }

    public override ActionEvent Execute()
    {
        Do();
        File.IsDirty = true;
        return ActionEvent.NoEvent;
    }

    public override ActionEvent Undo()
    {
        UndoChange();
        File.IsDirty = WasDirty;
        return ActionEvent.NoEvent;
    }

    /// <summary>An action that sets a value, from what it is now to what it should be</summary>
    public static CutsceneEditAction Set<T>(CutsceneFile file, Func<T> get, Action<T> set, T value)
    {
        var before = get();
        return new CutsceneEditAction(file, () => set(value), () => set(before));
    }
}

/// <summary>
/// What editing an MQB needs that the format doesn't give: deep copies of its objects, new event IDs, and the rules
/// the vanilla files keep (Claude/Tools/MqbFieldSurvey, ER):
/// <list type="bullet">
/// <item>Event IDs are unique within a file, and below 100000: a new event takes the highest + 1.</item>
/// <item>Unk18 always equals Unk1C. For models, cameras, offsets and HKTs both equal Duration; for other types they are
/// mostly 101. A new duration carries them along when they equalled the old one.</item>
/// <item>New events go in a timeline of their own, appended to the cut, so no timeline index (ParentIndex) moves.
/// Deleting an event leaves its timeline, empty, which vanilla files also have.</item>
/// </list>
/// </summary>
public static class CutsceneMqbOps
{
    public static int NextEventId(MQB mqb)
    {
        var max = 0;
        foreach (var cut in mqb.Cuts)
            foreach (var timeline in cut.Timelines)
                foreach (var e in timeline.Events)
                    max = Math.Max(max, e.ID);

        return max + 1;
    }

    /// <summary>The new Unk18/Unk1C for a new duration: carried along if they equalled the old one, else kept.</summary>
    public static int Unk18For(MQB.Event e, int newDuration) => e.Unk18 == e.Duration ? newDuration : e.Unk18;

    /// <summary>
    /// Sets an event's duration, carrying Unk18 and Unk1C along each where it equalled the old one. Each is carried on
    /// its own: a few vanilla events have them differ (101 and 41), which a length change and its reverse must keep.
    /// </summary>
    public static void SetDuration(MQB.Event e, int duration)
    {
        var unk18 = Unk18For(e, duration);
        var unk1C = e.Unk1C == e.Duration ? duration : e.Unk1C;
        e.Duration = duration;
        e.Unk18 = unk18;
        e.Unk1C = unk1C;
    }

    /// <summary>The timeline holding an event in a cut, -1 if none</summary>
    public static int TimelineOf(MQB.Cut cut, MQB.Event e)
    {
        for (var t = 0; t < cut.Timelines.Count; t++)
            if (cut.Timelines[t].Events.Contains(e))
                return t;
        return -1;
    }

    // ---- copies

    public static MQB.Event Clone(MQB.Event e) => new()
    {
        ID = e.ID,
        ResourceIndex = e.ResourceIndex,
        StartFrame = e.StartFrame,
        Duration = e.Duration,
        Unk14 = e.Unk14,
        Unk18 = e.Unk18,
        Unk1C = e.Unk1C,
        Unk20 = e.Unk20,
        Parameters = e.Parameters.Select(Clone).ToList(),
        Transforms = e.Transforms.Select(Clone).ToList()
    };

    public static MQB.Resource Clone(MQB.Resource r) => new()
    {
        Name = r.Name,
        ParentIndex = r.ParentIndex,
        Type = r.Type,
        Parameters = r.Parameters.Select(Clone).ToList(),
        Path = r.Path
    };

    public static MQB.Parameter Clone(MQB.Parameter p) => new()
    {
        Name = p.Name,
        Type = p.Type,
        MemberCount = p.MemberCount,
        Value = p.Value is byte[] bytes ? bytes.ToArray() : p.Value,
        Sequences = p.Sequences.Select(s => new MQB.Parameter.Sequence
        {
            ValueType = s.ValueType,
            PointType = s.PointType,
            ValueIndex = s.ValueIndex,
            Points = s.Points.Select(pt => new MQB.Parameter.Sequence.Point
            {
                Value = pt.Value,
                Unk08 = pt.Unk08,
                Unk10 = pt.Unk10,
                Unk14 = pt.Unk14
            }).ToList()
        }).ToList()
    };

    public static MQB.Transform Clone(MQB.Transform t) => new()
    {
        Frame = t.Frame,
        Translation = t.Translation,
        Unk10 = t.Unk10,
        Unk1C = t.Unk1C,
        Rotation = t.Rotation,
        Unk34 = t.Unk34,
        Unk40 = t.Unk40,
        Scale = t.Scale,
        Unk58 = t.Unk58,
        Unk64 = t.Unk64
    };

    // ---- structure

    /// <summary>
    /// An action adding an event in a new timeline at the end of the cut, under <paramref name="parentTimeline" />,
    /// and, if given, a new resource at the end of the resource list for it to use.
    /// </summary>
    public static CutsceneEditAction AddEvent(CutsceneFile file, MQB.Cut cut, MQB.Event e, int parentTimeline,
        List<MQB.Parameter> timelineParameters, MQB.Resource? newResource)
    {
        var mqb = file.Mqb!;
        var timeline = new MQB.Timeline
        {
            ParentIndex = parentTimeline,
            Parameters = timelineParameters,
            Events = new List<MQB.Event> { e }
        };

        return new CutsceneEditAction(file,
            () =>
            {
                if (newResource != null)
                {
                    mqb.Resources.Add(newResource);
                    e.ResourceIndex = mqb.Resources.Count - 1;
                }

                cut.Timelines.Add(timeline);
            },
            () =>
            {
                // Added last, so they are last: taken off the end
                cut.Timelines.Remove(timeline);
                if (newResource != null)
                    mqb.Resources.Remove(newResource);
            });
    }

    /// <summary>
    /// An action copying an event into a timeline of its own beside it (the same parent), with a new ID. With
    /// <paramref name="newResource" />, the copy gets a copy of the resource too, so it can be told apart (a second
    /// subtitle, light, SFX).
    /// </summary>
    public static CutsceneEditAction Duplicate(CutsceneFile file, MQB.Cut cut, MQB.Event e, bool newResource)
    {
        var mqb = file.Mqb!;
        var t = TimelineOf(cut, e);
        var source = t >= 0 ? cut.Timelines[t] : null;

        var copy = Clone(e);
        copy.ID = NextEventId(mqb);

        MQB.Resource? resource = null;
        if (newResource && e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count)
        {
            resource = Clone(mqb.Resources[e.ResourceIndex]);
            resource.Name = UniqueName(mqb, resource.Name);
        }

        return AddEvent(file, cut, copy, source?.ParentIndex ?? -1,
            source?.Parameters.Select(Clone).ToList() ?? new List<MQB.Parameter>(), resource);
    }

    /// <summary>An action taking an event out of its timeline, which stays (empty if it was the only one)</summary>
    public static CutsceneEditAction? Delete(CutsceneFile file, MQB.Cut cut, MQB.Event e)
    {
        var t = TimelineOf(cut, e);
        if (t < 0)
            return null;

        var timeline = cut.Timelines[t];
        var index = timeline.Events.IndexOf(e);

        return new CutsceneEditAction(file,
            () => timeline.Events.Remove(e),
            () => timeline.Events.Insert(Math.Min(index, timeline.Events.Count), e));
    }

    /// <summary>A resource name the file doesn't use yet: the name with _2, _3... after its stem</summary>
    public static string UniqueName(MQB mqb, string name)
    {
        var names = mqb.Resources.Select(r => r.Name).ToHashSet(StringComparer.Ordinal);
        if (!names.Contains(name))
            return name;

        var stem = name;
        var underscore = name.LastIndexOf('_');
        if (underscore > 0 && int.TryParse(name[(underscore + 1)..], out _))
            stem = name[..underscore];

        for (var i = 2; ; i++)
        {
            var candidate = $"{stem}_{i}";
            if (!names.Contains(candidate))
                return candidate;
        }
    }

    /// <summary>The cut's HKT timelines whose parent timeline holds no offset.sib: what stays at the origin</summary>
    public static List<int> UnplacedHkts(MQB mqb, MQB.Cut cut)
    {
        bool Has(int t, int type) => t >= 0 && t < cut.Timelines.Count && cut.Timelines[t].Events.Any(e =>
            e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count && mqb.Resources[e.ResourceIndex].Type == type);

        return Enumerable.Range(0, cut.Timelines.Count)
            .Where(t => Has(t, CutsceneResourceTypes.Animation) && !Has(cut.Timelines[t].ParentIndex, CutsceneResourceTypes.Offset))
            .ToList();
    }

    /// <summary>
    /// An action giving each HKT of the cut that has none an offset.sib, laid out as the vanilla files have them
    /// (Claude/Tools/CutsceneSurvey): a resource "offset.sib" (type 265, no parent, no path, no parameters), and a
    /// timeline just before the HKT's, under the HKT's old parent, with one event over the HKT event's frames and two
    /// keys at its first and last frame. The HKT's timeline goes under it. The keys are at the origin, so nothing moves
    /// until the placement is edited. Null if every HKT has one.
    /// </summary>
    public static CutsceneEditAction? AddOffsets(CutsceneFile file, MQB.Cut cut)
    {
        var mqb = file.Mqb!;
        var targets = UnplacedHkts(mqb, cut).ToHashSet();
        if (targets.Count == 0)
            return null;

        var oldTimelines = cut.Timelines.ToList();
        var oldParents = oldTimelines.Select(t => t.ParentIndex).ToList();

        // Where each old timeline goes, with an offset timeline in front of each target
        var newIndex = new int[oldTimelines.Count];
        for (int t = 0, n = 0; t < oldTimelines.Count; t++)
        {
            if (targets.Contains(t))
                n++;
            newIndex[t] = n++;
        }

        int Map(int parent) => parent >= 0 && parent < newIndex.Length ? newIndex[parent] : -1;

        var nextId = NextEventId(mqb);
        var resources = new List<MQB.Resource>();
        var newTimelines = new List<MQB.Timeline>();
        var newParents = new List<int>();

        for (var t = 0; t < oldTimelines.Count; t++)
        {
            var timeline = oldTimelines[t];
            if (targets.Contains(t))
            {
                var hkt = timeline.Events.First(e => e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count &&
                                                     mqb.Resources[e.ResourceIndex].Type == CutsceneResourceTypes.Animation);
                var duration = Math.Max(1, hkt.Duration);

                var resource = new MQB.Resource
                {
                    Name = "offset.sib",
                    ParentIndex = -1,
                    Type = CutsceneResourceTypes.Offset,
                    Parameters = new List<MQB.Parameter>(),
                    Path = ""
                };

                var e = new MQB.Event
                {
                    ID = nextId++,
                    ResourceIndex = mqb.Resources.Count + resources.Count,
                    StartFrame = hkt.StartFrame,
                    Duration = duration,
                    Unk18 = duration,
                    Unk1C = duration,
                    Parameters = new List<MQB.Parameter>(),
                    Transforms = new List<MQB.Transform>
                    {
                        new() { Frame = hkt.StartFrame, Scale = Vector3.One },
                        new() { Frame = hkt.StartFrame + duration - 1, Scale = Vector3.One }
                    }
                };

                resources.Add(resource);

                var offset = new MQB.Timeline { Parameters = new List<MQB.Parameter>(), Events = new List<MQB.Event> { e } };
                newTimelines.Add(offset);
                newParents.Add(Map(oldParents[t]));

                newTimelines.Add(timeline);
                newParents.Add(newTimelines.Count - 2);
            }
            else
            {
                newTimelines.Add(timeline);
                newParents.Add(Map(oldParents[t]));
            }
        }

        return new CutsceneEditAction(file,
            () =>
            {
                mqb.Resources.AddRange(resources);
                for (var i = 0; i < newTimelines.Count; i++)
                    newTimelines[i].ParentIndex = newParents[i];
                cut.Timelines = newTimelines.ToList();
            },
            () =>
            {
                cut.Timelines = oldTimelines.ToList();
                for (var i = 0; i < oldTimelines.Count; i++)
                    oldTimelines[i].ParentIndex = oldParents[i];
                foreach (var r in resources)
                    mqb.Resources.Remove(r);
            });
    }

    /// <summary>The types an event can be added of from a template: not the ones that need the cut's Havok data</summary>
    public static bool CanTemplate(int type) => type is not (CutsceneResourceTypes.Model or CutsceneResourceTypes.Camera
        or CutsceneResourceTypes.Offset or CutsceneResourceTypes.Animation);
}
