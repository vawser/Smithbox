using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetWanderingGhostDb. Ghosts of other players that walk by</summary>
[GameClass("CS::CSNetWanderingGhostDb", Vtable = 0x2BDAAF0, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSNetWanderingGhostDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 18C290 inserts into")]
    public nint GhostsAllocator;

    /// <summary>List of the ghosts known here (CSNetWanderingGhostDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("18C290 adds each ghost to it")]
    public nint GhostsHead;

    [FieldOffset(0x18)]
    [Source("18C290 raises it")]
    public long GhostCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 712724A.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;
}
