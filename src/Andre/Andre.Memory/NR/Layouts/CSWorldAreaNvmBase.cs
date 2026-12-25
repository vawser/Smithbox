using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaNvmBase. Its size isn't known: the struct ends at the last field found. Navigation meshes of one map area</summary>
[GameClass("CS::CSWorldAreaNvmBase", Vtable = 0x2C9C320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSWorldAreaNvmBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area</summary>
    [FieldOffset(0x8)]
    [Source("constructor D67E40 stores its argument, the entry of the area in the world information")]
    public nint AreaInfo;
}
