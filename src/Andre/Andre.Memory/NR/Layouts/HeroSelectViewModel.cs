using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HeroSelectViewModel</summary>
[GameClass("CS::HeroSelectViewModel", Vtable = 0x2C484B8, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct HeroSelectViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
