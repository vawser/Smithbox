using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::ChrIns points to at 0x320. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+320")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x258)]
public unsafe struct ChrModules
{
    /// <summary>HP, death flags, map part data and name.</summary>
    [FieldOffset(0x0)]
    [Source("751400 puts the object made by 829160 into the slot")]
    public CSChrDataModule* Data;

    /// <summary>Flags that animations set while they play.</summary>
    [FieldOffset(0x8)]
    [Source("751400 puts the object made by 75D690 into the slot")]
    public CSChrActionFlagModule* ActionFlag;

    /// <summary>Not named yet. Seen: points to an object: reads its +650 (UInt64); tested for 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Animation that is playing and its events.</summary>
    [FieldOffset(0x18)]
    [Source("751400 puts the object made by 7895A0 into the slot")]
    public CSChrTimeActModule* TimeAct;

    /// <summary>Build-up of status effects.</summary>
    [FieldOffset(0x20)]
    [Source("751400 puts the object made by 860150 into the slot")]
    public CSChrResistModule* Resist;

    /// <summary>Behaviour graph: animations and their blending.</summary>
    [FieldOffset(0x28)]
    [Source("751400 puts the object made by 7E6400 into the slot")]
    public CSChrBehaviorModule* Behavior;

    /// <summary>Keeps the behaviour the same in online play.</summary>
    [FieldOffset(0x30)]
    [Source("751400 puts the object made by 7F0660 into the slot")]
    public CSChrActSyncModule* BehaviorSync;

    /// <summary>Link to the AI of the character.</summary>
    [FieldOffset(0x38)]
    [Source("751400 puts the object made by 822E30 into the slot")]
    public CSChrAiModule* Ai;

    /// <summary>Super armor. A PlayerIns has CSPlayerSuperArmorModule here, an EnemyIns CSEnemySuperArmorModule.</summary>
    [FieldOffset(0x40)]
    [Source("B6FE50 (player, 8F3E10) and 94A550 (enemy, 8F3800) put their own class into the slot")]
    public CSChrSuperArmorModule* SuperArmor;

    /// <summary>Conversations.</summary>
    [FieldOffset(0x50)]
    [Source("751400 puts the object made by 863310 into the slot")]
    public CSChrTalkModule* Talk;

    /// <summary>Animations asked for by events and talk scripts.</summary>
    [FieldOffset(0x58)]
    [Source("751400 puts the object made by 82D0C0 into the slot")]
    public CSChrEventModule* Event;

    /// <summary>Magic, left over from other games. A PlayerIns has CSPlayerMagicModule here, an EnemyIns CSEnemyMagicModule.</summary>
    [FieldOffset(0x60)]
    [Source("B6FE50 (player, 8C04E0) and 94A550 (enemy, 8BFC10) put their own class into the slot")]
    public CSChrMagicModule* Magic;

    /// <summary>Position, speed, gravity and contact with the ground.</summary>
    [FieldOffset(0x68)]
    [Source("751400 puts the object made by 8C4FF0 into the slot")]
    public CSChrPhysicsModule* Physics;

    /// <summary>Falling.</summary>
    [FieldOffset(0x70)]
    [Source("751400 puts the object made by 88DE80 into the slot")]
    public CSChrFallModule* Fall;

    /// <summary>Ladders. A PlayerIns has CSPlayerLadderModule here.</summary>
    [FieldOffset(0x78)]
    [Source("751400 and 94A550 (enemy) put the object made by 8AD0E0 into the slot, B6FE50 (player) that of 8AEDF0")]
    public CSChrLadderModule* Ladder;

    /// <summary>Buttons and actions asked for in this frame.</summary>
    [FieldOffset(0x80)]
    [Source("751400 puts the object made by 762420 into the slot")]
    public CSChrActionRequestModule* ActionRequest;

    /// <summary>Throws and other attacks that two characters play together.</summary>
    [FieldOffset(0x88)]
    [Source("B6FE50 (player) and 94A550 (enemy) put the object made by 8F48C0 into the slot")]
    public CSChrThrowModule* Throw;

