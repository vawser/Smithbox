using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4ComponentAttachSystemBase. Components attached to an object under a name</summary>
[GameClass("FD4::FD4ComponentAttachSystemBase", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct FD4ComponentAttachSystemBase
{
    [FieldOffset(0x0)]
    [Source("25E6E50 sets it to 3280BA8")]
    public nint Vtable_0;

    /// <summary>Allocator of the map of components</summary>
    [FieldOffset(0x8)]
    [Source("4DD460 clears the map that starts here; the list head follows it")]
    public nint MapAllocator;

    /// <summary>Head node of the map from name to the list of components attached under it</summary>
    [FieldOffset(0x10)]
    [Source("4DD460 walks the map from it back to itself")]
    public nint MapHead;

    /// <summary>Number of names in the map</summary>
    [FieldOffset(0x18)]
    [Source("25E6A90 returns at once when it is 0")]
    public ulong MapCount;

    /// <summary>Allocator used for the attached components</summary>
    [FieldOffset(0x20)]
    [Source("constructor 509DE0 stores the allocator from its settings here, after the map that uses it too")]
    public nint ComponentAllocator;

    /// <summary>Allocator of the short-lived lists made while the components run</summary>
    [FieldOffset(0x28)]
    [Source("25E6A90 and 25E6280 make their temporary lists with it")]
    public nint WorkListAllocator;
}
