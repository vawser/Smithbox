using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x3708. It has no vtable, so the game doesn't tell its name. The AI's team and platoon, and calls for help.</summary>
[GameClass("CS::CSAiThink+3708", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct AiTeamHelp
{
    [FieldOffset(0x0)]
    [Source("constructor 55C5B0")]
    public CSAiThink* AiThink;

    /// <summary>The team the AI belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("520910 tells it about each hit")]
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
    [Source("AI Lua IsValidPlatoon; GetPlatoonState reads the state at 54 of it")]
    public nint Platoon;

    /// <summary>This AI's place in its platoon.</summary>
    [FieldOffset(0x28)]
    [Source("51C5E0 asks it for the AI's place in its platoon")]
    public nint PlatoonMember;
}
