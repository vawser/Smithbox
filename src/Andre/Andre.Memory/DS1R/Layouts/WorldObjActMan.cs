using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldObjActManImpl</summary>
[GameClass("NS_FRPG::WorldObjActManImpl", Vtable = 0x131BF98, Size = 0xB30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB30)]
public unsafe struct WorldObjActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0xAF8)]
    public ulong Unk_AF8;

    [FieldOffset(0xB0C)]
    public byte Unk_B0C;

    [FieldOffset(0xB10)]
    public ulong Unk_B10;
}
