using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldChrManDbgImp. Debug settings for all characters. The debug menu labels its members; most keep their start value in the finished game</summary>
[GameClass("NS_SPRJ::WorldChrManDbgImp", Vtable = 0x2A307B0, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct WorldChrManDbgImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>All characters stand still, as after a fatal fall.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu \"Switch All No Update\" (A526B0); CSFallDeadStep and EMEVD set it (11D75C0, 9017D0)")]
    public bool AreUpdatesStopped;

    /// <summary>A debug menu colours the characters by their update rate.</summary>
    [FieldOffset(0x19)]
    [Source("debug menu text")]
    public bool IsUpdateRateDrawn;

    /// <summary>Hides characters whose update level is 5 or more.</summary>
    [FieldOffset(0x1A)]
    [Source("debug menu text")]
    public bool AreSlowUpdatesHidden;

    /// <summary>Characters with update level 5 are updated as slowly as level 30.</summary>
    [FieldOffset(0x1B)]
    [Source("debug menu text; EMEVD 2004[56] sets it, A4E8E0 reads it")]
    public bool IsLevel5Slowed;

    /// <summary>Characters updated every frame.</summary>
    [FieldOffset(0x1C)]
    [Source("A4DB20 counts it up, A509F0 clears it each frame; debug text \"Lv1[%d]\"")]
    public int Level1UpdateCount;

    /// <summary>Characters updated every 2nd frame.</summary>
    [FieldOffset(0x20)]
    [Source("A4DB20 counts it up; debug text \"Lv2[%d]\"")]
    public int Level2UpdateCount;

    /// <summary>Characters updated every 5th frame.</summary>
    [FieldOffset(0x24)]
    [Source("A4DB20 counts it up; debug text \"Lv5[%d]\"")]
    public int Level5UpdateCount;

    /// <summary>Characters updated every 30th frame.</summary>
    [FieldOffset(0x28)]
    [Source("A4DB20 counts it up; debug text \"Lv30[%d]\"")]
    public int Level30UpdateCount;

    /// <summary>Most characters that are updated every frame.</summary>
    [FieldOffset(0x2C)]
    [Source("debug menu \"Lv1 update number\"; A58C30 copies the game property OmissionUpdateNum.Near")]
    public int MaxLevel1Updates;

    /// <summary>Most characters that are updated every 2nd frame.</summary>
    [FieldOffset(0x30)]
    [Source("debug menu \"Lv2 update number\"; A58C40 copies the game property OmissionUpdateNum.Far")]
    public int MaxLevel2Updates;

    /// <summary>Distance from which characters without a draw group go from update level 5 to 30 (metres).</summary>
    [FieldOffset(0x34)]
    [Source("debug menu text; A4E8E0")]
    public float NoGroupSlowDistance;

    /// <summary>Distance from which characters outside the view go from update level 5 to 30 (metres).</summary>
    [FieldOffset(0x38)]
    [Source("debug menu text; A4E8E0")]
    public float OutOfViewSlowDistance;

    /// <summary>Distance from which characters inside the view go from update level 5 to 30 (metres).</summary>
    [FieldOffset(0x3C)]
    [Source("debug menu text; A4E8E0")]
    public float InViewSlowDistance;

    /// <summary>Distance for update level 2 when the character wasn't drawn in the last frame (metres).</summary>
    [FieldOffset(0x40)]
    [Source("debug menu text; A4E8E0")]
    public float UndrawnLevel2Distance;

    /// <summary>Distance for update level 5 when the character wasn't drawn in the last frame (metres).</summary>
    [FieldOffset(0x44)]
    [Source("debug menu text; A4E8E0")]
    public float UndrawnLevel5Distance;

    /// <summary>Distance for update level 30 when the character wasn't drawn in the last frame (metres).</summary>
    [FieldOffset(0x48)]
    [Source("debug menu text; A4E8E0")]
    public float UndrawnLevel30Distance;

    /// <summary>Distance from which ragdolls get a lower update priority (metres).</summary>
    [FieldOffset(0x4C)]
    [Source("debug menu text; A4E8E0")]
    public float RagdollPriorityDistance;

    /// <summary>Has no effect in the finished game.</summary>
    [FieldOffset(0x50)]
    [Source("debug menu \"switch off collision of enemies\" (A52310), the only code that uses it")]
    public bool IsEnemyHitOff;

    /// <summary>Characters cast a shadow up to this LOD level.</summary>
    [FieldOffset(0x54)]
    [Source("debug menu text; 9F78A0 compares the LOD level with it")]
    public int MaxShadowLod;

    /// <summary>Opacity a camouflaged character goes to when it is visible (percent).</summary>
    [FieldOffset(0x5C)]
    [Source("debug menu text; BD1E00 multiplies by it")]
    public float CamouflageOpaqueAlpha;

    /// <summary>Meant as the opacity a camouflaged character goes to when it is hidden (percent). Has no effect.</summary>
    [FieldOffset(0x60)]
    [Source("debug menu text; no other code reads it")]
    public float CamouflageHiddenAlpha;

    /// <summary>Meant as the time in which a camouflaged character becomes visible (seconds). Has no effect.</summary>
    [FieldOffset(0x64)]
    [Source("debug menu text; no other code reads it")]
    public float CamouflageOpaqueTime;

    /// <summary>Meant as the time in which a camouflaged character becomes hidden (seconds). Has no effect.</summary>
    [FieldOffset(0x68)]
    [Source("debug menu text; no other code reads it")]
    public float CamouflageHiddenTime;

    /// <summary>The player moves with the debug dash.</summary>
    [FieldOffset(0x6C)]
    [Source("HKS env 3008 IsDebugDashMoving reads it; B975F0 tests it; nothing in the exe was seen to set it")]
    public bool IsDebugDashOn;

    /// <summary>Meant to let a button switch between walking and swimming. Has no effect.</summary>
    [FieldOffset(0x6E)]
    [Source("debug menu text; game property Game.DbgSwimModeChangeCtrlEnable; no code was seen to read it")]
    public bool IsDebugSwimSwitchOn;

    /// <summary>Allows the debug drawing of the characters.</summary>
    [FieldOffset(0x6F)]
    [Source("debug menu \"all debug drawing\"; A4CA70 draws nothing without it")]
    public bool IsDebugDrawOn;

    /// <summary>Draws the collision of all characters.</summary>
    [FieldOffset(0x70)]
    [Source("debug menu \"All Draw Hit\"")]
    public bool AreAllHitsDrawn;

    /// <summary>Marks characters that are shared between players by who controls them.</summary>
    [FieldOffset(0x71)]
    [Source("debug menu text")]
    public bool IsLocalControlDrawn;

    /// <summary>Shows the collision a character starts on next to its name.</summary>
    [FieldOffset(0x72)]
    [Source("debug menu \"disp first floor hit\"")]
    public bool IsFirstFloorHitDrawn;

    /// <summary>Shows the update state next to the name.</summary>
    [FieldOffset(0x73)]
    [Source("debug menu \"disp update state\"")]
    public bool IsUpdateStateDrawn;

    /// <summary>Shows the death state next to the name.</summary>
    [FieldOffset(0x74)]
    [Source("debug menu \"disp dead state\"")]
    public bool IsDeadStateDrawn;

    /// <summary>Shows the poise (super armour) of the characters.</summary>
    [FieldOffset(0x75)]
    [Source("debug menu text; 9EB0A0 prints current and base value")]
    public bool IsPoiseDrawn;

    /// <summary>Colours the characters by their LOD level.</summary>
    [FieldOffset(0x76)]
    [Source("debug menu text")]
    public bool IsLodDrawn;

    /// <summary>Shows the HP of enemies.</summary>
    [FieldOffset(0x77)]
    [Source("debug menu text; BD5110; game property DbgDrawEnemyHpGauge")]
    public bool IsEnemyHpDrawn;

    /// <summary>Shows the stamina of enemies, which is their posture.</summary>
    [FieldOffset(0x78)]
    [Source("debug menu \"enemy SP gauge\"; BD5110; game property DbgDrawEnemySpGauge")]
    public bool IsEnemyStaminaDrawn;

    /// <summary>Point 3 metres in front of the debug camera, where chosen characters are put.</summary>
    [FieldOffset(0x80)]
    [Source("A75180 stores the camera position plus 3 times its direction; A51010 moves characters there")]
    public Vector4 DebugCameraFrontPosition;

    /// <summary>Direction the debug camera looks in.</summary>
    [FieldOffset(0x90)]
    [Source("A75180 stores the direction it uses for DebugCameraFrontPosition")]
    public Vector4 DebugCameraDirection;

    /// <summary>DebugCameraFrontPosition was set in this frame.</summary>
    [FieldOffset(0xA0)]
    [Source("A75180 sets it, A50880 clears it each frame; A51010 tests it")]
    public bool IsDebugCameraFrontSet;

    /// <summary>Has no effect: the burn values below are always used.</summary>
    [FieldOffset(0xA1)]
    [Source("debug menu \"EnableBurnTest\"; starts at 1; 9D4F10, 9280E0 and 9283C0 use the values below without testing it")]
    public bool IsBurnTestOn;

    /// <summary>Up to this distance from the hit, dissolving starts at once (metres).</summary>
    [FieldOffset(0xA4)]
    [Source("debug menu \"BurnTestBeginDis\"; 9D4F10")]
    public float BurnBeginDistance;

    /// <summary>From this distance on nothing dissolves; before it, the start is delayed the more the further away it is (metres).</summary>
    [FieldOffset(0xA8)]
    [Source("debug menu \"BurnTestEndDist\"; 9D4F10")]
    public float BurnEndDistance;

    /// <summary>BurnBeginDistance for rotten flesh.</summary>
    [FieldOffset(0xAC)]
    [Source("debug menu text; 9D4F10")]
    public float RottenBurnBeginDistance;

    /// <summary>BurnEndDistance for rotten flesh.</summary>
    [FieldOffset(0xB0)]
    [Source("debug menu text; 9D4F10")]
    public float RottenBurnEndDistance;

    /// <summary>Delay of the dissolving at BurnEndDistance (seconds).</summary>
    [FieldOffset(0xB4)]
    [Source("debug menu \"BurnTestEndTime\"; 9D4F10")]
    public float BurnEndTime;

    /// <summary>BurnBeginDistance for lightning damage.</summary>
    [FieldOffset(0xB8)]
    [Source("debug menu text")]
    public float LightningBurnBeginDistance;

    /// <summary>BurnEndDistance for lightning damage.</summary>
    [FieldOffset(0xBC)]
    [Source("debug menu text")]
    public float LightningBurnEndDistance;

    /// <summary>BurnEndTime for lightning damage.</summary>
    [FieldOffset(0xC0)]
    [Source("debug menu text")]
    public float LightningBurnEndTime;

    /// <summary>BurnBeginDistance for a body on fire.</summary>
    [FieldOffset(0xC4)]
    [Source("debug menu text")]
    public float FireBurnBeginDistance;

    /// <summary>BurnEndDistance for a body on fire.</summary>
    [FieldOffset(0xC8)]
    [Source("debug menu text")]
    public float FireBurnEndDistance;

    /// <summary>BurnEndTime for a body on fire.</summary>
    [FieldOffset(0xCC)]
    [Source("debug menu text")]
    public float FireBurnEndTime;

    /// <summary>BurnBeginDistance for magic damage.</summary>
    [FieldOffset(0xD0)]
    [Source("debug menu text")]
    public float MagicBurnBeginDistance;

    /// <summary>BurnEndDistance for magic damage.</summary>
    [FieldOffset(0xD4)]
    [Source("debug menu text")]
    public float MagicBurnEndDistance;

    /// <summary>BurnEndTime for magic damage.</summary>
    [FieldOffset(0xD8)]
    [Source("debug menu text")]
    public float MagicBurnEndTime;

    /// <summary>BurnBeginDistance for dark damage.</summary>
    [FieldOffset(0xDC)]
    [Source("inferred: last of five equal groups; the menu entries for dark show the magic values by mistake")]
    public float DarkBurnBeginDistance;

    /// <summary>BurnEndDistance for dark damage.</summary>
    [FieldOffset(0xE0)]
    [Source("inferred: last of five equal groups")]
    public float DarkBurnEndDistance;

    /// <summary>BurnEndTime for dark damage.</summary>
    [FieldOffset(0xE4)]
    [Source("inferred: last of five equal groups")]
    public float DarkBurnEndTime;

    /// <summary>Meant to use the grass test values below. Has no effect in the finished game.</summary>
    [FieldOffset(0xE8)]
    [Source("debug menu \"grass experiment\"; no other code reads it")]
    public bool IsGrassTestOn;

    [FieldOffset(0xEC)]
    [Source("debug menu text")]
    public int GrassTextureType;

    [FieldOffset(0xF0)]
    [Source("debug menu text")]
    public float GrassHeightScale;

    /// <summary>Number of blades.</summary>
    [FieldOffset(0xF4)]
    [Source("debug menu text")]
    public int GrassCount;

    /// <summary>Distance between blades (metres).</summary>
    [FieldOffset(0xF8)]
    [Source("debug menu text")]
    public float GrassSpacing;

    /// <summary>Colour at the ground, 0 to 1.</summary>
    [FieldOffset(0xFC)]
    [Source("debug menu shows R, G and B")]
    public fixed float GrassBottomColor[3];

    /// <summary>Colour at the tips, 0 to 1.</summary>
    [FieldOffset(0x108)]
    [Source("debug menu shows R, G and B")]
    public fixed float GrassTopColor[3];

    /// <summary>Shows the direction damage came from.</summary>
    [FieldOffset(0x114)]
    [Source("debug menu \"damage direction indicator experiment\"; B63FE0; starts at 0")]
    public bool IsDamageDirectionShown;

    /// <summary>Fall height from which lock-on ends (metres); 0 or less never ends it.</summary>
    [FieldOffset(0x118)]
    [Source("debug menu \"lock experiment\"; 9D3470")]
    public float LockOffFallHeight;

    /// <summary>Hits on super armour stop the motion for a moment.</summary>
    [FieldOffset(0x11C)]
    [Source("debug menu text; B6E5A0 tests it")]
    public bool IsPoiseHitStopOn;

    /// <summary>Characters whose NpcParam hitStopType is 0 get a hit stop as well, and HitStopEndTime replaces the time of the attack.</summary>
    [FieldOffset(0x11D)]
    [Source("debug menu text; B9CD90 and B9D1B0 test it")]
    public bool IsHitStopOn;

    /// <summary>Scale of the length of the hit stop.</summary>
    [FieldOffset(0x124)]
    [Source("debug menu \"hit stop factor\"; B9CD90 multiplies AtkParam.hitStopTime by it when the hit stop type of the character is 1")]
    public float HitStopTimeRate;

    /// <summary>Time in which the motion slows down to a stop (seconds). 0 at the start.</summary>
    [FieldOffset(0x12C)]
    [Source("debug menu text; B9D1B0 and B9DAD0 read it")]
    public float HitStopStartTime;

    /// <summary>Length of the hit stop itself (seconds).</summary>
    [FieldOffset(0x130)]
    [Source("debug menu text")]
    public float HitStopHoldTime;

    /// <summary>Time in which the hit stop wears off (seconds). Only used while IsHitStopOn is set.</summary>
    [FieldOffset(0x134)]
    [Source("debug menu text; B9CD90")]
    public float HitStopEndTime;

    /// <summary>Meant as the knockback distance during the hit stop. Has no effect.</summary>
    [FieldOffset(0x138)]
    [Source("debug menu text; no other code reads it")]
    public float HitStopKnockbackDistance;

    /// <summary>Meant as the knockback time during the hit stop. Has no effect.</summary>
    [FieldOffset(0x13C)]
    [Source("debug menu text; no other code reads it")]
    public float HitStopKnockbackTime;

    /// <summary>Has no effect in the finished game.</summary>
    [FieldOffset(0x144)]
    [Source("debug menu \"Behavior and FootIkTwist\"; 7DEA00 passes it to virtual 98 of the character control, but 7E1C20 there doesn't read it")]
    public bool IsFootIkTwistOn;

    [FieldOffset(0x145)]
    [Source("debug menu \"New KnockBackMode\"; BA3190")]
    public bool IsNewKnockbackOn;

    /// <summary>Number that GetRandomInt always returns; -1 leaves it random.</summary>
    [FieldOffset(0x148)]
    [Source("debug menu \"EzState fix random integer number\"; HKS env 1003 GetRandomInt returns it")]
    public int FixedRandomInt;

    /// <summary>Number of characters that died.</summary>
    [FieldOffset(0x14C)]
    [Source("9FA0C0 counts it up; debug text \"Dead Count\"")]
    public int DeadCount;

    /// <summary>Pad control for the character in ControlledChr.</summary>
    [FieldOffset(0x150)]
    [Source("A52B80 creates it and asserts it as m_dbgPadManipulator; A58CE0 gives it to ControlledChr")]
    public PadManipulator* DebugPadManipulator;

    /// <summary>Connection holder that DebugPadManipulator needs.</summary>
    [FieldOffset(0x158)]
    [Source("A52B80 creates it for DebugPadManipulator")]
    public PlayerSessionHolder* DebugSessionHolder;

    /// <summary>Character the debug pad controls in place of the player; null for none.</summary>
    [FieldOffset(0x160)]
    [Source("A58CE0 gives it the debug pad and freezes the player")]
    public ChrIns* ControlledChr;

    [FieldOffset(0x180)]
    [Source("debug menu \"cross scaling of characters\"")]
    public bool IsCrossScaleOn;

    /// <summary>Shows the scales of the bones.</summary>
    [FieldOffset(0x181)]
    [Source("debug menu text")]
    public bool IsBoneScaleDrawn;

    /// <summary>On: effects of animations follow their dummy poly only when the animation event says so. Off: they always follow.</summary>
    [FieldOffset(0x182)]
    [Source("debug menu text; 9DAE6B and 9DF320")]
    public bool IsSfxFollowOn;

    /// <summary>Effects of animations may start at several dummy polys.</summary>
    [FieldOffset(0x183)]
    [Source("debug menu text")]
    public bool IsSfxMultiDmypolyOn;

    /// <summary>Weapon traces are made without an animation event.</summary>
    [FieldOffset(0x184)]
    [Source("debug menu text")]
    public bool IsAutoWeaponTraceOn;

    /// <summary>Weapon traces start at a row of dummy polys.</summary>
    [FieldOffset(0x185)]
    [Source("debug menu text")]
    public bool IsTraceDmypolyRowOn;

    /// <summary>Shows the effects of magic and items.</summary>
    [FieldOffset(0x186)]
    [Source("debug menu text")]
    public bool IsCastSfxOn;

    /// <summary>Chooses hit effects from the table of materials.</summary>
    [FieldOffset(0x187)]
    [Source("debug menu text; 888960 tests it")]
    public bool IsHitSfxMatrixOn;

    /// <summary>Chooses foot effects from the table of materials.</summary>
    [FieldOffset(0x188)]
    [Source("debug menu text")]
    public bool IsFootSfxMatrixOn;

    /// <summary>Draws where weapon buff effects start.</summary>
    [FieldOffset(0x189)]
    [Source("debug menu text")]
    public bool IsEnchantSfxDrawn;

    /// <summary>Distance between weapon buff effects (metres).</summary>
    [FieldOffset(0x18C)]
    [Source("debug menu text")]
    public float EnchantSfxSpacing;

    /// <summary>Distance between buff effects on whips (metres).</summary>
    [FieldOffset(0x190)]
    [Source("debug menu text")]
    public float WhipSfxSpacing;

    /// <summary>Distance between buff effects on whips that aren't swung (metres).</summary>
    [FieldOffset(0x194)]
    [Source("debug menu text")]
    public float WhipIdleSfxSpacing;

    /// <summary>Chooses hit sounds from the table of materials.</summary>
    [FieldOffset(0x198)]
    [Source("debug menu text")]
    public bool IsHitSoundMatrixOn;

    [FieldOffset(0x199)]
    [Source("debug menu \"switch off the check of the ceremony condition\"")]
    public bool IsCeremonyCheckOff;

    /// <summary>Meant to offer the plain rest menu at Sculptor's Idols.</summary>
    [FieldOffset(0x19A)]
    [Source("debug menu text; game property Debug.IsEnableDefaultBonfireMenu; no code was seen to read it")]
    public bool IsBonfireMenuOn;

    /// <summary>Characters far away stop being active.</summary>
    [FieldOffset(0x19B)]
    [Source("debug menu text; A488B0 reads it")]
    public bool IsDistanceDeactivateOn;

    /// <summary>ActivateDistance and DeactivateDistance replace the distances of the characters.</summary>
    [FieldOffset(0x19C)]
    [Source("debug menu text; 9EF2B0 tests it")]
    public bool IsDistanceOverrideOn;

    /// <summary>Distance at which characters become active (metres).</summary>
    [FieldOffset(0x1A0)]
    [Source("debug menu text; 9EEB60")]
    public float ActivateDistance;

    /// <summary>Distance at which characters stop being active (metres).</summary>
    [FieldOffset(0x1A4)]
    [Source("debug menu text; 9EF2B0 returns its square")]
    public float DeactivateDistance;

    /// <summary>Nothing else uses them.</summary>
    [FieldOffset(0x1A8)]
    [Source("debug menu \"Test\" shows them as Flag0 to Flag7")]
    public fixed bool TestFlags[8];

    /// <summary>Nothing else uses them.</summary>
    [FieldOffset(0x1B0)]
    [Source("debug menu \"Test\" shows them as Id0 to Id7")]
    public fixed int TestIds[8];

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1D0)]
    public byte Unk_1D0;
}
