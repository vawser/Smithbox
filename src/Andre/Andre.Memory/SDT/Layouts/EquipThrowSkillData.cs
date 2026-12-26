using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EquipThrowSkillData. The equipped ninjutsu of one player. There is only one slot.</summary>
[GameClass("NS_SPRJ::EquipThrowSkillData", Vtable = 0x2A45DF0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct EquipThrowSkillData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Equipment this belongs to.</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public EquipGameData* EquipGameData;

    /// <summary>The slot as two numbers: EquipParamGoods ID of the ninjutsu, then its inventory entry index (-1 for none).</summary>
    [FieldOffset(0x18)]
    [Source("A91ED0 takes slot 0 only and stores an EquipParamGoods ID of goodsType 8 with the index from 79D7E0; A92270 empties it")]
    public fixed int ThrowSkillSlot[2];

    /// <summary>Selected slot: 0, or -1 for none.</summary>
    [FieldOffset(0x20)]
    [Source("debug menu A92090; constructor A91D50 starts it at -1; A91ED0 and A92270 change it")]
    public int SelectedSlot;
}
