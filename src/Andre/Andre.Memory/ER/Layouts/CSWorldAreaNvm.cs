using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldAreaNvm. Navigation meshes of a map area with a fixed number of blocks</summary>
[GameClass("CS::CSWorldAreaNvm", Vtable = 0x2B916B0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldAreaNvm
{
    [FieldOffset(0x0)]
    public CSWorldAreaNvmBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x18)]
    [Source("constructor C31030 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x20)]
    [Source("constructor C31030 stores it; C31120 walks that many blocks")]
    public int BlockCount;

    /// <summary>Navigation meshes of the blocks of the area, one after the other</summary>
    [FieldOffset(0x28)]
    [Source("constructor C31030 stores it; C31120 walks it in steps of C0h")]
    public nint Blocks;
}
