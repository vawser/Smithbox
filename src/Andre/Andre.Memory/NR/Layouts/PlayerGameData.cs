using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerGameData</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x2BE6E28, Size = 0x8A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8A0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x34)] [Source("base stat, read when the effective stats are computed")] public int Vigor;
    [FieldOffset(0x38)] [Source("base stat, read when the effective stats are computed")] public int Mind;
    [FieldOffset(0x3C)] [Source("base stat, read when the effective stats are computed")] public int Endurance;
    [FieldOffset(0x40)] [Source("base stat, read when the effective stats are computed")] public int Strength;
    [FieldOffset(0x44)] [Source("base stat, read when the effective stats are computed")] public int Dexterity;
    [FieldOffset(0x48)] [Source("base stat, read when the effective stats are computed")] public int Intelligence;
    [FieldOffset(0x4C)] [Source("base stat, read when the effective stats are computed")] public int Faith;
    [FieldOffset(0x50)] [Source("base stat, read when the effective stats are computed")] public int Arcane;
    [FieldOffset(0x58)] [Source("state machine player stat getter")] public int Humanity;
    [FieldOffset(0x68)] [Source("state machine player stat getter")] public int Level;
    [FieldOffset(0x6C)] [Source("state machine player stat getter")] public int Runes;
    [FieldOffset(0x70)] [Source("state machine player stat getter")] public int TotalRunes;
    [FieldOffset(0xBE)] [Source("state machine player stat getter")] public byte Gender;
    [FieldOffset(0xC7)] public byte Unk_C7;
    [FieldOffset(0xE8)] public uint Unk_E8;
    [FieldOffset(0x1B8)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveVigor;
    [FieldOffset(0x1BC)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveMind;
    [FieldOffset(0x1C0)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveEndurance;
    [FieldOffset(0x1C4)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveStrength;
    [FieldOffset(0x1C8)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveDexterity;
    [FieldOffset(0x1CC)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveIntelligence;
    [FieldOffset(0x1D0)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveFaith;
    [FieldOffset(0x1D4)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveArcane;
    [FieldOffset(0x1D8)] public EquipGameData EquipGameData;
    [FieldOffset(0x588)] public FaceData FaceData;

    /// <summary>Points to a CS::GestureGameData</summary>
    [FieldOffset(0x6F0)] public nint GestureGameData;
    [FieldOffset(0x6F8)] public PlayerGameData_6F8* Unk_6F8;
    [FieldOffset(0x700)] public nint Unk_700;
    [FieldOffset(0x708)] public ulong Unk_708;
    [FieldOffset(0x710)] public byte Unk_710;
    [FieldOffset(0x718)] public ulong Unk_718;
    [FieldOffset(0x830)] public MenuRefSpecialEffect* MenuRefSpecialEffect;
    [FieldOffset(0x840)] public MenuRefSpecialEffect* MenuRefSpecialEffect_840;
    [FieldOffset(0x858)] public ulong Unk_858;
    [FieldOffset(0x868)] public uint Unk_868;
}
