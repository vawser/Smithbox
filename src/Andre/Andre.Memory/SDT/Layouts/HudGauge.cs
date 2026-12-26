using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What AppMenu::NewMenuSystem points to at 0x930. It has no vtable, so the game doesn't tell its name. Health and posture gauge of an enemy, a boss or another player on the HUD</summary>
[GameClass("AppMenu::NewMenuSystem+930", Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct HudGauge
{
    /// <summary>True to show the gauge</summary>
    [FieldOffset(0x0)]
    [Source("E34100 sets it from the visible state of the entry in MenuMan")]
    public bool IsShown;

    /// <summary>True when the player is locked on to the character</summary>
    [FieldOffset(0x2)]
    [Source("E34100 copies IsLockedOn of the entry in MenuMan")]
    public bool IsLockedOn;

    /// <summary>Handle of the character</summary>
    [FieldOffset(0x4)]
    [Source("E34100 copies the handle of the entry in MenuMan")]
    public int ChrHandle;

    /// <summary>Screen X of the gauge</summary>
    [FieldOffset(0x8)]
    [Source("E34100 copies the screen position of the entry in MenuMan")]
    public int X;

    /// <summary>Screen Y of the gauge</summary>
    [FieldOffset(0xC)]
    [Source("E34100 copies the screen position of the entry in MenuMan")]
    public int Y;

    /// <summary>Deathblows still needed to kill the character</summary>
    [FieldOffset(0x10)]
    [Source("E34100 stores what AI Lua GetNinsatsuNum returns (BD5870)")]
    public int DeathblowsRemaining;

    /// <summary>Deathblow marks of the character</summary>
    [FieldOffset(0x14)]
    [Source("E34100 stores what AI Lua GetNinsatsuMaxNum returns (BD5830)")]
    public int MaxDeathblowCount;

    /// <summary>Current health</summary>
    [FieldOffset(0x18)]
    [Source("E34100 copies SprjChrDataModule.Hp")]
    public int Hp;

    /// <summary>Maximum health</summary>
    [FieldOffset(0x1C)]
    [Source("E34100 copies SprjChrDataModule.MaxHp")]
    public int MaxHp;

    /// <summary>How far the posture bar is filled</summary>
    [FieldOffset(0x30)]
    [Source("E34100 stores maximum stamina minus stamina, or the maximum when posture is broken")]
    public int Posture;

    /// <summary>Value at which posture breaks</summary>
    [FieldOffset(0x34)]
    [Source("E34100 copies MaxStamina")]
    public int MaxPosture;

    /// <summary>How far the posture bar stays filled when all posture that can be regained is regained</summary>
    [FieldOffset(0x38)]
    [Source("E34100 stores MaxPosture minus RegainablePosture of SprjChrDataModule, or the maximum when posture is broken")]
    public int UnregainablePosture;

    /// <summary>Look of the posture bar, chosen by special effects</summary>
    [FieldOffset(0x3C)]
    [Source("C699A0 reads SpEffectVfxParam.staminaFeExpressionType")]
    public int PostureBarStyle;

    /// <summary>State of the posture: 2 is broken</summary>
    [FieldOffset(0x40)]
    [Source("E34100 copies 1A40 of the character; 2 shows a full bar")]
    public int PostureState;

    /// <summary>Seconds the posture bar still stays on the screen; -1 for no limit: while there is posture damage on a boss or a locked on enemy, and for other enemies while the posture state is 2 or 3 or they lost posture a moment ago</summary>
    [FieldOffset(0x44)]
    [Source("D4E4C0 shows the bar while it is not 0; E34100 sets -1 or, once that ends, MenuParam.SpMinimumDispTime, then counts it down to 0; E339E0 does it for bosses; 8BB150 starts the time since the last posture loss (BD6F90)")]
    public float PostureBarTime;

    /// <summary>Colour number of the role name shown with the gauge</summary>
    [FieldOffset(0xB0)]
    [Source("E34100 copies RoleParam.roleNameColor, 1 without a row")]
    public int RoleNameColor;
}
