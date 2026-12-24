using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What ActPntMan points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("ActPntMan+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct ActPntMan_10
{
    [FieldOffset(0x0)]
    public Vector4 Unk_0;

    [FieldOffset(0x74)]
    public byte Unk_74;

    [FieldOffset(0x75)]
    public byte Unk_75;

    [FieldOffset(0x76)]
    public byte Unk_76;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ActPntMan_10* Unk_88;
}
