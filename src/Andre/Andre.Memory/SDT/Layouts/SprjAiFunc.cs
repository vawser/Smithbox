using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjAiFunc</summary>
[GameClass("NS_SPRJ::SprjAiFunc", Vtable = 0x295CA68, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjAiFunc
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::SprjAiDebugFunc, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint AiDebugFunc;
}
