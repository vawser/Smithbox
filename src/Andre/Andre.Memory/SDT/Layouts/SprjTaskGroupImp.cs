using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTaskGroupImp</summary>
[GameClass("NS_SPRJ::SprjTaskGroupImp", Vtable = 0x2BD8978, Size = 0x3A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3A0)]
public unsafe struct SprjTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
