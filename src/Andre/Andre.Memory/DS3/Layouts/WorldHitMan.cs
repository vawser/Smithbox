using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::WorldHitManImp</summary>
[GameClass("NS_SPRJ::WorldHitManImp", Vtable = 0x284A030, Size = 0x1800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1800)]
public unsafe struct WorldHitMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x14)]
    public int Unk_14;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x17E0)]
    public ulong Unk_17E0;

    [FieldOffset(0x17F0)]
    public ulong Unk_17F0;
}
