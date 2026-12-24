using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDA70. It has no vtable, so the game doesn't tell its name. The way back to the start position.</summary>
[GameClass("CS::CSAiThink+DA70", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiBackToHome
{
    [FieldOffset(0x0)]
    [Source("constructor 2D4E40")]
    public CSAiThink* AiThink;

    /// <summary>Seconds since the character started back.</summary>
    [FieldOffset(0x18)]
    [Source("2D5740 counts it up, 2D5630 compares it with a time limit from NpcThinkParam")]
    public float ElapsedTime;

    [FieldOffset(0x28)]
    [Source("AI Lua IsGotHome")]
    public bool IsGotHome;
}
