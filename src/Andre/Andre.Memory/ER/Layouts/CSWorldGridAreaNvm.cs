using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGridAreaNvm. Navigation meshes of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaNvm", Vtable = 0x2B91EE0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldGridAreaNvm
{
    [FieldOffset(0x0)]
    public CSWorldAreaNvmBase Base;

    /// <summary>World information of the map area, the same as in the base</summary>
    [FieldOffset(0x18)]
    [Source("constructor C37DD0 stores the argument it also gives to the base")]
    public nint BlocksAreaInfo;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x20)]
    [Source("constructor C37DD0 sets it for the new map")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the navigation meshes of the block</summary>
    [FieldOffset(0x28)]
    [Source("constructor C37DD0 makes the head node")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks</summary>
    [FieldOffset(0x30)]
    [Source("constructor C37DD0 clears it with the new map")]
    public ulong BlockCount;
}
