using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x720. It has no vtable, so the game doesn't tell its name. Environment maps of the loaded map blocks.</summary>
[GameClass("CS::StageRend+720", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEnvMapManager
{
    [FieldOffset(0x0)]
    [Source("first member of the search tree at 8")]
    public nint BlocksAllocator;

    /// <summary>Environment map data of each loaded map block, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function B344C0 finds or adds an entry (CSEnvMapWorldBlockCtrl) by map id")]
    public nint Blocks;

    [FieldOffset(0x10)]
    [Source("counted up by function B33500 when an entry is added")]
    public long BlockCount;

    [FieldOffset(0x18)]
    [Source("first member of the second search tree")]
    public nint Blocks2Allocator;

    [FieldOffset(0x20)]
    [Source("search tree of the same kind; function B33BE0 adds to it")]
    public nint Blocks2;

    [FieldOffset(0x28)]
    [Source("counted up by function B337C0 when an entry is added")]
    public long Blocks2Count;

    /// <summary>Environment maps of all blocks are loaded.</summary>
    [FieldOffset(0x30)]
    [Source("function B348D0 sets it when every entry of Blocks reports that it is done")]
    public bool AreBlocksReady;
}
