using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldHitManImp</summary>
[GameClass("NS_SPRJ::WorldHitManImp", Vtable = 0x2A1CAA8, Size = 0x1410)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1410)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x13D0)]
    public ulong Unk_13D0;

    [FieldOffset(0x13D8)]
    public ulong Unk_13D8;

    [FieldOffset(0x13E8)]
    public ulong Unk_13E8;

    [FieldOffset(0x13F0)]
    public ulong Unk_13F0;

    [FieldOffset(0x13F8)]
    public ulong Unk_13F8;

    [FieldOffset(0x1400)]
    public float Unk_1400;
}
