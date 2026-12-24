using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>hkbWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbWorld", Vtable = 0x2E26BD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA2)]
public unsafe struct hkbWorld
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public byte Unk_A0;

    [FieldOffset(0xA1)]
    public byte Unk_A1;
}
