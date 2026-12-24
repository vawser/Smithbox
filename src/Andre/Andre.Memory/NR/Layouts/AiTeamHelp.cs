using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSAiThink points to at 0xDB10. It has no vtable, so the game doesn't tell its name. The AI's team and platoon, and calls for help.</summary>
[GameClass("CS::CSAiThink+DB10", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct AiTeamHelp
{
    [FieldOffset(0x0)]
    [Source("constructor 2853A0")]
    public CSAiThink* AiThink;

    /// <summary>The team the AI belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("same use as in ER, function 2853A0")]
    public nint Team;

    /// <summary>The AI called for help and can't call again.</summary>
    [FieldOffset(0x18)]
    [Source("285510 and the code beside it set and clear it")]
    public bool HasCalled;

    /// <summary>The AI answered a call and can't answer again.</summary>
    [FieldOffset(0x19)]
    [Source("285520 and the code beside it set and clear it")]
    public bool HasReplied;

    /// <summary>The CSAiPlatoon the AI belongs to; 0 for none.</summary>
    [FieldOffset(0x20)]
    [Source("same use as in ER, function 2853A0")]
    public nint Platoon;

    /// <summary>This AI's place in its platoon.</summary>
    [FieldOffset(0x28)]
    [Source("same use as in ER, function 2853A0")]
    public nint PlatoonMember;
}
