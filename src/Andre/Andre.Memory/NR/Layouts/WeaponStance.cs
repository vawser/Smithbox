using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::PlayerIns points to at 0x668. It has no vtable, so the game doesn't tell its name. Weapon types and arm style of a player at the last update, to see when they change</summary>
[GameClass("CS::PlayerIns+668")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct WeaponStance
{
    /// <summary>Motion category of the weapon in the left hand.</summary>
    [FieldOffset(0x0)]
    [Source("4DC4B0 compares it with the motion category of slot -2 (381970)")]
    public int LeftWeaponMotionCategory;

    /// <summary>Motion category of the weapon in the right hand.</summary>
    [FieldOffset(0x4)]
    [Source("4DC4B0 compares it with the motion category of slot -1 (381970)")]
    public int RightWeaponMotionCategory;

    /// <summary>Motion of the way the weapon is held.</summary>
    [FieldOffset(0x8)]
    [Source("4DC4B0 compares it with the motion ID of the weapon held with both hands, or wepmotionOneHandId of the right one (381A00)")]
    public int GripMotionId;
}
