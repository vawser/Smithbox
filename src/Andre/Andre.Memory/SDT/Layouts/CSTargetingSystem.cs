using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTargetingSystem. Finds and remembers the targets of one AI, and how alert it is.</summary>
[GameClass("NS_SPRJ::SprjTargetingSystem", Vtable = 0x29635C0, Size = 0x190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct CSTargetingSystem
{
    [FieldOffset(0x0)]
    public CSTargetingSystemBase Base;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x88)]
    public nint TargetAccessorBase;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xA0)]
    public nint TargetAccessorBase_A0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xB0)]
    public nint TargetAccessorBase_B0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint TargetAccessorBase_E0;

    /// <summary>vtable of an embedded NS_SPRJ::SprjTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x110)]
    public nint TargetAccessorBase_110;

    /// <summary>
    /// Bit 0: HasTargetMissedAttack. An attack of the target missed (61FA90 sets it, 61F0A0 raises interrupt 6 for it, INTERUPT_MissSwing in the game's scripts)<br/>
    /// Bit 1: HasTargetBegunGuard (61F980 sets it, 61F0A0 raises interrupt 7 for it, INTERUPT_GuardBegin in the game's scripts)<br/>
    /// Bit 2: HasTargetEndedGuard (61FA50 sets it, 61F0A0 raises interrupt 8 for it, INTERUPT_GuardFinish in the game's scripts)<br/>
    /// Bit 3: IsTargetGuardBroken (61F9C0 sets it, 61F0A0 raises interrupt 9 for it, INTERUPT_GuardBreak in the game's scripts)<br/>
    /// Bit 4: HasTargetGuarded (61F9C0 sets it for a guard that held, 61F0A0 raises interrupt 20 for it, INTERUPT_TargetIsGuard in the game's scripts)<br/>
    /// Bit 5: IsTargetGuardBlownOff (61F9C0 sets it, 61F0A0 raises interrupt 34 for it, INTERUPT_GuardBreakBlow in the game's scripts)<br/>
    /// Bit 6: HasTargetAttacked. The AI noticed an attack of the target (61F620 sets it, 61F0A0 raises interrupt 1 for it, INTERUPT_FindAttack in the game's scripts)<br/>
    /// Bit 7: HasTargetShot (61FCE0 sets it, 61F0A0 raises interrupt 10 for it, INTERUPT_Shoot in the game's scripts)<br/>
    /// Bit 8: IsShotAboutToHit (61FD20 sets it, 61F0A0 raises interrupt 11 for it, INTERUPT_ShootImpact in the game's scripts)<br/>
    /// Bit 9: HasTargetUsedItem (61FD60 sets it, 61F0A0 raises interrupt 12 for it, INTERUPT_UseItem in the game's scripts)<br/>
    /// Bit 10: IsParryTiming. An attack of the target can be parried now (61FAD0 sets it within ParryTimingDistance, 61F0A0 raises interrupt 24 for it, INTERUPT_ParryTiming in the game's scripts)<br/>
    /// Bit 11: IsLookedAtByTarget (61FF40 sets it while the target faces the character within 45 degrees, 61F0A0 raises interrupt 30 for it)<br/>
    /// Bit 12: ChecksLookedAtByTarget. The script wants to know when the target looks at the character (AI Lua SetEnableInterrupt_LookedTarget; 61FF40 does the check only while it is set)<br/>
    /// Bit 14: IsInsideBattleArea (AI Lua IsInsideBattleArea (5E55A0) returns it)<br/>
    /// Bit 15: WasInsideBattleArea. IsInsideBattleArea at the last check (61F0A0 compares it with IsInsideBattleArea and raises interrupt 13 or 14 for a change)<br/>
    /// Bit 17: HasBeenDamaged (61F720 sets it with LatestAttackedDirection, 61F0A0 raises interrupt 47 for it, INTERUPT_OnCreateDamage in the game's scripts)<br/>
    /// Bit 18: IsTargetedByTarget. The AI's target has this character as its own target (61F660 sets it when the target aims at this character, 61F0A0 raises interrupt 52 when it comes on, INTERUPT_BackstabRisk in the game's scripts)<br/>
    /// Bit 19: WasTargetedByTarget. IsTargetedByTarget at the last check (61F0A0 compares it with IsTargetedByTarget)<br/>
    /// Bit 21: SendsDetectionMark. The menus get the mark above the enemy from this AI, also while a special effect hides it (61FF40 sets it while it sends the state of the mark to the menus)<br/>
    /// </summary>
    [FieldOffset(0x150)]
    public uint Flags_150;
    public readonly bool HasTargetMissedAttack => (Flags_150 >> 0 & 1) != 0;
    public readonly bool HasTargetBegunGuard => (Flags_150 >> 1 & 1) != 0;
    public readonly bool HasTargetEndedGuard => (Flags_150 >> 2 & 1) != 0;
    public readonly bool IsTargetGuardBroken => (Flags_150 >> 3 & 1) != 0;
    public readonly bool HasTargetGuarded => (Flags_150 >> 4 & 1) != 0;
    public readonly bool IsTargetGuardBlownOff => (Flags_150 >> 5 & 1) != 0;
    public readonly bool HasTargetAttacked => (Flags_150 >> 6 & 1) != 0;
    public readonly bool HasTargetShot => (Flags_150 >> 7 & 1) != 0;
    public readonly bool IsShotAboutToHit => (Flags_150 >> 8 & 1) != 0;
    public readonly bool HasTargetUsedItem => (Flags_150 >> 9 & 1) != 0;
    public readonly bool IsParryTiming => (Flags_150 >> 10 & 1) != 0;
    public readonly bool IsLookedAtByTarget => (Flags_150 >> 11 & 1) != 0;
    public readonly bool ChecksLookedAtByTarget => (Flags_150 >> 12 & 1) != 0;
    public readonly bool IsInsideBattleArea => (Flags_150 >> 14 & 1) != 0;
    public readonly bool WasInsideBattleArea => (Flags_150 >> 15 & 1) != 0;
    public readonly bool HasBeenDamaged => (Flags_150 >> 17 & 1) != 0;
    public readonly bool IsTargetedByTarget => (Flags_150 >> 18 & 1) != 0;
    public readonly bool WasTargetedByTarget => (Flags_150 >> 19 & 1) != 0;
    public readonly bool SendsDetectionMark => (Flags_150 >> 21 & 1) != 0;

    /// <summary>Distance in which an attack of the target tells the script that it can parry.</summary>
    [FieldOffset(0x154)]
    [Source("game property AI.Targeting.InterruptParryTimingDist, debug menu text パリィタイミング有効距離")]
    public float ParryTimingDistance;

    /// <summary>0 none, 1 caution, 2 find, 3 battle.</summary>
    [FieldOffset(0x158)]
    [Source("AI Lua GetCurrTargetState returns it; IsCautionState, IsFindState and IsBattleState test it for 1, 2 and 3")]
    public int TargetState;

    /// <summary>TargetState at the update before, with the same values.</summary>
    [FieldOffset(0x15C)]
    [Source("AI Lua GetPrevTargetState returns it; 62BC00 copies TargetState here at each update")]
    public int PreviousTargetState;

    /// <summary>What the AI goes after: 0 nothing, 1 a lure, 2 a hallucination, 3 an enemy, 4 a sound, 5 the last remembered place, 6 an indicated place, 7 a corpse.</summary>
    [FieldOffset(0x160)]
    [Source("AI Lua GetCurrTargetType returns it, 6208C0 works it out from the lists of targets")]
    public int TargetType;

    [FieldOffset(0x164)]
    [Source("61FF40 copies TargetType here before each update")]
    public int PreviousTargetType;

    /// <summary>Direction of the last attack that hit the character, as in its AtkParam row; 0 when there is no row.</summary>
    [FieldOffset(0x168)]
    [Source("AI Lua GetLatestAttackedDir returns it; 61F720 stores AtkParam.atkDir_forSfx of the attack")]
    public int LatestAttackedDirection;

    /// <summary>Handle of the battle target one update earlier, -1 for none.</summary>
    [FieldOffset(0x16C)]
    [Source("61FF40 moves BattleTargetHandle here each update")]
    public int PreviousBattleTargetHandle;

    /// <summary>Handle of the character the AI fights, -1 for none.</summary>
    [FieldOffset(0x170)]
    [Source("61FF40 stores the handle of the target while TargetState is 3, else -1")]
    public int BattleTargetHandle;

    /// <summary>The mark above the enemy: -1 hidden by a special effect, 0 nothing noticed, 1 caution, 2 the AI fights or has found the player.</summary>
    [FieldOffset(0x174)]
    [Source("61FF40 sends it to the menus with the fill of the mark")]
    public int DetectionMarkState;

    [FieldOffset(0x178)]
    [Source("debug menu text Draw Target Parry Timing Region")]
    public bool DrawsParryRegion;

    /// <summary>Not named yet. Seen: compared with 0; address passed as r8 to 25E1890.</summary>
    [FieldOffset(0x179)]
    public byte Unk_179;

    /// <summary>Debug list of the changes of TargetState; normally null.</summary>
    [FieldOffset(0x180)]
    [Source("61E2C0 makes it only when CSWorldAiManager allows it, menu text Draw AI State History")]
    public nint StateHistory;
}
