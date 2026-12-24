using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventSimpleInfo</summary>
[GameClass("NS_SPRJ::SprjEventSimpleInfo", Vtable = 0x2992818, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjEventSimpleInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public byte Unk_C;

    [FieldOffset(0xD)]
    public byte Unk_D;

    [FieldOffset(0x10)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
