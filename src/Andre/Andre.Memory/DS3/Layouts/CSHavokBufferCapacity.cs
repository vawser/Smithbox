using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSHavokBufferCapacity</summary>
[GameClass("NS_SPRJ::CSHavokBufferCapacity", Vtable = 0x2971F30, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSHavokBufferCapacity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
