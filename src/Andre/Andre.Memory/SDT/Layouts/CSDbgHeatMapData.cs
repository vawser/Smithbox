using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgHeatMapData. Points of a heat map read from a test file, for development</summary>
[GameClass("NS_SPRJ::CSDbgHeatMapData", Vtable = 0x2BB05C0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSDbgHeatMapData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the memory at PointsBegin</summary>
    [FieldOffset(0x8)]
    [Source("constructor 1139470 clears it as a list; 113DDB0 walks it in steps of 10h")]
    public nint PointsAllocator;

    /// <summary>The points of the map, 16 bytes each: position and an int with the number of hits</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1139470 clears it as a list; 113DDB0 walks it in steps of 10h")]
    public nint PointsBegin;

    /// <summary>End of the used entries at PointsBegin</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1139470 clears it as a list; 113DDB0 walks it in steps of 10h")]
    public nint PointsEnd;

    /// <summary>End of the memory at PointsBegin</summary>
    [FieldOffset(0x20)]
    [Source("constructor 1139470 clears it as a list; 113DDB0 walks it in steps of 10h")]
    public nint PointsCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
