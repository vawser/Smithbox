using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFD4SceneDrawParam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjFD4SceneDrawParam", Vtable = 0x2B5DFA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct SprjFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x1E8)]
    public nint GparamIdLerper;
}
