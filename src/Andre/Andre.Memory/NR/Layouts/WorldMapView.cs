using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldMapViewModel. World map data: positions of the players, pins and markers; the compass of the HUD uses it too</summary>
[GameClass("CS::WorldMapViewModel", Vtable = 0x2C4A548, Size = 0x278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x278)]
public unsafe struct WorldMapView
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 1; set through 90DC80 to 0, by 84D840; set through 90DC80 to 1, by 84D840.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x18)]
    public MenuJobQueueRunner MenuJobQueueRunner;

    /// <summary>Which map picture is shown</summary>
    [FieldOffset(0x60)]
    [Source("byte of the map pattern row (90FCBD); 10 or 11 in the lobby (90F6C0)")]
    public byte MapKind;

    /// <summary>True when the local player has a position on the map</summary>
    [FieldOffset(0x64)]
    [Source("set when the local player's map position was found (90EDAF); 910EA0 does nothing without it")]
    public bool HasPlayerPosition;

    /// <summary>True while an event keeps the player off the map</summary>
    [FieldOffset(0x65)]
    [Source("60A140, called from the EMEVD actions 58CBA0, sets it; 7D8210 then empties the compass")]
    public bool IsPlayerPositionHidden;

    /// <summary>True when the local player is somewhere the map doesn't cover</summary>
    [FieldOffset(0x66)]
    [Source("set when the player's position can't be converted to the map (90EDBD); hides the compass (7D02EA)")]
    public bool IsOutsideMap;

    /// <summary>Map the local player's position belongs to</summary>
    [FieldOffset(0x68)]
    [Source("map of the local player, handed to the position converter (90EDCA, 90FFE0)")]
    public int MapId;

    /// <summary>Position of the local player in that map</summary>
    [FieldOffset(0x6C)]
    [Source("position of the local player used with MapId (90EDD0)")]
    public Vector3 PlayerPosition;

    /// <summary>List with the marker of the local player</summary>
    [FieldOffset(0x88)]
    [Source("its first entry gets the local player's direction and map position each frame (90EB00)")]
    public nint LocalPlayerMarker;

    /// <summary>End of the entries at LocalPlayerMarker</summary>
    [FieldOffset(0x90)]
    [Source("raised by 8 as the marker is added (90DC80)")]
    public nint LocalPlayerMarkerEnd;

    /// <summary>Not named yet. Seen: compared with WorldMapView&lt;CS::WorldMapViewModel&gt;+90 LocalPlayerMarkerEnd.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>List of the markers of the other players</summary>
    [FieldOffset(0xB0)]
    [Source("entries get the position and direction of each other player (90EE00); the compass reads them (7D8210)")]
    public nint PlayerMarkers;

    /// <summary>End of the entries at PlayerMarkers</summary>
    [FieldOffset(0xB8)]
    [Source("raised by 8 for each marker added (90DC80)")]
    public nint PlayerMarkersEnd;

    /// <summary>Not named yet. Seen: compared with WorldMapView&lt;CS::WorldMapViewModel&gt;+B8 PlayerMarkersEnd.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>List of the markers of world map points</summary>
    [FieldOffset(0xD8)]
    [Source("90E8F0 searches it by an id")]
    public nint PointMarkers;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of CS::WorldMapViewModel; address passed as rcx to AD30EA; address passed as rdx to 7D6C80 sets up or destroys CS::MenuViewItemList&lt;CS::WorldMapPinDataBase&gt;.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>List of the markers of pins placed by the players</summary>
    [FieldOffset(0x100)]
    [Source("9119A0 removes entries CSPinMan no longer has")]
    public nint PinMarkers;

    /// <summary>Map position given by an event for the player</summary>
    [FieldOffset(0x11C)]
    [Source("90E9E0 stores the map position an event hands in")]
    public Vector2 EventPosition;

    /// <summary>True when there is a destination on the map</summary>
    [FieldOffset(0x124)]
    [Source("the compass shows DestinationPosition when set (7D848C)")]
    public bool HasDestination;

    /// <summary>Map position of the destination</summary>
    [FieldOffset(0x128)]
    [Source("compared with the player's map position to get the compass angle (7D84AF)")]
    public Vector2 DestinationPosition;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x130)]
    public byte Unk_130;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x14C)]
    public byte Unk_14C;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Not named yet. Seen: shr 20h; tested for 0; set to 0.</summary>
    [FieldOffset(0x170)]
    public Vector4 Unk_170;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x180)]
    public Vector4 Unk_180;

    [FieldOffset(0x1A0)]
    public Vector4 Unk_1A0;

    /// <summary>Smallest zoom of the map</summary>
    [FieldOffset(0x1B4)]
    [Source("MenuCommonParam.worldMapZoomMin (90FE3A)")]
    public float MinZoom;

    /// <summary>Largest zoom of the map</summary>
    [FieldOffset(0x1B8)]
    [Source("MenuCommonParam.worldMapZoomMax (90FE43)")]
    public float MaxZoom;

    /// <summary>vtable of an embedded CS::WorldMapLegacyConverter, whose own fields aren't traced</summary>
    [FieldOffset(0x1C0)]
    public nint WorldMapLegacyConverter;

    /// <summary>vtable of an embedded CS::WorldMapAreaConverter, whose own fields aren't traced</summary>
    [FieldOffset(0x1F8)]
    public nint WorldMapAreaConverter;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x22C)]
    public byte Unk_22C;

    /// <summary>Map pattern the map was set up for</summary>
    [FieldOffset(0x234)]
    [Source("90F900 looks the id up in GameMan.MapPatterns and sets the map up again when it changes; -1 in the lobby")]
    public int MapPatternId;

    /// <summary>Not named yet. Seen: set to the result of 911BE0; compared with ; points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x240)]
    public ulong Unk_240;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Map position shown for a player outside the map</summary>
    [FieldOffset(0x254)]
    [Source("used as the map position when IsOutsideMap is set (90ED1C)")]
    public Vector2 FallbackPosition;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x268)]
    public byte Unk_268;
}
