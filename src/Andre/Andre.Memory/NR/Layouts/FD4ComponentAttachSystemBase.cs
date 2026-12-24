using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4ComponentAttachSystemBase. Components attached to an object under a name</summary>
[GameClass("FD4::FD4ComponentAttachSystemBase", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4ComponentAttachSystemBase
{
    /// <summary>Allocator of the map of components</summary>
    [FieldOffset(0x8)]
    [Source("constructor 27DA910 constructs the map header here")]
    public nint MapAllocator;

    /// <summary>Head node of the map from name to the components attached under it</summary>
    [FieldOffset(0x10)]
    [Source("27DA590 walks the map from it; constructor 27DA910 makes the head node")]
    public nint MapHead;

    /// <summary>Number of names in the map</summary>
    [FieldOffset(0x18)]
    [Source("27DA590 returns at once if it is 0; constructor 27DA910 clears it")]
    public ulong MapCount;

    /// <summary>Allocator used for the attached components</summary>
    [FieldOffset(0x20)]
    [Source("constructor 27DA910 stores the allocator of the seed a second time")]
    public nint ComponentAllocator;

    /// <summary>Allocator of the short-lived lists made while components run or are freed</summary>
    [FieldOffset(0x28)]
    [Source("27DA590 makes its list of finished components with it, 27D9E00 the list of components to free")]
    public nint WorkListAllocator;
}
