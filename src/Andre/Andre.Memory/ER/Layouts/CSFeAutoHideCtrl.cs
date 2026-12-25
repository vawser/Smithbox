using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFeAutoHideCtrl. Auto-hide of the HUD: keeps for each part how long it stays visible</summary>
[GameClass("CS::CSFeAutoHideCtrl", Vtable = 0x2AA1DC0, Size = 0xB08)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB08)]
public unsafe struct CSFeAutoHideCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>What decides about the parts; 0 show all, 1 in danger or locked on, 2 quiet</summary>
    [FieldOffset(0x8)]
    [Source("0 keeps every part visible, 1 from an alert of the sound manager or a lock-on, 2 once CombatTimeLeft ran out (769650, 76B140)")]
    public byte State;

    /// <summary>Seconds until the HUD counts as quiet again</summary>
    [FieldOffset(0xC)]
    [Source("set to 6 seconds in danger and to at least 0.5 while locked on; counts down in state 1 (76B2D0)")]
    public float CombatTimeLeft;

    /// <summary>Seconds each HUD part stays visible, in the order of ArePartsShown</summary>
    [FieldOffset(0x10)]
    [Source("the show functions raise a part to 2 or 2.5 seconds, 76B2D0 counts them down")]
    public fixed float PartTimes[14];

    /// <summary>Whether each part is visible: Rune Arc icon, HP, FP, stamina, status icons, spell, weapon skill, quick item, left weapon, right weapon, ammo, runes, compass, voice icon</summary>
    [FieldOffset(0x48)]
    [Source("769650 sets a part when its time is above 0; 7692A0 clears the parts of the HUD without it")]
    public fixed bool ArePartsShown[14];

    /// <summary>Seconds a prompt or menu still counts as open</summary>
    [FieldOffset(0x58)]
    [Source("set to 0.2 while a prompt or a menu is open (76B140), counted down (76B2D0)")]
    public float PromptTimeLeft;

    /// <summary>Lock-on marker state in the last frame</summary>
    [FieldOffset(0x5C)]
    [Source("copy of CSFeManImp.LockOnMarkerState (769650)")]
    public int LastLockOnState;

    /// <summary>HP in the last frame</summary>
    [FieldOffset(0x60)]
    [Source("copy of CSFeManImp.PlayerHp, a change shows the HP bar (76B3D0)")]
    public int LastHp;

    /// <summary>FP in the last frame</summary>
    [FieldOffset(0x64)]
    [Source("copy of CSFeManImp.PlayerFp, a change shows the FP bar (76B3D0)")]
    public int LastFp;

    /// <summary>Arrows and bolts in the last frame</summary>
    [FieldOffset(0xAE8)]
    [Source("copies of the two ammo counts, fewer shows the ammo slots (76B3D0)")]
    public fixed int LastAmmoCounts[2];

    /// <summary>True to show the slots because the player pressed a switch button</summary>
    [FieldOffset(0xAF4)]
    [Source("set by the spell switch button (7769E0); 76B3D0 then shows the item and weapon slots and 769650 clears it")]
    public bool AreSlotsAsked;
}
