using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsgRepositoryImp. Its size isn't known: the struct ends at the last field found. All loaded message files (FMG), found by category</summary>
[GameClass("CS::MsgRepositoryImp", Vtable = 0x2CA9688)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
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

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Allocator the message files are copied into</summary>
    [FieldOffset(0x30)]
    [Source("stored from the settings and used for every allocation (27F4DC0)")]
    public nint Allocator;
}
