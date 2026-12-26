using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MsgRepositoryImp. All loaded message files (FMG), found by category</summary>
[GameClass("NS_SPRJ::MsgRepositoryImp", Vtable = 0x2B95590, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of categories for each version; only one version is used</summary>
    [FieldOffset(0x8)]
    [Source("first index of the message lookup (2603620)")]
    public nint Versions;

    /// <summary>Number of tables in Versions</summary>
    [FieldOffset(0x10)]
    [Source("26036B0 allocates and clears this many tables at Versions")]
    public int VersionCount;

    /// <summary>Number of message categories; 0x200 in this game</summary>
    [FieldOffset(0x14)]
    [Source("bounds the second index of the lookup (2603620)")]
    public uint CategoryCount;

    /// <summary>Version used when none is given</summary>
    [FieldOffset(0x18)]
    [Source("inferred: 2603650 takes the table at this index from Versions; 0 in 26036B0")]
    public int CurrentVersion;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); returned by 2603140.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Allocator the message files are copied into</summary>
    [FieldOffset(0x30)]
    [Source("the message file memory is taken from it (2603B50)")]
    public nint Allocator;
}
