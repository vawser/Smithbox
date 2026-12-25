using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4SceneDrawParam</summary>
[GameClass("CS::CSFD4SceneDrawParam", Vtable = 0x2B7C9B8, Size = 0x288)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x288)]
public unsafe struct CSFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x260)]
    public nint GparamIdLerper;
}
