using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x1B8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+1B8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C8)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)] public CSChrDataModule* Data;
    [FieldOffset(0x8)] public CSChrActionFlagModule* ActionFlag;
    [FieldOffset(0x10)] public CSChrBehaviorScriptModule* BehaviorScript;
    [FieldOffset(0x18)] public ulong Unk_18;

    /// <summary>Points to a CS::CSChrResistModule</summary>
    [FieldOffset(0x20)] public nint Resist;
    [FieldOffset(0x28)] public CSChrBehaviorModule* Behavior;

    /// <summary>Points to a CS::CSChrBehaviorSyncModule</summary>
    [FieldOffset(0x30)] public nint BehaviorSync;

    /// <summary>Points to a CS::CSChrAiModule</summary>
    [FieldOffset(0x38)] public nint Ai;
    [FieldOffset(0x40)] [Source("constructor")] public CSChrSuperArmorModule* SuperArmor;
    [FieldOffset(0x48)] [Source("constructor")] public CSChrToughnessModule* Toughness;
    [FieldOffset(0x50)] public CSChrTalkModule* Talk;
    [FieldOffset(0x58)] public ChrModules_58* Unk_58;

    /// <summary>Points to a CS::CSChrMagicModule</summary>
    [FieldOffset(0x60)] [Source("constructor")] public nint Magic;
    [FieldOffset(0x68)] public CSChrPhysicsModule* Physics;
    [FieldOffset(0x70)] public CSChrFallModule* Fall;
    [FieldOffset(0x78)] [Source("constructor")] public CSChrLadderModule* Ladder;
    [FieldOffset(0x80)] public CSChrActionRequestModule* ActionRequest;
    [FieldOffset(0x88)] [Source("constructor")] public CSChrThrowModule* Throw;

    /// <summary>Points to a CS::CSChrHitStopModule</summary>
    [FieldOffset(0x90)] public nint HitStop;
    [FieldOffset(0x98)] [Source("constructor")] public CSChrDamageModule* Damage;
    [FieldOffset(0xA0)] [Source("constructor")] public CSChrMaterialModule* Material;
    [FieldOffset(0xA8)] [Source("constructor")] public CSChrKnockBackModule* KnockBack;

    /// <summary>Points to a CS::CSChrSfxModule</summary>
    [FieldOffset(0xB0)] public nint Sfx;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xD0)] public CSChrModelParamModifierModule* ModelParamModifier;

    /// <summary>Points to a CS::CSChrDrippingModule</summary>
    [FieldOffset(0xD8)] public nint Dripping;
    [FieldOffset(0xE8)] public CSChrRideModule* Ride;
    [FieldOffset(0xF0)] public CSChrBoneMoveModule* BoneMove;

    /// <summary>Points to a CS::CSChrWetModule</summary>
    [FieldOffset(0xF8)] public nint Wet;
    [FieldOffset(0x100)] public CSChrAutoHomingModule* AutoHoming;
    [FieldOffset(0x108)] public CSChrAboveShadowTestModule* AboveShadowTest;

    /// <summary>Points to a CS::CSChrSwordArtsModule</summary>
    [FieldOffset(0x110)] public nint SwordArts;
    [FieldOffset(0x118)] [Source("constructor")] public CSChrGrassHitModule* GrassHit;
    [FieldOffset(0x120)] public CSChrWheelRotModule* WheelRot;
    [FieldOffset(0x128)] [Source("constructor")] public CSChrCliffWindModule* CliffWind;
    [FieldOffset(0x130)] [Source("constructor")] public CSChrNavimeshCostEffectModule* NavimeshCostEffect;
    [FieldOffset(0x138)] public CSChrHookshotModule* Hookshot;

    /// <summary>Points to a CS::CSChrWallEdgeLandingModule</summary>
    [FieldOffset(0x140)] [Source("constructor")] public nint WallEdgeLanding;

    /// <summary>Points to a CS::CSChrSkillModule</summary>
    [FieldOffset(0x148)] [Source("constructor")] public nint Skill;

    /// <summary>Points to a CS::CSChrPlayerResonanceModule</summary>
    [FieldOffset(0x150)] [Source("constructor")] public nint PlayerResonance;
    [FieldOffset(0x158)] [Source("constructor")] public CSChrJamaisVuModule* JamaisVu;

    /// <summary>Points to a CS::CSChrNecroBuddyModule</summary>
    [FieldOffset(0x160)] [Source("constructor")] public nint NecroBuddy;

    /// <summary>Points to a CS::CSChrRebornBuddyModule</summary>
    [FieldOffset(0x168)] [Source("constructor")] public nint RebornBuddy;

    /// <summary>Points to a CS::CSChrBirdMoveModule</summary>
    [FieldOffset(0x170)] [Source("constructor")] public nint BirdMove;

    /// <summary>Points to a CS::CSChrThrowCounterModule</summary>
    [FieldOffset(0x178)] public nint ThrowCounter;
    [FieldOffset(0x180)] [Source("constructor")] public CSChrMixcraftMagicModule* MixcraftMagic;
    [FieldOffset(0x188)] [Source("constructor")] public CSChrPostureControlModule* PostureControl;
    [FieldOffset(0x190)] public CSChrMajyuuModule* Majyuu;
    [FieldOffset(0x198)] public CSChrScratchedPartsModule* ScratchedParts;

    /// <summary>Points to a CS::CSChrFatalDamageDodgeModule</summary>
    [FieldOffset(0x1A0)] [Source("constructor")] public nint FatalDamageDodge;
    [FieldOffset(0x1A8)] [Source("constructor")] public CSChrAnalyzeCamModule* AnalyzeCam;
    [FieldOffset(0x1B0)] [Source("constructor")] public CSChrJointModule* Joint;

    /// <summary>Points to a CS::CSChrTransModule</summary>
    [FieldOffset(0x1B8)] [Source("constructor")] public nint Trans;

    /// <summary>Points to a CS::CSChrBonePileModule</summary>
    [FieldOffset(0x1C0)] [Source("constructor")] public nint BonePile;
}
