using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBattleGroupManImp. Its size isn't known: the struct ends at the last field found. Battle groups from the maps: enemies that give a reward when all of them are dead.</summary>
[GameClass("CS::CSBattleGroupManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSBattleGroupMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at GroupMap")]
    public nint GroupMapAllocator;

    /// <summary>Head of a tree map from the packed map ID to the CSBattleGroup records of that map.</summary>
    [FieldOffset(0x8)]
    [Source("380150 adds the MSB battle group events of a map, 37FEE0 checks them when a character dies")]
    public nint GroupMap;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;
}
