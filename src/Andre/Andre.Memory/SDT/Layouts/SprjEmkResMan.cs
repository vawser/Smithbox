using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEmkResManImp</summary>
[GameClass("NS_SPRJ::SprjEmkResManImp", Vtable = 0x2B8F200, Size = 0x800)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x800)]
public unsafe struct SprjEmkResMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x488)]
    public WorldInfoOwner* WorldInfoOwner;

    [FieldOffset(0x490)]
    public ulong Unk_490;

    [FieldOffset(0x498)]
    public ulong Unk_498;

    [FieldOffset(0x4A0)]
    public ulong Unk_4A0;

    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    [FieldOffset(0x4B0)]
    public ulong Unk_4B0;

    [FieldOffset(0x7F8)]
    public ulong Unk_7F8;
}
