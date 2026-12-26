using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x8D08. It has no vtable, so the game doesn't tell its name. Notices when the AI changes to the battle state.</summary>
[GameClass("NS_SPRJ::SprjAiThink+8D08", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct AiBattleStateWatch
{
    [FieldOffset(0x0)]
    [Source("constructor 5B1F60")]
    public CSAiThink* AiThink;

    /// <summary>The next change to the battle state counts.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5B1F60 sets it; 5B4DA0 looks for the change only while it is set and then clears it; 5CADA0 has 5B4860 set it again after the script's InitializeTableGoal accepted the battle state")]
    public bool IsWatching;

    /// <summary>The AI changed to the battle state. Stays on until the change was handled.</summary>
    [FieldOffset(0x9)]
    [Source("5B4DA0 sets it when the state changed and is the battle state, and works it out again only while IsWatching is set; 5B3EA0 returns it")]
    public bool HasEnteredBattle;

    /// <summary>How often the AI changed to the battle state.</summary>
    [FieldOffset(0xC)]
    [Source("AI Lua GetChangeBattleStateCount, 5B4DA0 counts it")]
    public int ChangeBattleStateCount;
}
