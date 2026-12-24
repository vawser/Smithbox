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

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
