using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::NpcSpEffectEquipCtrl. Keeps the SpEffects that NpcParam gives a character</summary>
[GameClass("CS::NpcSpEffectEquipCtrl", Vtable = 0x2A4ED38, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NpcSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the character's NpcParam row at its start</summary>
    [FieldOffset(0x28)]
    [Source("4F2A20 reads the row's spEffectID0 to 31 through it")]
    public nint NpcParamHolder;

    /// <summary>Holds only the NG+ effect, NpcParam.GameClearSpEffectID</summary>
    [FieldOffset(0x30)]
    [Source("4F29E0 sets it with one slot; 4F2AD0 then reads NpcParam.GameClearSpEffectID")]
    public bool IsGameClearEffect;

    /// <summary>Holds only the DLC effect, NpcParam.dlcGameClearSpEffectID</summary>
    [FieldOffset(0x31)]
    [Source("4F2AD0 then reads NpcParam.dlcGameClearSpEffectID")]
    public bool IsDlcGameClearEffect;
}
