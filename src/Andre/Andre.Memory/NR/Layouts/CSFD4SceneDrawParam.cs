using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSFD4SceneDrawParam</summary>
[GameClass("CS::CSFD4SceneDrawParam", Vtable = 0x2C95A18, Size = 0x2D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D8)]
public unsafe struct CSFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x2B0)]
    public nint GparamIdLerper;
}
