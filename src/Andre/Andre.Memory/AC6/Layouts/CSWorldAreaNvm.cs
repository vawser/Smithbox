using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSWorldAreaNvm. Navigation meshes of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaNvm", Vtable = 0x3AB7C40, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldAreaNvm
{
    [FieldOffset(0x0)]
    public CSWorldAreaNvmBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x18)]
    [Source("constructor 142E2F0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x20)]
    [Source("constructor 142E2F0 stores it; 142E470 walks that many blocks")]
    public int BlockCount;

    /// <summary>Navigation meshes of the blocks of the area, one after the other</summary>
    [FieldOffset(0x28)]
    [Source("constructor 142E2F0 stores it; 142E470 walks it in steps of F0h")]
    public nint Blocks;
}
