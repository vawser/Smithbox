using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventDeadResetState</summary>
[GameClass("NS_SPRJ::SprjEventDeadResetState", Vtable = 0x2991D78, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjEventDeadResetState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
