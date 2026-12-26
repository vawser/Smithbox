using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x9140. It has no vtable, so the game doesn't tell its name. The AI's team and platoon, and calls for help.</summary>
[GameClass("NS_SPRJ::SprjAiThink+9140", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct AiTeamHelp
{
    [FieldOffset(0x0)]
    [Source("constructor 5B0710")]
    public CSAiThink* AiThink;

    /// <summary>The team the AI belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("5B0F60 stores it; 5B0F80 and 5B1390 add to and read the records of it")]
    public SprjTeamAi* Team;

    /// <summary>Orders of the team for this AI; -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("AI Lua GetTeamOrder returns them (5B1B20), 5B0F70 stores them")]
    public fixed float TeamOrders[2];

    /// <summary>The AI called for help. It can neither call nor answer until the script allows calls again.</summary>
    [FieldOffset(0x18)]
    [Source("AI Lua TeamHelp_ValidateCall clears it, 5B0F40 sets it for TeamHelp_Call; 5B1020 and 5B1390 refuse while it is set")]
    public bool HasCalled;

    /// <summary>The AI answered a call. It can neither call nor answer until the script allows answers again.</summary>
    [FieldOffset(0x19)]
    [Source("5B0F50 sets it for TeamHelp_Reply, TeamHelp_ValidateReply clears it; 5B1020 and 5B1390 refuse while it is set")]
    public bool HasReplied;

    /// <summary>The platoon the AI belongs to; 0 for none.</summary>
    [FieldOffset(0x20)]
    [Source("5B0520 asks it for the points of the route, 6045E0 returns its leader for target 25")]
    public nint Platoon;

    /// <summary>This AI's place in the formation of its platoon.</summary>
    [FieldOffset(0x28)]
    [Source("6045E0 returns its place for target 24, which the game's scripts call TARGET_TEAM_FORMATION")]
    public nint PlatoonMember;
}
