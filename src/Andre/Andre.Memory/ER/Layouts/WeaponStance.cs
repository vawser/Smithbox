using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::PlayerIns points to at 0x630. It has no vtable, so the game doesn't tell its name. Weapon types and arm style of a player at the last update, to see when they change</summary>
[GameClass("CS::PlayerIns+630")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct WeaponStance
{
    /// <summary>Motion category of the weapon in the left hand.</summary>
    [FieldOffset(0x0)]
    [Source("4D1D60 compares it with EquipParamWeapon.wepmotionCategory of slot -2")]
    public int LeftWeaponMotionCategory;

    /// <summary>Motion category of the weapon in the right hand.</summary>
    [FieldOffset(0x4)]
    [Source("4D1D60 compares it with EquipParamWeapon.wepmotionCategory of slot -1")]
    public int RightWeaponMotionCategory;

    /// <summary>Motion of the way the weapon is held.</summary>
    [FieldOffset(0x8)]
    [Source("4D1D60 compares it with EquipParamWeapon.wepmotionBothHandId of the weapon held with both hands, or wepmotionOneHandId of the right one")]
    public int GripMotionId;
}
