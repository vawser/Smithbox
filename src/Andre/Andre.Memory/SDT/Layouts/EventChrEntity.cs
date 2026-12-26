using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EventChrEntity</summary>
[GameClass("NS_SPRJ::EventChrEntity", Vtable = 0x29AC0B8, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct EventChrEntity
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public PlayerIns* PlayerIns;
}
