using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3510. It has no vtable, so the game doesn't tell its name. Act probabilities of NPCs for the AI Lua NPCActProb functions.</summary>
[GameClass("CS::CSWorldAiManagerImp+3510")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct NpcActProbabilityTables
{
    /// <summary>Head of the map from act group to the numbers of the param fields in that group.</summary>
    [FieldOffset(0x8)]
    [Source("32BBD0 fills it at the start from row 0 of NpcAiBehaviorProbability; 375190 totals each group with it")]
    public nint FieldsByGroupHead;

    /// <summary>Head of the map from behavior ID to the number of its param field.</summary>
    [FieldOffset(0x20)]
    [Source("32AB80 looks a behavior ID up in it, same use as in ER")]
    public nint FieldByBehaviorHead;

    [FieldOffset(0x28)]
    [Source("map size beside its head")]
    public long BehaviorCount;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Head of the map from character to the param rows it added and the probabilities that result.</summary>
    [FieldOffset(0x38)]
    [Source("same use as in ER, function 32AE40")]
    public nint CharacterTablesHead;
}
