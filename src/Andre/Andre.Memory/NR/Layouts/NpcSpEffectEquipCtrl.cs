using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::NpcSpEffectEquipCtrl. Keeps the SpEffects that NpcParam gives a character</summary>
[GameClass("CS::NpcSpEffectEquipCtrl", Vtable = 0x2C1B410, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NpcSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the character's NpcParam row at its start</summary>
    [FieldOffset(0x28)]
    [Source("4FFFB0 stores it, 672700 hands over PlayerIns+618; 5000D0 reads the row through it")]
    public nint NpcParamHolder;

    /// <summary>Holds only the effect of the second day, NpcParam.day2SpEffectID</summary>
    [FieldOffset(0x30)]
    [Source("500040 sets it and makes a single slot; 5000D0 then reads NpcParam.day2SpEffectID")]
    public bool IsDay2Effect;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x31)]
    public byte Unk_31;
}
