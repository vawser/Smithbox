using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjPlaylogSystemImp</summary>
[GameClass("NS_SPRJ::SprjPlaylogSystemImp", Vtable = 0x29A9C28, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct SprjPlaylogSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x11)]
    public byte Unk_11;

    [FieldOffset(0x12)]
    public byte Unk_12;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x68)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_68;

    [FieldOffset(0xCC)]
    public uint Unk_CC;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;
}
