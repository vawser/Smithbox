using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4ComponentAttachSystemBase. Components attached to an object under a name</summary>
[GameClass("FD4::FD4ComponentAttachSystemBase", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4ComponentAttachSystemBase
{
    /// <summary>Allocator of the map of components</summary>
    [FieldOffset(0x8)]
    [Source("map header constructed here")]
    public nint MapAllocator;

    /// <summary>Head node of the map from name to the list of components attached under it</summary>
    [FieldOffset(0x10)]
    [Source("look-up starts from it and compares names")]
    public nint MapHead;

    /// <summary>Number of names in the map</summary>
    [FieldOffset(0x18)]
    [Source("cleared by the constructor of the map, raised on insertion")]
    public ulong MapCount;

    /// <summary>Allocator used for the attached components</summary>
    [FieldOffset(0x20)]
    [Source("taken from the constructor argument")]
    public nint ComponentAllocator;

    /// <summary>Allocator of the short-lived lists made while the components run</summary>
    [FieldOffset(0x28)]
    [Source("265A640 makes its list of finished components with it")]
    public nint WorkListAllocator;
}
