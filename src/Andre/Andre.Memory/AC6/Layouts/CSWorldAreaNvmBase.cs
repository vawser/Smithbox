using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaNvmBase. Navigation meshes of one map area</summary>
[GameClass("CS::CSWorldAreaNvmBase", Vtable = 0x3AB7DF0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWorldAreaNvmBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor 142E740 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;
}
