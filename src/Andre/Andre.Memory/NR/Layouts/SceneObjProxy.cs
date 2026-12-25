using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SceneObjProxy. Handle of an object in a Scaleform scene</summary>
[GameClass("CS::SceneObjProxy", Vtable = 0x2BE4990, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SceneObjProxy
{
    [FieldOffset(0x0)]
    public ComponentProxy Base;

    [FieldOffset(0x28)]
    public CSScaleformValue ScaleformValue;
}
