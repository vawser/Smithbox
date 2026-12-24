using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4SceneDrawParam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4SceneDrawParam", Vtable = 0x2C95A18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x2B0)]
    public nint GparamIdLerper;
}
