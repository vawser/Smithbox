using SoulsFormats;
using System.Collections.Generic;

namespace StudioCore.Editors.TimeActEditor;

/// <summary>
/// The event groups of the project's game (<see cref="TimeActGroupMap"/>), by event type
/// </summary>
public class TimeActGroupLookup
{
    public static readonly TimeActGroupLookup Empty = new(null);

    private readonly Dictionary<int, TimeActGroupMapEntry> Entries = new();

    /// <summary>
    /// Whether the game runs events through their groups, so an event outside of them never runs
    /// </summary>
    public bool EventsNeedGroups { get; }

    public TimeActGroupLookup(TimeActGroupMap map)
    {
        EventsNeedGroups = map?.EventsNeedGroups ?? false;

        foreach (var entry in map?.Groups ?? new())
        {
            Entries.TryAdd(entry.EventType, entry);
        }
    }

    public TimeActGroupMapEntry Find(int eventType) => Entries.GetValueOrDefault(eventType);
}

/// <summary>
/// Makes the event group for an event added to an animation, the way the game's own files have them. Going by
/// Tools/TaeTemplateSurvey groupmap over vanilla ER, NR, AC6, SDT, DS3, DES and DB_NT (2026-11-12):
/// - most groups hold a single event (ER 69%, DS3 74%, SDT 80%), and the events of one type in an animation
///   are usually spread over groups of their own (ER 86%), so each new event gets a new group;
/// - the group type is set by the event type, but is often not the same number (ER type 129 is in group type 128),
///   and over 99% of each type's events use one group type, which TAE/{Game}/Groups.json records;
/// - the group data type is 0 in every game but Demon's Souls, rather than the event type.
/// In ER, NR, AC6, SDT, DS3 and DB_NT every event is in a group (2026-12-22), and ER runs events only through them
/// (1426523D0), so there an animation without groups gets its first one with the event. Most Demon's Souls animations and
/// all of DS1's have events but no groups, and stay without.
/// </summary>
public static class TimeActEventGroups
{
    /// <summary>
    /// A new group for an event of the type, or null if the animation doesn't use groups. Types the game's files
    /// never put in a group fall back to a group of their own type, with data type 0.
    /// </summary>
    public static TAE.EventGroup Create(TAE.Animation animation, int eventType, TimeActGroupLookup lookup)
    {
        if (!UsesGroups(animation, lookup))
            return null;

        var entry = lookup?.Find(eventType);

        var group = new TAE.EventGroup(entry?.GroupType ?? eventType);
        group.GroupData.DataType = (TAE.EventGroup.EventGroupDataType)(entry?.DataType ?? 0);

        return group;
    }

    /// <summary>
    /// Whether the events of the animation have to be in groups
    /// </summary>
    public static bool UsesGroups(TAE.Animation animation, TimeActGroupLookup lookup) =>
        animation.EventGroups.Count > 0 || lookup is { EventsNeedGroups: true };

    /// <summary>
    /// Whether the event is in none of the animation's groups
    /// </summary>
    public static bool IsUngrouped(TAE.Animation animation, TAE.Event ev) =>
        ev.Group == null || !animation.EventGroups.Contains(ev.Group);
}
