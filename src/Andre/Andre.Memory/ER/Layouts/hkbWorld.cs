using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>hkbWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("hkbWorld", Vtable = 0x2D4BB10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA2)]
public unsafe struct hkbWorld
{
    [FieldOffset(0x0)]
    public hkReferencedObject Base;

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
