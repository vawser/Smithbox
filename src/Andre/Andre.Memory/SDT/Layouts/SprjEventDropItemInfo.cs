using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventDropItemInfo</summary>
[GameClass("NS_SPRJ::SprjEventDropItemInfo", Vtable = 0x2991D88, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjEventDropItemInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public byte Unk_3C;
}
