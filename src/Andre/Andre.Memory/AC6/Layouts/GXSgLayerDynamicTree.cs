using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgLayerDynamicTree</summary>
[GameClass("GXSG::GXSgLayerDynamicTree", Vtable = 0x3E70D40, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct GXSgLayerDynamicTree
{
    [FieldOffset(0x0)]
    public GXSgLayer Base;

    [FieldOffset(0x58)]
    [Source("constructor 2470C00 stores its argument; 2470980 makes the table with it")]
    public nint EntityListsAllocator;

    /// <summary>Number of lists in EntityLists.</summary>
    [FieldOffset(0x60)]
    [Source("constructor 2470C00 asks 2470980 for 13; 2470D70 counts up to it")]
    public ulong EntityListCount;

    /// <summary>Table that finds the entities of the layer by their address.</summary>
    [FieldOffset(0x68)]
    [Source("2471050 puts an entity in the list picked by its address modulo 13, 20h bytes each; 2471170 frees them")]
    public nint EntityLists;
}