    /// <summary>Grabbing.</summary>
    [FieldOffset(0x90)]
    [Source("B6FE50 (player) and 94A550 (enemy) put the object made by 896E00 into the slot")]
    public CSChrGrabModule* Grab;

    /// <summary>Short stop when a hit lands.</summary>
    [FieldOffset(0x98)]
    [Source("751400 puts the object made by 8A84B0 into the slot")]
    public CSChrHitStopModule* HitStop;

    /// <summary>Takes hits and works out their damage. A PlayerIns has CSPlayerDamageModule here, an EnemyIns CSEnemyDamageModule.</summary>
    [FieldOffset(0xA0)]
    [Source("B6FE50 (player, 8879D0) and 94A550 (enemy, 887020) put their own class into the slot")]
    public CSChrDamageModule* Damage;

    /// <summary>Material the character stands on and is made of. A PlayerIns has CSPlayerMaterialModule here, an EnemyIns CSEnemyMaterialModule.</summary>
    [FieldOffset(0xA8)]
    [Source("B6FE50 (player, 8C2030) and 94A550 (enemy, 8C1A80) put their own class into the slot")]
    public CSChrMaterialModule* Material;

    /// <summary>Pushes the character back after a hit. A PlayerIns has CSPlayerKnockBackModule here, an EnemyIns CSEnemyKnockBackModule.</summary>
    [FieldOffset(0xB0)]
    [Source("B6FE50 (player, 8AC950) and 94A550 (enemy, 8AC3D0) put their own class into the slot")]
    public CSChrKnockBackModule* KnockBack;

    /// <summary>Particle effects.</summary>
    [FieldOffset(0xB8)]
    [Source("751400 puts the object made by 8EC070 into the slot")]
    public CSChrSfxModule* Sfx;

    /// <summary>Visual effects of SpEffects.</summary>
    [FieldOffset(0xC0)]
    [Source("751400 puts the object made by 8FD5F0 into the slot")]
    public CSChrVfxModule* Vfx;

    /// <summary>Variables of the behaviour graph.</summary>
    [FieldOffset(0xC8)]
    [Source("751400 puts the object made by 7E0420 into the slot")]
    public CSCharaPrivateData* BehaviorData;

    /// <summary>Changes material values of the model.</summary>
    [FieldOffset(0xD8)]
    [Source("751400 puts the object made by 8340C0 into the slot")]
    public CSChrModelParamModifierModule* ModelParamModifier;

    /// <summary>Effects and sounds of steps.</summary>
    [FieldOffset(0xF0)]
    [Source("751400 puts the object made by 88F2F0 into the slot")]
    public CSChrFootEffectModule* FootEffect;

    /// <summary>Riding on another character.</summary>
    [FieldOffset(0xF8)]
    [Source("751400 puts the object made by 8E4340 into the slot")]
    public CSChrRideModule* Ride;

    /// <summary>Moves single bones.</summary>
    [FieldOffset(0x100)]
    [Source("751400 puts the object made by 78B400 into the slot")]
    public CSChrBoneMoveModule* BoneMove;

    /// <summary>Checks what is above the character.</summary>
    [FieldOffset(0x110)]
    [Source("751400 puts the object made by 75B560 into the slot")]
    public CSChrAboveShadowTestModule* AboveShadowTest;

    /// <summary>Moves the character with its legs and boosters.</summary>
    [FieldOffset(0x118)]
    [Source("751400 puts the object made by 837000 into the slot")]
    public CSChrMovementModule* Movement;

    /// <summary>Boosters.</summary>
    [FieldOffset(0x120)]
    [Source("751400 puts the object made by 78E370 into the slot")]
    public CSChrBoostModule* Boost;

    /// <summary>Quick boost.</summary>
    [FieldOffset(0x128)]
    [Source("751400 puts the object made by 8E2C50 into the slot")]
    public CSChrQuickBoostModule* QuickBoost;

