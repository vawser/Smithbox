using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjActionButtonManImp</summary>
[GameClass("NS_SPRJ::SprjActionButtonManImp", Vtable = 0x2B38550, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct SprjActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x2A)]
    public byte Unk_2A;

    [FieldOffset(0x2B)]
    public byte Unk_2B;

    [FieldOffset(0x30)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x230)]
    public uint Unk_230;

    [FieldOffset(0x234)]
    public byte Unk_234;
}
