using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSTrophyPlatformImp_forSteam</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp_forSteam", Vtable = 0x29B1E98, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSTrophyPlatformImp_forSteam
{
    [FieldOffset(0x0)]
    public CSTrophyPlatformImp Base;

    [FieldOffset(0x4C)]
    public ushort Unk_4C;

    /// <summary>vtable of an embedded CCallback&lt;NS_SPRJ::CSTrophyPlatformImp_forSteam,UserStatsReceived_t,0&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x50)]
    public nint CCallback_CSTrophyPlatformImp_forSteam_UserStatsReceived_t_0;

    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x60)]
    public CSTrophyPlatformImp_forSteam* Unk_60;

    [FieldOffset(0x70)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserStatsStored_t_0;

    [FieldOffset(0x80)]
    public CSTrophyPlatformImp_forSteam* Unk_80;

    [FieldOffset(0x90)]
    public CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0 CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0;
}
