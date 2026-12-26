using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTrophyPlatformImp_forSteam</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp_forSteam", Vtable = 0x2BCB8F8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSTrophyPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public CSTrophyPlatformImp Base;

    /// <summary>Steam's number of the running game.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 119CF20 asks Steam for it; 119DC60 compares the game of a callback with it")]
    public ulong GameId;

    /// <summary>Names of the trophies.</summary>
    [FieldOffset(0x40)]
    [Source("119D890 fills it with the \"name\" text of each achievement, 258 bytes each")]
    public nint TrophyNames;

    /// <summary>Number of names in TrophyNames.</summary>
    [FieldOffset(0x48)]
    [Source("119D890 stores how many names it filled")]
    public int TrophyNameCount;

    /// <summary>True once Steam has sent the player's achievements.</summary>
    [FieldOffset(0x4C)]
    [Source("119D890 sets it when the player's achievements arrive; 119D4E0 unlocks a trophy only while it is set")]
    public bool IsStatsReceived;

    [FieldOffset(0x50)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserStatsReceived_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserStatsReceived_t_0;

    [FieldOffset(0x70)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0;

    [FieldOffset(0x90)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0;
}
