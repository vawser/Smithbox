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

    [FieldOffset(0x65)]
    public byte Unk_65;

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

    /// <summary>vtable of an embedded CS::WorldMapPinDataList&lt;CS::WorldMapPlayerData *&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint WorldMapPinDataList_WorldMapPlayerData;

    /// <summary>List with the marker of the local player</summary>
    [FieldOffset(0x88)]
    [Source("its first entry gets the local player's direction and map position each frame (90EB00)")]
    public nint LocalPlayerMarker;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>vtable of an embedded CS::WorldMapPinDataList&lt;CS::WorldMapPlayerData *&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint WorldMapPinDataList_WorldMapPlayerData_A0;

    /// <summary>List of the markers of the other players</summary>
    [FieldOffset(0xB0)]
    [Source("entries get the position and direction of each other player (90EE00); the compass reads them (7D8210)")]
    public nint PlayerMarkers;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>vtable of an embedded CS::WorldMapPinDataList&lt;CS::WorldMapPointPinData *&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0xC8)]
    public nint WorldMapPinDataList_WorldMapPointPinData;

    /// <summary>List of the markers of world map points</summary>
    [FieldOffset(0xD8)]
    [Source("90E8F0 searches it by an id")]
    public nint PointMarkers;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>List of the markers of pins placed by the players</summary>
    [FieldOffset(0x100)]
    [Source("9119A0 removes entries CSPinMan no longer has")]
    public nint PinMarkers;

    /// <summary>True when there is a destination on the map</summary>
    [FieldOffset(0x124)]
    [Source("the compass shows DestinationPosition when set (7D848C)")]
    public bool HasDestination;

    /// <summary>Map position of the destination</summary>
    [FieldOffset(0x128)]
    [Source("compared with the player's map position to get the compass angle (7D84AF)")]
    public Vector2 DestinationPosition;

    [FieldOffset(0x130)]
    public byte Unk_130;

    [FieldOffset(0x14C)]
    public byte Unk_14C;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    [FieldOffset(0x170)]
    public Vector4 Unk_170;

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

    [FieldOffset(0x22C)]
    public byte Unk_22C;

    /// <summary>Map pattern the map was set up for</summary>
    [FieldOffset(0x234)]
    [Source("90F900 looks the id up in GameMan.MapPatterns and sets the map up again when it changes; -1 in the lobby")]
    public int MapPatternId;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x248)]
    public ulong Unk_248;

    /// <summary>Map position shown for a player outside the map</summary>
    [FieldOffset(0x254)]
    [Source("used as the map position when IsOutsideMap is set (90ED1C)")]
    public Vector2 FallbackPosition;

    [FieldOffset(0x268)]
    public byte Unk_268;
}
