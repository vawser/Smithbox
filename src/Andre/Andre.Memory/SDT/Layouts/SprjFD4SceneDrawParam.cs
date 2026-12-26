using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4SceneDrawParam</summary>
[GameClass("NS_SPRJ::SprjFD4SceneDrawParam", Vtable = 0x2B5DFA8, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct SprjFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x1E8)]
    public nint GparamIdLerper;
}
