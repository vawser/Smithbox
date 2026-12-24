using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjTaskGroupImp</summary>
[GameClass("NS_SPRJ::SprjTaskGroupImp", Vtable = 0x29BA578, Size = 0x310)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct SprjTaskGroupImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
