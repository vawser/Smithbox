using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CsBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct CsBudgetMonitorImpl
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x70)]
    public uint Unk_70;
}
