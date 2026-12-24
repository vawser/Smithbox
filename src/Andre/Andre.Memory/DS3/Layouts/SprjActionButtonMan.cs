using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjActionButtonManImp</summary>
[GameClass("NS_SPRJ::SprjActionButtonManImp", Vtable = 0x293B020, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjActionButtonMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x2A)]
    public byte Unk_2A;

    [FieldOffset(0x2B)]
    public byte Unk_2B;

    [FieldOffset(0x30)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;
}
