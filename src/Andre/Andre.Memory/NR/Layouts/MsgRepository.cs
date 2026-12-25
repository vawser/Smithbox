using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsgRepositoryImp. All loaded message files (FMG), found by category</summary>
[GameClass("CS::MsgRepositoryImp", Vtable = 0x2CA9688, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Table of categories for each version; only one version is used</summary>
    [FieldOffset(0x8)]
    [Source("first index of the message lookup (27F4D20)")]
    public nint Versions;

    /// <summary>Number of versions; 1 in this game</summary>
    [FieldOffset(0x10)]
    [Source("bounds the first index of the lookup (27F4D20)")]
    public uint VersionCount;

    /// <summary>Number of message categories; 0x206 in this game</summary>
    [FieldOffset(0x14)]
    [Source("bounds the second index of the lookup (27F4D20); E5A640 passes 0x206")]
    public uint CategoryCount;

    /// <summary>Not named yet. Seen: points to a table of 8-byte steps (UInt64); points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to 215CDB0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Allocator the message files are copied into</summary>
    [FieldOffset(0x30)]
    [Source("stored from the settings and used for every allocation (27F4DC0)")]
    public nint Allocator;
}
