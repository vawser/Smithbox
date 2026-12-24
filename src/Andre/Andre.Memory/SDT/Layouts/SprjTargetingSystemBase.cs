using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTargetingSystemBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjTargetingSystemBase", Vtable = 0x2963FE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5F)]
public unsafe struct SprjTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x28)]
    public float Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x31)]
    public byte Unk_31;

    [FieldOffset(0x32)]
    public byte Unk_32;

    [FieldOffset(0x33)]
    public byte Unk_33;

    [FieldOffset(0x35)]
    public byte Unk_35;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x5A)]
    public ushort Unk_5A;

    [FieldOffset(0x5E)]
    public byte Unk_5E;
}
