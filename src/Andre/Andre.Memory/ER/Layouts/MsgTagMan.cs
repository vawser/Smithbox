using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsgTagManImp</summary>
[GameClass("CS::MsgTagManImp", Vtable = 0x2BAFE08, Size = 0x67D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x67D8)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x5890)]
    public ulong Unk_5890;

    [FieldOffset(0x58A8)]
    public ulong Unk_58A8;

    [FieldOffset(0x67C8)]
    public ulong Unk_67C8;
}
