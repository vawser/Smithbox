using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDB90. It has no vtable, so the game doesn't tell its name. The AI's team and platoon, and calls for help.</summary>
[GameClass("CS::CSAiThink+DB90", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct AiTeamHelp
{
    [FieldOffset(0x0)]
    [Source("constructor 2D6B50")]
    public CSAiThink* AiThink;

    /// <summary>The team the AI belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("AI Lua GetTeamRecordCount reads the records of it")]
    public nint Team;

    /// <summary>The AI called for help and can't call again.</summary>
    [FieldOffset(0x18)]
    [Source("AI Lua TeamHelp_Call sets it, TeamHelp_ValidateCall clears it")]
    public bool HasCalled;

    /// <summary>The AI answered a call and can't answer again.</summary>
    [FieldOffset(0x19)]
    [Source("AI Lua TeamHelp_Reply sets it, TeamHelp_ValidateReply clears it")]
    public bool HasReplied;

    /// <summary>The CSAiPlatoon the AI belongs to; 0 for none.</summary>
    [FieldOffset(0x20)]
    [Source("2D7030 stores the CSAiPlatoon that takes the AI in; AI Lua IsValidPlatoon")]
    public nint Platoon;

    /// <summary>This AI's place in its platoon.</summary>
    [FieldOffset(0x28)]
    [Source("2D7030 stores this AI's member of Platoon")]
    public nint PlatoonMember;
}
