using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgWalkRouteMngImp. Its size isn't known: the struct ends at the last field found. Walking routes shown for debugging</summary>
[GameClass("NS_SPRJ::CSDbgWalkRouteMngImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSDbgWalkRouteMngImp
{
    /// <summary>Allocator of the list</summary>
    [FieldOffset(0x0)]
    [Source("C2EB90 frees the nodes through it")]
    public nint RoutesAllocator;

    /// <summary>Head node of the list of routes</summary>
    [FieldOffset(0x8)]
    [Source("C2EB90 walks the list from it and frees it")]
    public nint RoutesHead;

    /// <summary>Number of routes</summary>
    [FieldOffset(0x10)]
    [Source("C2EB90 sets it to 0 as it empties the list")]
    public ulong RoutesCount;
}
