using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What DmgHitRecordMan points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("DmgHitRecordMan+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D)]
public unsafe struct DmgHitRecordMan_18
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x20)]
    public DmgHitRecordMan_18* Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public byte Unk_2C;
}
