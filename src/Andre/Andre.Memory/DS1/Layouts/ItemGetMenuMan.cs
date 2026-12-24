using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ItemGetMenuManImpl</summary>
[GameClass("NS_FRPG::ItemGetMenuManImpl", Vtable = 0xDD0DD0, Size = 0x14)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct ItemGetMenuMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
