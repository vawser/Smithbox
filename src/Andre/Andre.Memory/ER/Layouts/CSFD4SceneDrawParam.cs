using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4SceneDrawParam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4SceneDrawParam", Vtable = 0x2B7C9B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct CSFD4SceneDrawParam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded CS::CSGparamIdLerper, whose own fields aren't traced</summary>
    [FieldOffset(0x260)]
    public nint GparamIdLerper;
}
