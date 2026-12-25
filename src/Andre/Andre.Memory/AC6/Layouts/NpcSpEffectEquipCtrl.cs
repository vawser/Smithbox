using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::NpcSpEffectEquipCtrl. Keeps the SpEffects that NpcParam gives a character</summary>
[GameClass("CS::NpcSpEffectEquipCtrl", Vtable = 0x3839258, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct NpcSpEffectEquipCtrl
{
    [FieldOffset(0x0)]
    public SpEffectEquipCtrl Base;

    /// <summary>Holds the character's NpcParam row</summary>
    [FieldOffset(0x28)]
    [Source("constructor 961230 stores it; 9613D0 reads the row at +8 of it")]
    public nint NpcParamHolder;

    /// <summary>Holds only the NG+ effect, NpcParam.GameClearSpEffectID</summary>
    [FieldOffset(0x30)]
    [Source("9613D0 returns NpcParam.GameClearSpEffectID when it is set, else the row's own SpEffects")]
    public bool IsGameClearEffect;
}
