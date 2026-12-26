using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTeamAi. Characters of one team that fight together, and what their scripts share.</summary>
[GameClass("NS_SPRJ::SprjTeamAi", Vtable = 0x2969428, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SprjTeamAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The map block the team belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("652F20 makes the teams of a map block and hands itself to the constructor 63EFE0")]
    public SprjWorldBlockAi* BlockAi;

    [FieldOffset(0x10)]
    [Source("list allocator, constructor 63EFE0")]
    public nint MembersAllocator;

    /// <summary>Head of the list of members.</summary>
    [FieldOffset(0x18)]
    [Source("63FAD0 adds an AI")]
    public nint MembersHead;

    [FieldOffset(0x20)]
    [Source("list size; debug menu 641110 text チーム合計")]
    public long MemberCount;

    /// <summary>Seconds until the attacker and spectator roles are shared out again.</summary>
    [FieldOffset(0x28)]
    [Source("640B80 takes the frame time off it, calls 640050 once it is 0 or less and sets it to 3AFB998 (1.0) again")]
    public float RoleUpdateCooldown;

    /// <summary>
    /// Notes the members leave for each other.<br/>
    /// Points to a NS_SPRJ::SprjBlackbord<br/>
    /// </summary>
    [FieldOffset(0x30)]
    [Source("63C400 makes it; AI Lua AddTeamRecord and GetTeamRecordCount (63CB80) use it")]
    public nint Blackboard;

    /// <summary>Values with a number as name that all members share and that expire.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 63EFE0 makes a SprjAiIdLifeVariable of 1024 records")]
    public nint IdVariables;

    /// <summary>Timers with a number as name that all members share.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 63EFE0 makes a SprjAiIdTimer of 1024 records")]
    public nint IdTimers;

    /// <summary>Attack influence that the attacking members may have together. The members nearest to the target come first.</summary>
    [FieldOffset(0x48)]
    [Source("640050 sorts the members that have the same target by distance to it, adds up their attack influence (604970) and gives those within this sum the attack role; the switch 役割割り当てを総攻撃影響力方式で行うか of the debug menu 641240 that chooses this way (3AFB99C) starts at 1 and only the menu changes it; 100")]
    public int TotalAttackInfluence;

    /// <summary>Attack influence that the members who only stand around the target may have together, not a number of members.</summary>
    [FieldOffset(0x4C)]
    [Source("640050 adds it to TotalAttackInfluence, members beyond the first limit and within the sum get the spectator role; debug menu 641240 text 総取り巻き; 100")]
    public int TotalSpectatorInfluence;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6419E0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Not named yet. Seen: used in sub with NS_SPRJ::SprjTeamAi+68; tested for 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: sub NS_SPRJ::SprjTeamAi+58; set to 0.</summary>
    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    [Source("debug menu 641240")]
    public bool DrawsTeamDetails;

    /// <summary>Page in the debug menu.</summary>
    [FieldOffset(0x78)]
    [Source("641240 makes it")]
    public nint DebugMenu;
}
