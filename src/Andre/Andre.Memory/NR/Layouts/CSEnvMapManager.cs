using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x758. It has no vtable, so the game doesn't tell its name. Environment maps of the loaded map blocks.</summary>
[GameClass("CS::StageRend+758", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSEnvMapManager
{
    /// <summary>Environment map data of each loaded map block, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function C6DF50 goes through this search tree and asks every entry whether it is done")]
    public nint Blocks;

    [FieldOffset(0x20)]
    [Source("second search tree of the same kind, function C6F0F0")]
    public nint Blocks2;

    [FieldOffset(0x28)]
    [Source("counted down by function C6F0F0 when an entry is removed")]
    public long Blocks2Count;

    /// <summary>Environment maps of all blocks are loaded.</summary>
    [FieldOffset(0x30)]
    [Source("function C6DF50 sets it when every entry of Blocks reports that it is done")]
    public bool AreBlocksReady;
}
