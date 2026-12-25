using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4ComponentAttachSystemBase. Components attached to an object under a name</summary>
[GameClass("FD4::FD4ComponentAttachSystemBase", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4ComponentAttachSystemBase
{
    /// <summary>Allocator of the map of components</summary>
    [FieldOffset(0x8)]
    [Source("2A6B10 makes the map here with the allocator of its argument; 2A9890 takes the memory of a node from it")]
    public nint MapAllocator;

    /// <summary>Head node of the map: component by name</summary>
    [FieldOffset(0x10)]
    [Source("3223C40 walks the map from it")]
    public nint MapHead;

    /// <summary>Number of components</summary>
    [FieldOffset(0x18)]
    [Source("count of the map at 8; 3223C40 returns at once when it is 0")]
    public ulong MapCount;

    /// <summary>Allocator of the short-lived lists made while the components run</summary>
    [FieldOffset(0x28)]
    [Source("constructor 3223FC0 stores it; 3223C40 makes its list of finished components with it")]
    public nint WorkListAllocator;
}
