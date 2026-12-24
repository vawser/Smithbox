using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldSfxManImp</summary>
[GameClass("NS_FRPG::WorldSfxManImp", Vtable = 0x1344028, Size = 0xAC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAC0)]
public unsafe struct WorldSfxMan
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

    [FieldOffset(0xAA8)]
    public ulong Unk_AA8;
}
