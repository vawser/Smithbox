using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7620. It has no vtable, so the game doesn't tell its name. Act probabilities of NPCs for the AI Lua NPCActProb functions.</summary>
[GameClass("CS::CSWorldAiManagerImp+7620", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct NpcActProbabilityTables
{
    [FieldOffset(0x0)]
    [Source("map allocator, 374900 frees with it")]
    public nint FieldsByGroupAllocator;

    /// <summary>Head of the map from act group to the numbers of the param fields in that group.</summary>
    [FieldOffset(0x8)]
    [Source("3758D0 fills it at the start from row 0 of NpcAiBehaviorProbability; 375190 totals each group with it")]
    public nint FieldsByGroupHead;

    [FieldOffset(0x10)]
    [Source("map size beside its head")]
    public long GroupCount;

    [FieldOffset(0x18)]
    [Source("map allocator, 374900 frees with it")]
    public nint FieldByBehaviorAllocator;

    /// <summary>Head of the map from behavior ID to the number of its param field.</summary>
    [FieldOffset(0x20)]
    [Source("375640 fills it at the start from row 1 of NpcAiBehaviorProbability; 374D90 looks a behavior ID up in it")]
    public nint FieldByBehaviorHead;

    [FieldOffset(0x28)]
    [Source("map size beside its head")]
    public long BehaviorCount;

    [FieldOffset(0x30)]
    [Source("map allocator, 374900 frees with it")]
    public nint CharacterTablesAllocator;

    /// <summary>Head of the map from character to the param rows it added and the probabilities that result.</summary>
    [FieldOffset(0x38)]
    [Source("AddNPCActProb 374B50 and ResetNPCActProb 374F30 find the character in it, removed with its AI")]
    public nint CharacterTablesHead;

    [FieldOffset(0x40)]
    [Source("map size beside its head")]
    public long CharacterTablesCount;
}
