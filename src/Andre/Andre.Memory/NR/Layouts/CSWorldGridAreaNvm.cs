using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldGridAreaNvm. Its size isn't known: the struct ends at the last field found. Navigation meshes of a map area made of tiles, which come and go</summary>
[GameClass("CS::CSWorldGridAreaNvm", Vtable = 0x2C9C450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSWorldGridAreaNvm
{
    [FieldOffset(0x0)]
    public CSWorldAreaNvmBase Base;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x20)]
    [Source("destructor D6F250 frees the nodes of Blocks through it")]
    public nint BlocksAllocator;

    /// <summary>Head node of the map from map ID to the navigation meshes of the block</summary>
    [FieldOffset(0x28)]
    [Source("D6F760 walks it")]
    public nint Blocks;

    /// <summary>Number of blocks in Blocks</summary>
    [FieldOffset(0x30)]
    [Source("destructor D6F250 clears it with the map")]
    public ulong BlockCount;
}
