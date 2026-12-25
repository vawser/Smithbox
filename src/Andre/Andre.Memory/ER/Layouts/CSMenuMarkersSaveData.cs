using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuMarkersSaveData. Map markers of the player, kept in the save slot</summary>
[GameClass("CS::CSMenuMarkersSaveData", Vtable = 0x2AC7200, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSMenuMarkersSaveData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of the map markers in the save slot, 16 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("819F80 stores its argument; 81A200 looks through it for a free place, one with a negative first value")]
    public nint Markers;

    /// <summary>Number of places in Markers</summary>
    [FieldOffset(0x10)]
    [Source("819F80 stores its argument; 81A200 adds nothing once as many are in use")]
    public ulong MarkerCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 818DA0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to the result of 81B550; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Number of markers the player has placed</summary>
    [FieldOffset(0x40)]
    [Source("81A200 compares it with MarkerCount before it adds a marker; 819F80 tests it for an empty list")]
    public ulong UsedMarkerCount;

    /// <summary>Number given to the newest marker, used to sort them by age</summary>
    [FieldOffset(0x48)]
    [Source("81A200 adds one and stores it in the new marker; 819F80 reads it back from the newest marker")]
    public int LastMarkerOrder;
}
