using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4SceneDrawParam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4SceneDrawParam")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x300)]
public unsafe struct CSFD4SceneDrawParam
{
    [FieldOffset(0x2D8)]
    public CSGparamIdLerper GparamIdLerper;
}
