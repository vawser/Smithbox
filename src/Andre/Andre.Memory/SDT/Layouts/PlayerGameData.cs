using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerGameData</summary>
[GameClass("NS_SPRJ::PlayerGameData", Vtable = 0x29CC9A0, Size = 0xA10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA10)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vigor;

    [FieldOffset(0x50)]
    [Source("base stat, read when the effective stats are computed")]
    public int Attunement;

    [FieldOffset(0x54)]
    [Source("base stat, read when the effective stats are computed")]
    public int Endurance;

    [FieldOffset(0x58)]
    [Source("base stat, read when the effective stats are computed")]
    public int Strength;

    [FieldOffset(0x5C)]
    [Source("base stat, read when the effective stats are computed")]
    public int Dexterity;

    [FieldOffset(0x60)]
    [Source("base stat, read when the effective stats are computed")]
    public int Intelligence;

    [FieldOffset(0x64)]
    [Source("base stat, read when the effective stats are computed")]
    public int Faith;

    [FieldOffset(0x68)]
    [Source("base stat, read when the effective stats are computed")]
    public int Luck;

    [FieldOffset(0x70)]
    [Source("state machine player stat getter")]
    public int Humanity;

    [FieldOffset(0x74)]
    [Source("base stat, read when the effective stats are computed")]
    public int Vitality;

    [FieldOffset(0x78)]
    [Source("state machine player stat getter")]
    public int Level;

    [FieldOffset(0x7C)]
    [Source("state machine player stat getter")]
    public int Souls;

    [FieldOffset(0x80)]
    [Source("state machine player stat getter")]
    public int TotalSouls;

    [FieldOffset(0x8C)]
    public uint Unk_8C;

    [FieldOffset(0xB2)]
    [Source("state machine player stat getter")]
    public byte Gender;

    [FieldOffset(0x103)]
    [Source("state machine player stat getter")]
    public byte Covenant;

    [FieldOffset(0x154)]
    public uint Unk_154;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x248)]
    [Source("base value +44 plus the active SpEffects' change")]
    public int Effective_Unk_44;

    [FieldOffset(0x24C)]
    [Source("base value +48 plus the active SpEffects' change")]
    public int Effective_Unk_48;

    [FieldOffset(0x250)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVigor;

    [FieldOffset(0x254)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveAttunement;

    [FieldOffset(0x258)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveEndurance;

    [FieldOffset(0x25C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveVitality;

    [FieldOffset(0x260)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveStrength;

    [FieldOffset(0x264)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveDexterity;

    [FieldOffset(0x268)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveIntelligence;

    [FieldOffset(0x26C)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveFaith;

    [FieldOffset(0x270)]
    [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")]
    public int EffectiveLuck;

    [FieldOffset(0x278)]
    public EquipGameData EquipGameData;

    /// <summary>vtable of an embedded NS_SPRJ::FaceData, whose own fields aren't traced</summary>
    [FieldOffset(0x740)]
    public nint FaceData;

    [FieldOffset(0x858)]
    public EquipInventoryData* EquipInventoryData;

    /// <summary>Points to a NS_SPRJ::GestureGameData</summary>
    [FieldOffset(0x860)]
    public nint GestureGameData;

    [FieldOffset(0x868)]
    public ulong Unk_868;

    [FieldOffset(0x870)]
    public byte Unk_870;

    [FieldOffset(0x878)]
    public ulong Unk_878;

    [FieldOffset(0x8B8)]
    public ulong Unk_8B8;

    [FieldOffset(0x8C0)]
    public ulong Unk_8C0;

    [FieldOffset(0x8C8)]
    public ulong Unk_8C8;

    [FieldOffset(0x9C0)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect;

    [FieldOffset(0x9C8)]
    public MenuRefSpecialEffect* MenuRefSpecialEffect_9C8;

    [FieldOffset(0xA04)]
    public uint Unk_A04;
}
