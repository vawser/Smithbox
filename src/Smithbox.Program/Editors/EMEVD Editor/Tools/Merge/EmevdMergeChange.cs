using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>One event's fields a merge sets; null where it leaves them</summary>
public class EmevdMergeEventEdit
{
    public EMEVD.Event Event { get; init; }

    public List<EMEVD.Instruction> OldInstructions { get; init; }
    public List<EMEVD.Parameter> OldParameters { get; init; }
    public EMEVD.Event.RestBehaviorType OldRest { get; init; }
    public long OldEmptyParametersOffset { get; init; }

    public List<EMEVD.Instruction> NewInstructions;
    public List<EMEVD.Parameter> NewParameters;
    public EMEVD.Event.RestBehaviorType? NewRest;
    public long? NewEmptyParametersOffset;
}

/// <summary>
/// What a merge does to one file (Claude/Documentation/EMEVD Merge Plan.md §7): the event list, events' instruction
/// and parameter lists, rest behaviours and the file's linked files / string data, each swapped for a new one with the
/// old kept. Nothing old is changed in place (as EmevdStructureChange), so Undo restores the file exactly and Do can
/// run again (redo). No editor dependencies: the editor's action wraps it, and the survey checks it directly.
/// </summary>
public class EmevdMergeFileChange
{
    public EMEVD File { get; }

    private readonly List<EMEVD.Event> OldEvents;

    /// <summary>The event list after the merge; built by <see cref="EmevdMerge.Prepare"/></summary>
    public List<EMEVD.Event> NewEvents { get; }

    private readonly Dictionary<EMEVD.Event, EmevdMergeEventEdit> Edits = new(ReferenceEqualityComparer.Instance);

    private readonly List<long> OldLinked;
    private readonly byte[] OldStrings;
    private List<long> NewLinked;
    private byte[] NewStrings;

    public EmevdMergeFileChange(EMEVD file)
    {
        File = file;
        OldEvents = file.Events;
        NewEvents = file.Events.ToList();
        OldLinked = file.LinkedFileOffsets;
        OldStrings = file.StringData;
    }

    public IReadOnlyCollection<EmevdMergeEventEdit> EventEdits => Edits.Values;

    public EmevdMergeEventEdit EditOf(EMEVD.Event ev)
    {
        if (!Edits.TryGetValue(ev, out var edit))
        {
            edit = new EmevdMergeEventEdit
            {
                Event = ev,
                OldInstructions = ev.Instructions,
                OldParameters = ev.Parameters,
                OldRest = ev.RestBehavior,
                OldEmptyParametersOffset = ev.EmptyParametersOffset
            };
            Edits[ev] = edit;
        }

        return edit;
    }

    public void SetProperties(List<long> linked, byte[] strings)
    {
        NewLinked = linked;
        NewStrings = strings;
    }

    public void Do()
    {
        File.Events = NewEvents;

        foreach (var e in Edits.Values)
        {
            if (e.NewInstructions != null) e.Event.Instructions = e.NewInstructions;
            if (e.NewParameters != null) e.Event.Parameters = e.NewParameters;
            if (e.NewRest != null) e.Event.RestBehavior = e.NewRest.Value;
            if (e.NewEmptyParametersOffset != null) e.Event.EmptyParametersOffset = e.NewEmptyParametersOffset.Value;
        }

        if (NewLinked != null)
        {
            File.LinkedFileOffsets = NewLinked;
            File.StringData = NewStrings;
        }
    }

    public void Undo()
    {
        File.Events = OldEvents;

        foreach (var e in Edits.Values)
        {
            e.Event.Instructions = e.OldInstructions;
            e.Event.Parameters = e.OldParameters;
            e.Event.RestBehavior = e.OldRest;
            e.Event.EmptyParametersOffset = e.OldEmptyParametersOffset;
        }

        File.LinkedFileOffsets = OldLinked;
        File.StringData = OldStrings;
    }
}
