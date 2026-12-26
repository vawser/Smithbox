using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9028. It has no vtable, so the game doesn't tell its name. The way back to the start position.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9028", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiBackToHome
{
    [FieldOffset(0x0)]
    [Source("constructor 5AB0B0")]
    public CSAiThink* AiThink;

    /// <summary>Seconds since the character started back.</summary>
    [FieldOffset(0x18)]
    [Source("5AB300 counts it up and compares it with a time limit")]
    public float ElapsedTime;
}
