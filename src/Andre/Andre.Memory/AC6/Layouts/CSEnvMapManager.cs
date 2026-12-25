using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::StageRend points to at 0x820. It has no vtable, so the game doesn't tell its name. Environment maps of the loaded map blocks.</summary>
[GameClass("CS::StageRend+820")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSEnvMapManager
{
    [FieldOffset(0x0)]
    [Source("first member of the search tree at 8 (function 12C80B0)")]
    public nint BlocksAllocator;

    /// <summary>Environment map data of each loaded map block, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function 12C8360 goes through this search tree and deletes the CSEnvMapWorldBlockCtrl of each entry")]
    public nint Blocks;

    [FieldOffset(0x10)]
    [Source("function 12C8360 clears it when the tree is emptied")]
    public long BlockCount;

    [FieldOffset(0x18)]
    [Source("first member of the search tree at 20")]
    public nint SlotCallbacksAllocator;

    /// <summary>Objects that are told when the environment map of their slot has been loaded.</summary>
    [FieldOffset(0x20)]
    [Source("12C8770 adds a function and its object under a map id and an environment map slot number; BE0D10 does so for an asset with function BE1A70, C45C00 for a map piece with C42BF0, which takes over the environment map; 12C86F0 looks for the slot and calls the function when 12CE0E0 has made its environment map; 12C8A50 removes an entry")]
    public nint SlotCallbacks;

    [FieldOffset(0x28)]
    [Source("counted up by function 12C7B20 when an entry is added")]
    public long SlotCallbackCount;
}
