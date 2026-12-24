using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>CCallback&lt;NS_FRPG::FrpgTrophyMan_forWIN32,UserAchievementStored_t,0&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallback<NS_FRPG::FrpgTrophyMan_forWIN32,UserAchievementStored_t,0>", Vtable = 0xD6A9FC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CCallback_FrpgTrophyMan_forWIN32_UserAchievementStored_t_0
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public byte Unk_4;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
