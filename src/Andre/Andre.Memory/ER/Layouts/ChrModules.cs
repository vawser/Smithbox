using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x190. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+190", Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)]
    public CSChrDataModule* Data;

    [FieldOffset(0x8)]
    public CSChrActionFlagModule* ActionFlag;

    [FieldOffset(0x10)]
    public CSChrBehaviorScriptModule* BehaviorScript;

    [FieldOffset(0x18)]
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

    [FieldOffset(0x58)]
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

    [FieldOffset(0xB8)]
    public CSChrVfxModule* Vfx;

    [FieldOffset(0xC0)]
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
}
