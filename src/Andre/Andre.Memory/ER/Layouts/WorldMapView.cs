using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapViewModel. World map data: positions of the player, other players, pins and markers; the compass of the HUD uses it too</summary>
[GameClass("CS::WorldMapViewModel", Vtable = 0x2ADD450, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct WorldMapView
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>True while an event keeps the player off the map</summary>
    [FieldOffset(0x10)]
    [Source("5F7440, reached from the EMEVD actions 56CF80, sets it; 777950 then empties the compass")]
    public bool IsPlayerPositionHidden;

    /// <summary>Map the local player's position belongs to</summary>
    [FieldOffset(0x14)]
    [Source("8880E0 stores the map of the player with PlayerPosition")]
    public int MapId;

    /// <summary>Position of the local player in that map</summary>
    [FieldOffset(0x18)]
    [Source("8880E0 stores the converted position of the player")]
    public Vector3 PlayerPosition;

    /// <summary>Which map picture the player is on, -1 for none</summary>
    [FieldOffset(0x24)]
    [Source("8880E0 searches the map converters; -1 when none covers the position")]
    public int MapKind;

    /// <summary>Position of the player on the map picture</summary>
    [FieldOffset(0x28)]
    [Source("written with MapKind (8880E0), compared with the map markers")]
    public Vector2 PlayerMapPosition;

    /// <summary>Direction the player looks in on the map, in degrees</summary>
    [FieldOffset(0x34)]
    [Source("direction of the player turned into degrees plus 180 (8880E0)")]
    public float PlayerDirection;

    /// <summary>vtable of an embedded CS::MenuViewItemListBase, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint MenuViewItemListBase;

    /// <summary>List of the markers of the other players</summary>
    [FieldOffset(0x88)]
    [Source("constructor 886A50 adds one CS::WorldMapRemotePlayerData of 0x60 bytes for each of the 5 other players")]
    public nint PlayerMarkers;

    /// <summary>End of the entries at PlayerMarkers</summary>
    [FieldOffset(0x90)]
    [Source("end of the entries (886A50)")]
    public nint PlayerMarkersEnd;

    /// <summary>Not named yet. Seen: compared with WorldMapView&lt;CS::WorldMapViewModel&gt;+90 PlayerMarkersEnd; set to a calculation with the result of 88A870; sub WorldMapView&lt;CS::WorldMapViewModel&gt;+90 PlayerMarkersEnd.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Map position given by an event for the player</summary>
    [FieldOffset(0xA0)]
    [Source("887FB0 stores the map position an event hands in")]
    public Vector2 EventPosition;

    /// <summary>True when there is a destination on the map</summary>
    [FieldOffset(0xA9)]
    [Source("777950 then points the compass at DestinationPosition")]
    public bool HasDestination;

    /// <summary>Map position of the destination</summary>
    [FieldOffset(0xAC)]
    [Source("779BB0 works out the direction to it for the compass (777950)")]
    public Vector2 DestinationPosition;

    /// <summary>Map picture the destination is on, -1 for none</summary>
    [FieldOffset(0xB4)]
    [Source("converted like MapKind before it is used (889300 in 777950)")]
    public sbyte DestinationMapKind;

    /// <summary>Not named yet. Seen: copied to another object; set to 2.</summary>
    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xC0)]
    public WorldMapLegacyConverter WorldMapLegacyConverter;

    /// <summary>Number of map areas that have a converter</summary>
    [FieldOffset(0x280)]
    [Source("8880E0 walks this many CS::WorldMapAreaConverter of 0x30 bytes from F8")]
    public ulong MapAreaCount;

    /// <summary>Not named yet. Seen: is an index into a table; inc; set to 0.</summary>
    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    /// <summary>vtable of an embedded CS::MenuViewItemListBase, whose own fields aren't traced</summary>
    [FieldOffset(0x2D8)]
    public nint MenuViewItemListBase_2D8;

    /// <summary>List of the pins of the sites of grace</summary>
    [FieldOffset(0x2E8)]
    [Source("constructor 886A50 adds a CS::WorldMapWarpPinData of 0x350 bytes for each BonfireWarpParam row")]
    public nint WarpPins;

    /// <summary>End of the entries at WarpPins</summary>
    [FieldOffset(0x2F0)]
    [Source("raised by 0x350 for each pin (886A50)")]
    public nint WarpPinsEnd;

    /// <summary>Not named yet. Seen: compared with WorldMapView&lt;CS::WorldMapViewModel&gt;+2F0 WarpPinsEnd; sub WorldMapView&lt;CS::WorldMapViewModel&gt;+2F0 WarpPinsEnd; sub WorldMapView&lt;CS::WorldMapViewModel&gt;+2E8 WarpPins.</summary>
    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>Markers placed by the player that show the way</summary>
    [FieldOffset(0x300)]
    [Source("constructor 87A1A0; 8880E0 removes a marker the player has reached (MenuCommonParam.markerGoalThreshold)")]
    public WorldMapMarkerDataList Markers;

    /// <summary>Memo markers placed by the player</summary>
    [FieldOffset(0x340)]
    [Source("constructor 87A1A0; shown on the compass up to MenuCommonParam.compassMemoDispDistance (777950)")]
    public WorldMapMarkerDataList Memos;

    /// <summary>vtable of an embedded CS::WorldMapUnsearchedMask, whose own fields aren't traced</summary>
    [FieldOffset(0x380)]
    public nint WorldMapUnsearchedMask;

    /// <summary>Bits of the uncovered pieces of each map picture</summary>
    [FieldOffset(0x39C)]
    [Source("constructor 886A50 fills them through _GetMapVariation (889770) from WorldMapPieceParam.openEventFlagId")]
    public fixed int MapVariations[8];

    /// <summary>True when the light beams of the markers have to be made again</summary>
    [FieldOffset(0x3C4)]
    [Source("set when a marker is removed (8880E0) or by 7EEC50; 889360 then makes the light beams again")]
    public bool AreMarkerBeamsOutdated;
}
