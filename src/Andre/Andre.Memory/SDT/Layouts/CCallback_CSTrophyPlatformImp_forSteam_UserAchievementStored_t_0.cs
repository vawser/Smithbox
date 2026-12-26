using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>CCallback&lt;NS_SPRJ::CSTrophyPlatformImp_forSteam,UserAchievementStored_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<NS_SPRJ::CSTrophyPlatformImp_forSteam,UserAchievementStored_t,0>", Vtable = 0x2BCB8D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CCallback_CSTrophyPlatformImp_forSteam_UserAchievementStored_t_0
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: bits 1 tested.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
