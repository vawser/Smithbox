using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MapItemManImpl</summary>
[GameClass("NS_FRPG::MapItemManImpl", Vtable = 0x133EA10, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct MapItemMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
