using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4LocationBodyScaleModifier</summary>
[GameClass("CS::CSFD4LocationBodyScaleModifier", Vtable = 0x2C8FD20, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSFD4LocationBodyScaleModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationPose Base;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;
}
