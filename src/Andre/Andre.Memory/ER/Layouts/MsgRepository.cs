using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsgRepositoryImp. All loaded message files (FMG), found by category</summary>
[GameClass("CS::MsgRepositoryImp", Vtable = 0x2BAF7E0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of categories for each version; only one version is used</summary>
    [FieldOffset(0x8)]
    [Source("first index of the message lookup (2671370)")]
    public nint Versions;

    /// <summary>Number of versions; 1 in this game</summary>
    [FieldOffset(0x10)]
    [Source("bounds the first index of the lookup (2671370)")]
    public uint VersionCount;

    /// <summary>Number of message categories; 0x200 in this game</summary>
    [FieldOffset(0x14)]
    [Source("bounds the second index of the lookup (2671370)")]
    public uint CategoryCount;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to 1EC9340.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Allocator the message files are copied into</summary>
    [FieldOffset(0x30)]
    [Source("the message file memory is taken from it (26716F0)")]
    public nint Allocator;
}
