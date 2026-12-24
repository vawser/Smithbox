using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldObjManImp</summary>
[GameClass("NS_FRPG::WorldObjManImp", Vtable = 0x1319A90, Size = 0x2730)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2730)]
public unsafe struct WorldObjMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public int Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x26E0)]
    public ulong Unk_26E0;

    [FieldOffset(0x26E8)]
    public ulong Unk_26E8;

    [FieldOffset(0x26F0)]
    public ulong Unk_26F0;

    [FieldOffset(0x2708)]
    public ulong Unk_2708;

    [FieldOffset(0x2710)]
    public ulong Unk_2710;

    [FieldOffset(0x2728)]
    public byte Unk_2728;
}
