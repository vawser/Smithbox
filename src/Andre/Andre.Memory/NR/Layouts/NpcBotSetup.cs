using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNpcBotManImpl points to at 0x8. It has no vtable, so the game doesn't tell its name. Rows a computer player is made from.</summary>
[GameClass("CS::CSNpcBotManImpl+8", Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct NpcBotSetup
{
    /// <summary>NpcParam row.</summary>
    [FieldOffset(0x0)]
    [Source("inferred: 38CF70 takes the first ID of the row; 38E980 hands it on where 3861A0 hands on BuddyParam.npcParamId")]
    public int NpcParamId;

    /// <summary>NpcThinkParam row.</summary>
    [FieldOffset(0x4)]
    [Source("38CF70 takes the second ID of the row; 38E980 hands it on where 3861A0 hands on BuddyParam.npcThinkParamId")]
    public int NpcThinkParamId;

    /// <summary>CharaInitParam row, below 0 for none.</summary>
    [FieldOffset(0x8)]
    [Source("38CF70 takes the third ID of the row; 38E980 hands it on where 3861A0 hands on BuddyParam.npcPlayerInitParamId")]
    public int CharaInitParamId;
}