    /// <summary>Aiming and shooting.</summary>
    [FieldOffset(0x130)]
    [Source("751400 puts the object made by 8EE860 into the slot")]
    public CSChrShootModule* Shoot;

    /// <summary>Weapons in the weapon slots.</summary>
    [FieldOffset(0x138)]
    [Source("751400 puts the object made by 8FF880 into the slot")]
    public CSChrWeaponModule* Weapon;

    /// <summary>Guarding, as with a shield.</summary>
    [FieldOffset(0x140)]
    [Source("751400 puts the object made by 89BDC0 into the slot")]
    public CSChrGuardModule* Guard;

    /// <summary>Pulse armor.</summary>
    [FieldOffset(0x148)]
    [Source("751400 puts the object made by 8A02C0 into the slot")]
    public CSChrPaModule* Pa;

    /// <summary>EN.</summary>
    [FieldOffset(0x150)]
    [Source("751400 puts the object made by 889CD0 into the slot")]
    public CSEnergyModule* Energy;

    /// <summary>Animations of actions.</summary>
    [FieldOffset(0x158)]
    [Source("751400 puts the object made by 771AC0 into the slot")]
    public CSChrActionTimeActModule* ActionTimeAct;

    /// <summary>Stamina value.</summary>
    [FieldOffset(0x160)]
    [Source("751400 puts the object made by 88C710 into the slot")]
    public CSStaminaModule* Stamina;

    /// <summary>Turning.</summary>
    [FieldOffset(0x168)]
    [Source("751400 puts the object made by 8FAE90 into the slot")]
    public CSChrTurnModule* Turn;

    /// <summary>Turns parts of the body to the target.</summary>
    [FieldOffset(0x170)]
    [Source("751400 puts the object made by 8BC6A0 into the slot")]
    public CSChrPartsLookAtModule* PartsLookAt;

    /// <summary>Hangs the character on another one.</summary>
    [FieldOffset(0x178)]
    [Source("751400 puts the object made by 76E290 into the slot")]
    public CSChrAttachModule* Attach;

    /// <summary>Sounds.</summary>
    [FieldOffset(0x180)]
    [Source("751400 puts the object made by 8F1C30 into the slot")]
    public CSChrSoundModule* Sound;

    /// <summary>Animations added to the running one.</summary>
    [FieldOffset(0x188)]
    [Source("751400 puts the object made by 7696B0 into the slot")]
    public CSAddAnimModule* AddAnim;

    /// <summary>Jumps off walls.</summary>
    [FieldOffset(0x190)]
    [Source("751400 puts the object made by 866DC0 into the slot")]
    public CSChrWallJumpModule* WallJump;

    /// <summary>Movement along a wire.</summary>
    [FieldOffset(0x198)]
    [Source("751400 puts the object made by 90E810 into the slot")]
    public CSChrWireActionModule* WireAction;

    /// <summary>Stealth.</summary>
    [FieldOffset(0x1A8)]
    [Source("751400 puts the object made by 862A20 into the slot")]
    public CSChrStealthModule* Stealth;

    /// <summary>Hacking damage. Only enemies have it.</summary>
    [FieldOffset(0x1B0)]
    [Source("94A550 (enemy) puts the object made by 8A7A20 into the slot")]
    public CSChrHackingDamageModule* HackingDamage;

    /// <summary>Barrier with a durability of its own.</summary>
    [FieldOffset(0x1B8)]
    [Source("751400 puts the object made by 89A930 into the slot")]
    public CSChrFpsBarrierModule* FpsBarrier;

    /// <summary>Shaking of the model.</summary>
    [FieldOffset(0x1C0)]
    [Source("751400 puts the object made by 82F080 into the slot")]
    public CSChrJigglerModule* Jiggler;

