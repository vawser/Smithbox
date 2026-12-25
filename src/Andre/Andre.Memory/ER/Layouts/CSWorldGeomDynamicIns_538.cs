using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x538. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+538")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D)]
public unsafe struct CSWorldGeomDynamicIns_538
{
    /// <summary>Not named yet. Seen: points to an object: reads its +268 (UInt32); points to an object: reads its +264 (UInt8); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rcx to D8C760.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Not named yet. Seen: passed as rdx to A673D0; passed as r9 to A67620.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: passed as rdx to 564170.</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x1C)]
    public byte Unk_1C;
}
