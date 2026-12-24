using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventPartsDamageCtrl</summary>
[GameClass("NS_SPRJ::SprjEventPartsDamageCtrl", Vtable = 0x2992360, Size = 0x150)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct SprjEventPartsDamageCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x148)]
    public uint Unk_148;

    [FieldOffset(0x14C)]
    public uint Unk_14C;
}