    /// <summary>
    /// Debug values for the thrusters.<br/>
    /// Points to a CS::CSDbgThrustersModule<br/>
    /// </summary>
    [FieldOffset(0x1C8)]
    [Source("751400 puts the object made by 9AAE10 into the slot")]
    public nint DebugThrusters;

    /// <summary>Thrusters.</summary>
    [FieldOffset(0x1D0)]
    [Source("751400 puts the object made by 864E10 into the slot")]
    public CSChrThrustersModule* Thrusters;

    /// <summary>Limits for turning parts to the target.</summary>
    [FieldOffset(0x1D8)]
    [Source("751400 puts the object made by 8AF7E0 into the slot")]
    public CSChrLookAtConstraintModule* LookAtConstraint;

    /// <summary>Upper body.</summary>
    [FieldOffset(0x1E0)]
    [Source("751400 puts the object made by 78A800 into the slot")]
    public CSChrBodyTrunkModule* BodyTrunk;

    /// <summary>Animations added for held weapons.</summary>
    [FieldOffset(0x1E8)]
    [Source("B6FE50 (player) and 94A550 (enemy) put the object made by 76C660 into the slot")]
    public CSAddWeaponHoldAnimModule* AddWeaponHoldAnim;

    /// <summary>State of the feet.</summary>
    [FieldOffset(0x1F0)]
    [Source("751400 puts the object made by 82DAD0 into the slot")]
    public CSChrFootInfoModule* FootInfo;

    /// <summary>Scan. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x1F8)]
    [Source("B6FE50 (player) puts the object made by 8E9260 into the slot")]
    public CSChrScanModule* Scan;

    /// <summary>Nerve load. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x200)]
    [Source("B6FE50 (player) puts the object made by 85E480 into the slot")]
    public CSChrNerveLoadModule* NerveLoad;

    /// <summary>Parts that can be destroyed.</summary>
    [FieldOffset(0x208)]
    [Source("751400 puts the object made by 8273E0 into the slot")]
    public CSChrPartsBreakModule* PartsBreak;

    /// <summary>First of three warnings that show a direction. Only a CS::PlayerIns has them.</summary>
    [FieldOffset(0x210)]
    [Source("B6FE50 (player) puts the object made by 824350 into the slot")]
    public CSChrDirectionalAlertModule* DirectionalAlert1;

    /// <summary>Second warning that shows a direction.</summary>
    [FieldOffset(0x218)]
    [Source("B6FE50 (player) puts the object made by 824350 into the slot")]
    public CSChrDirectionalAlertModule* DirectionalAlert2;

    /// <summary>Third warning that shows a direction.</summary>
    [FieldOffset(0x220)]
    [Source("B6FE50 (player) puts the object made by 824350 into the slot")]
    public CSChrDirectionalAlertModule* DirectionalAlert3;

    /// <summary>OS tuning. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x228)]
    [Source("B6FE50 (player) puts the object made by 888FD0 into the slot")]
    public CSChrOsReinforceModule* OsReinforce;

    /// <summary>Hanging parts such as cables.</summary>
    [FieldOffset(0x230)]
    [Source("751400 puts the object made by 795A00 into the slot")]
    public CSChrBraidModule* Braid;

    /// <summary>Display of shots. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x238)]
    [Source("B6FE50 (player) puts the object made by 861E60 into the slot")]
    public CSChrShootIndicationModule* ShootIndication;

    /// <summary>Item instances of the character. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x240)]
    [Source("B6FE50 (player) puts the object made by 825590 into the slot")]
    public CSChrGaitemModule* Gaitem;

    /// <summary>Missile locks. Only a CS::PlayerIns has it.</summary>
    [FieldOffset(0x248)]
    [Source("B6FE50 (player) puts the object made by 8EDB50 into the slot")]
    public CSChrMissileLockModule* MissileLock;

    /// <summary>Second kind of pulse armor.</summary>
    [FieldOffset(0x250)]
    [Source("751400 puts the object made by 8A6570 into the slot")]
    public CSChrStayPaModule* StayPa;
}
