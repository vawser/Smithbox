using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MsgTagManImp</summary>
[GameClass("NS_SPRJ::MsgTagManImp", Vtable = 0x2B95B50, Size = 0x6C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C8)]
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

    [FieldOffset(0x5A8)]
    public ulong Unk_5A8;

    [FieldOffset(0x5C0)]
    public ulong Unk_5C0;

    [FieldOffset(0x6C0)]
    public ulong Unk_6C0;
}
