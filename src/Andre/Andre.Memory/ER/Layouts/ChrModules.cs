using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x190. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+190", Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)] public CSChrDataModule* Data;
    [FieldOffset(0x8)] public CSChrActionFlagModule* ActionFlag;
    [FieldOffset(0x10)] public CSChrBehaviorScriptModule* BehaviorScript;
    [FieldOffset(0x18)] public CSChrTimeActModule* TimeAct;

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
    [FieldOffset(0x58)] public CSChrEventModule* Event;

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
    [FieldOffset(0xB8)] public CSChrVfxModule* Vfx;
    [FieldOffset(0xC0)] public CSChrBehaviorDataModule* BehaviorData;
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
}
