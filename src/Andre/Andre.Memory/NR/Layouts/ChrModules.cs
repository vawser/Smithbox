using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x1B8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+1B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)]
    public CSChrDataModule* Data;

    [FieldOffset(0x8)]
    public CSChrActionFlagModule* ActionFlag;

    [FieldOffset(0x10)]
    public CSChrBehaviorScriptModule* BehaviorScript;

    /// <summary>Animations whose time act events are being played.</summary>
    [FieldOffset(0x18)]
    [Source("3C74F0 gives it to the functions of CSChrTimeActModule (417360)")]
    public CSChrTimeActModule* TimeAct;

    [FieldOffset(0x20)]
    public CSChrResistModule* Resist;

    [FieldOffset(0x28)]
    public CSChrBehaviorModule* Behavior;

    [FieldOffset(0x30)]
    public CSChrBehaviorSyncModule* BehaviorSync;

    [FieldOffset(0x38)]
    public CSChrAiModule* Ai;

    [FieldOffset(0x40)]
    [Source("constructor")]
    public CSChrSuperArmorModule* SuperArmor;

    [FieldOffset(0x48)]
    [Source("constructor")]
    public CSChrToughnessModule* Toughness;

    [FieldOffset(0x50)]
    public CSChrTalkModule* Talk;

    /// <summary>Animations asked for by events and talk scripts.</summary>
    [FieldOffset(0x58)]
    [Source("3C74F0 gives it to the functions of CSChrEventModule (42A0B0)")]
    public CSChrEventModule* Event;

    [FieldOffset(0x60)]
    [Source("constructor")]
    public CSChrMagicModule* Magic;

    [FieldOffset(0x68)]
    public CSChrPhysicsModule* Physics;

    [FieldOffset(0x70)]
    public CSChrFallModule* Fall;

    [FieldOffset(0x78)]
    [Source("constructor")]
    public CSChrLadderModule* Ladder;

    [FieldOffset(0x80)]
    public CSChrActionRequestModule* ActionRequest;

    [FieldOffset(0x88)]
    [Source("constructor")]
    public CSChrThrowModule* Throw;

    [FieldOffset(0x90)]
    public CSChrHitStopModule* HitStop;

    [FieldOffset(0x98)]
    [Source("constructor")]
    public CSChrDamageModule* Damage;

    [FieldOffset(0xA0)]
    [Source("constructor")]
    public CSChrMaterialModule* Material;

    [FieldOffset(0xA8)]
    [Source("constructor")]
    public CSChrKnockBackModule* KnockBack;

    [FieldOffset(0xB0)]
    public CSChrSfxModule* Sfx;

    /// <summary>Visual effects on the character.</summary>
    [FieldOffset(0xB8)]
    [Source("3C74F0 hands it to 499750, a function of CSChrVfxModule")]
    public CSChrVfxModule* Vfx;

    /// <summary>Values that the behavior graph is given.</summary>
    [FieldOffset(0xC0)]
    [Source("3C9D20 hands it to 3FBBA0, a function of CSChrBehaviorDataModule")]
    public CSChrBehaviorDataModule* BehaviorData;

    [FieldOffset(0xD0)]
    public CSChrModelParamModifierModule* ModelParamModifier;

    [FieldOffset(0xD8)]
    public CSChrDrippingModule* Dripping;

    [FieldOffset(0xE8)]
    public CSChrRideModule* Ride;

    [FieldOffset(0xF0)]
    public CSChrBoneMoveModule* BoneMove;

    [FieldOffset(0xF8)]
    public CSChrWetModule* Wet;

    [FieldOffset(0x100)]
    public CSChrAutoHomingModule* AutoHoming;

    [FieldOffset(0x108)]
    public CSChrAboveShadowTestModule* AboveShadowTest;

    [FieldOffset(0x110)]
    public CSChrSwordArtsModule* SwordArts;

    [FieldOffset(0x118)]
    [Source("constructor")]
    public CSChrGrassHitModule* GrassHit;

    [FieldOffset(0x120)]
    public CSChrWheelRotModule* WheelRot;

    [FieldOffset(0x128)]
    [Source("constructor")]
    public CSChrCliffWindModule* CliffWind;

    [FieldOffset(0x130)]
    [Source("constructor")]
    public CSChrNavimeshCostEffectModule* NavimeshCostEffect;

    [FieldOffset(0x138)]
    public CSChrHookshotModule* Hookshot;

    [FieldOffset(0x140)]
    [Source("constructor")]
    public CSChrWallEdgeLandingModule* WallEdgeLanding;

    [FieldOffset(0x148)]
    [Source("constructor")]
    public CSChrSkillModule* Skill;

    [FieldOffset(0x150)]
    [Source("constructor")]
    public CSChrPlayerResonanceModule* PlayerResonance;

    [FieldOffset(0x158)]
    [Source("constructor")]
    public CSChrJamaisVuModule* JamaisVu;

    [FieldOffset(0x160)]
    [Source("constructor")]
    public CSChrNecroBuddyModule* NecroBuddy;

    [FieldOffset(0x168)]
    [Source("constructor")]
    public CSChrRebornBuddyModule* RebornBuddy;

    [FieldOffset(0x170)]
    [Source("constructor")]
    public CSChrBirdMoveModule* BirdMove;

    [FieldOffset(0x178)]
    public CSChrThrowCounterModule* ThrowCounter;

    [FieldOffset(0x180)]
    [Source("constructor")]
    public CSChrMixcraftMagicModule* MixcraftMagic;

    [FieldOffset(0x188)]
    [Source("constructor")]
    public CSChrPostureControlModule* PostureControl;

    [FieldOffset(0x190)]
    public CSChrMajyuuModule* Majyuu;

    [FieldOffset(0x198)]
    public CSChrScratchedPartsModule* ScratchedParts;

    [FieldOffset(0x1A0)]
    [Source("constructor")]
    public CSChrFatalDamageDodgeModule* FatalDamageDodge;

    [FieldOffset(0x1A8)]
    [Source("constructor")]
    public CSChrAnalyzeCamModule* AnalyzeCam;

    [FieldOffset(0x1B0)]
    [Source("constructor")]
    public CSChrJointModule* Joint;

    [FieldOffset(0x1B8)]
    [Source("constructor")]
    public CSChrTransModule* Trans;

    [FieldOffset(0x1C0)]
    [Source("constructor")]
    public CSChrBonePileModule* BonePile;
}
