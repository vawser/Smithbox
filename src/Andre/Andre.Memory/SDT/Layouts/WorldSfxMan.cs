using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldSfxManImp</summary>
[GameClass("NS_SPRJ::WorldSfxManImp", Vtable = 0x29ED328, Size = 0x14D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14D0)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x1C)]
    public float Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
