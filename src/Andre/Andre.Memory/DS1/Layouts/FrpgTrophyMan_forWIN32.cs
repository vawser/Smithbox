using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgTrophyMan_forWIN32</summary>
[GameClass("NS_FRPG::FrpgTrophyMan_forWIN32", Vtable = 0xD6A9C8, Size = 0xA4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct FrpgTrophyMan_forWIN32
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public byte Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public float Unk_3C;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    /// <summary>vtable of an embedded CCallback&lt;NS_FRPG::FrpgTrophyMan_forWIN32,UserStatsReceived_t,0&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public uint CCallback_FrpgTrophyMan_forWIN32_UserStatsReceived_t_0;

    [FieldOffset(0x6C)]
    public byte Unk_6C;

    /// <summary>vtable of an embedded CCallback&lt;NS_FRPG::FrpgTrophyMan_forWIN32,UserStatsStored_t,0&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x7C)]
    public uint CCallback_FrpgTrophyMan_forWIN32_UserStatsStored_t_0;

    [FieldOffset(0x80)]
    public byte Unk_80;

    [FieldOffset(0x90)]
    public CCallback_FrpgTrophyMan_forWIN32_UserAchievementStored_t_0 CCallback_FrpgTrophyMan_forWIN32_UserAchievementStored_t_0;
}
