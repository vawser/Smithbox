using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldHitManImp</summary>
[GameClass("NS_FRPG::WorldHitManImp", Vtable = 0x133CDC0, Size = 0x11B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11B0)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x1168)]
    public ulong Unk_1168;

    [FieldOffset(0x1180)]
    public ulong Unk_1180;

    [FieldOffset(0x1188)]
    public ulong Unk_1188;

    [FieldOffset(0x1190)]
    public ulong Unk_1190;

    [FieldOffset(0x1198)]
    public ulong Unk_1198;

    [FieldOffset(0x11A0)]
    public ulong Unk_11A0;

    [FieldOffset(0x11A8)]
    public float Unk_11A8;
}
