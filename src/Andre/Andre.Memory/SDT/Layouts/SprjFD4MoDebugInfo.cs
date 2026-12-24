using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4MoDebugInfo</summary>
[GameClass("NS_SPRJ::SprjFD4MoDebugInfo", Vtable = 0x2BAA9A0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjFD4MoDebugInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a DLMO::MODebugInfo</summary>
    [FieldOffset(0x8)]
    public nint MODebugInfo;
}
