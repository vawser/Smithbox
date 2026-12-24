using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTrophyPlatformImp_forSteam</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp_forSteam", Vtable = 0x2BCB8F8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSTrophyPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public CSTrophyPlatformImp Base;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x4C)]
    public byte Unk_4C;

    [FieldOffset(0x50)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserStatsReceived_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserStatsReceived_t_0;

    [FieldOffset(0x70)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0;

    [FieldOffset(0x90)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0;
}
