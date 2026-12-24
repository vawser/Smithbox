using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNetWanderingGhostDb. Ghosts of other players that walk by</summary>
[GameClass("CS::CSNetWanderingGhostDb", Vtable = 0x29D2278, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSNetWanderingGhostDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the list 1DF4E0 inserts into")]
    public nint GhostsAllocator;

    /// <summary>List of the ghosts known here (CSNetWanderingGhostDbItem).</summary>
    [FieldOffset(0x10)]
    [Source("GhostDownloadJob adds to it through 1DE200")]
    public nint GhostsHead;

    [FieldOffset(0x18)]
    [Source("1DF4E0 raises it")]
    public long GhostCount;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x64)]
    public ulong Unk_64;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    [FieldOffset(0x6E)]
    public byte Unk_6E;
}
