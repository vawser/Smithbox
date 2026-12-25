using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x548. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+548")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct CSWorldGeomDynamicIns_548
{
    /// <summary>Not named yet. Seen: points to an object: reads its +274 (UInt8); points to an object: reads its +278 (UInt32); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to ED6760.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: passed as rdx to 572D60; passed as rdx to 581800.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;
}
