using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapMarkerDataList. Markers a player placed on the world map</summary>
[GameClass("CS::WorldMapMarkerDataList", Vtable = 0x2ADAF60, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct WorldMapMarkerDataList
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 779E00.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 87AF80; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Blocks of the queue of markers</summary>
    [FieldOffset(0x18)]
    [Source("87B1F0 and 87A570 take an entry from the block table of the queue")]
    public nint EntryMap;

    /// <summary>Number of places in EntryMap</summary>
    [FieldOffset(0x20)]
    [Source("87B1F0 masks the place with it")]
    public ulong EntryMapSize;

    /// <summary>Not named yet. Seen: returned by 87B610 virtual CS::WorldMapMarkerDataList[8]; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
