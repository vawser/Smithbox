using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MsgRepositoryImp. All loaded message files (FMG), found by category</summary>
[GameClass("CS::MsgRepositoryImp", Vtable = 0x3AF5880, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of categories for each version; only one version is used</summary>
    [FieldOffset(0x8)]
    [Source("first index of the message lookup (323FE20)")]
    public nint Versions;

    /// <summary>Number of versions; 1 in this game</summary>
    [FieldOffset(0x10)]
    [Source("bounds the first index of the lookup (323FE20)")]
    public uint VersionCount;

    /// <summary>Number of message categories; 0xD3 in this game</summary>
    [FieldOffset(0x14)]
    [Source("bounds the second index of the lookup (323FE20); 157D400 passes 0xD3")]
    public uint CategoryCount;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to 2921E60.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Allocator the message files are copied into</summary>
    [FieldOffset(0x30)]
    [Source("the message file memory is taken from it (3240360)")]
    public nint Allocator;
}
