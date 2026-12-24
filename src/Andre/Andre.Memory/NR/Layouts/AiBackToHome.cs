using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDA60. It has no vtable, so the game doesn't tell its name. The way back to the start position.</summary>
[GameClass("CS::CSAiThink+DA60", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct AiBackToHome
{
    [FieldOffset(0x0)]
    [Source("same use as in ER, function 2837A0")]
    public CSAiThink* AiThink;

    /// <summary>Seconds since the character started back.</summary>
    [FieldOffset(0x18)]
    [Source("2837A0 clears it, 2841E0 counts it up each frame")]
    public float ElapsedTime;

    [FieldOffset(0x28)]
    [Source("AI Lua IsGotHome 2BE760")]
    public bool IsGotHome;
}
