using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SceneObjProxy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::SceneObjProxy", Vtable = 0x2A99BE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct SceneObjProxy
{
    [FieldOffset(0x0)]
    public ComponentProxy Base;

    [FieldOffset(0x28)]
    public CSScaleformValue ScaleformValue;
}
