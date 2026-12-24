using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::PlayerGameData</summary>
[GameClass("CS::PlayerGameData", Vtable = 0x29EAFA8, Size = 0xAF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAF0)]
public unsafe struct PlayerGameData
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x3C)] [Source("base stat, read when the effective stats are computed")] public int Vigor;
    [FieldOffset(0x40)] [Source("base stat, read when the effective stats are computed")] public int Mind;
    [FieldOffset(0x44)] [Source("base stat, read when the effective stats are computed")] public int Endurance;
    [FieldOffset(0x48)] [Source("base stat, read when the effective stats are computed")] public int Strength;
    [FieldOffset(0x4C)] [Source("base stat, read when the effective stats are computed")] public int Dexterity;
    [FieldOffset(0x50)] [Source("base stat, read when the effective stats are computed")] public int Intelligence;
    [FieldOffset(0x54)] [Source("base stat, read when the effective stats are computed")] public int Faith;
    [FieldOffset(0x58)] [Source("base stat, read when the effective stats are computed")] public int Arcane;
    [FieldOffset(0x5C)] public uint Unk_5C;
    [FieldOffset(0x60)] [Source("state machine player stat getter")] public int Humanity;
    [FieldOffset(0x64)] [Source("base stat, read when the effective stats are computed")] public int Vitality;
    [FieldOffset(0x68)] [Source("state machine player stat getter")] public int Level;
    [FieldOffset(0x6C)] [Source("state machine player stat getter")] public int Runes;
    [FieldOffset(0x70)] [Source("state machine player stat getter")] public int TotalRunes;
    [FieldOffset(0xBE)] [Source("state machine player stat getter")] public byte Gender;
    [FieldOffset(0xC0)] public byte Unk_C0;
    [FieldOffset(0xC2)] public byte Unk_C2;
    [FieldOffset(0xDF)] [Source("state info trace")] public byte FurlcallingFingerRemedyActive;
    [FieldOffset(0xFF)] [Source("state info trace")] public byte RuneArcActive;
    [FieldOffset(0x288)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveVigor;
    [FieldOffset(0x28C)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveMind;
    [FieldOffset(0x290)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveEndurance;
    [FieldOffset(0x294)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveVitality;
    [FieldOffset(0x298)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveStrength;
    [FieldOffset(0x29C)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveDexterity;
    [FieldOffset(0x2A0)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveIntelligence;
    [FieldOffset(0x2A4)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveFaith;
    [FieldOffset(0x2A8)] [Source("base stat plus the active SpEffects' change, at most 99; state machine player stat getter")] public int EffectiveArcane;
    [FieldOffset(0x2B0)] public EquipGameData EquipGameData;
    [FieldOffset(0x760)] public FaceData FaceData;
    [FieldOffset(0x8D0)] public EquipInventoryData* EquipInventoryData;
    [FieldOffset(0x8D8)] public GestureGameData* GestureGameData;

    /// <summary>Points to a CS::CSRideGameData</summary>
    [FieldOffset(0x8E0)] public nint RideGameData;
    [FieldOffset(0x8E8)] public ulong Unk_8E8;
    [FieldOffset(0x8F8)] public ulong Unk_8F8;
    [FieldOffset(0x938)] public ulong Unk_938;
    [FieldOffset(0x948)] public ulong Unk_948;
    [FieldOffset(0xA80)] public MenuRefSpecialEffect* MenuRefSpecialEffect;
    [FieldOffset(0xA88)] public MenuRefSpecialEffect* MenuRefSpecialEffect_A88;
    [FieldOffset(0xA90)] public MenuRefSpecialEffect* MenuRefSpecialEffect_A90;
    [FieldOffset(0xAD0)] public CSExtparamResolver_forPlayerGameData* ExtparamResolver_forPlayerGameData;
}
