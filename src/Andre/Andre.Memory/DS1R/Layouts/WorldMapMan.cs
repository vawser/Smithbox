using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldMapManImp</summary>
[GameClass("NS_FRPG::WorldMapManImp", Vtable = 0x1317B98, Size = 0xF20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF20)]
public unsafe struct WorldMapMan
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

    [FieldOffset(0xEE0)]
    public ulong Unk_EE0;

    [FieldOffset(0xEF8)]
    public ulong Unk_EF8;

    [FieldOffset(0xF00)]
    public ulong Unk_F00;

    [FieldOffset(0xF08)]
    public ulong Unk_F08;

    [FieldOffset(0xF10)]
    public float Unk_F10;
}
