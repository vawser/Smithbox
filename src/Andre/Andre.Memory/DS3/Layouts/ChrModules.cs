using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1F90. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+1F90")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x118)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)]
    public SprjChrActionFlagModule* ActionFlag;

    [FieldOffset(0x8)]
    public SprjChrBehaviorScriptModule* BehaviorScript;

    [FieldOffset(0x10)]
    public SprjChrTimeActModule* TimeAct;

    [FieldOffset(0x18)]
    [Source("Smithbox's character traces")]
    public SprjChrDataModule* Data;

    /// <summary>Points to a NS_SPRJ::SprjChrResistModule</summary>
    [FieldOffset(0x20)]
    public nint Resist;

    [FieldOffset(0x28)]
    public SprjChrBehaviorModule* Behavior;

    /// <summary>Points to a NS_SPRJ::SprjChrBehaviorSyncModule</summary>
    [FieldOffset(0x30)]
    public nint BehaviorSync;

    /// <summary>Points to a NS_SPRJ::SprjChrAiModule</summary>
    [FieldOffset(0x38)]
    public nint Ai;

    [FieldOffset(0x40)]
    public SprjChrSuperArmorModule* SuperArmor;

    /// <summary>Points to a NS_SPRJ::CSChrToughnessModule</summary>
    [FieldOffset(0x48)]
    public nint Toughness;

    /// <summary>Points to a NS_SPRJ::SprjChrTalkModule</summary>
    [FieldOffset(0x50)]
    public nint Talk;

    [FieldOffset(0x58)]
    public SprjChrEventModule* Event;

    /// <summary>Points to a NS_SPRJ::SprjChrMagicModule</summary>
    [FieldOffset(0x60)]
    public nint Magic;

    [FieldOffset(0x68)]
    public SprjChrPhysicsModule* Physics;

    /// <summary>Points to a NS_SPRJ::SprjChrFallModule</summary>
    [FieldOffset(0x70)]
    public nint Fall;

    [FieldOffset(0x78)]
    public SprjChrLadderModule* Ladder;

    [FieldOffset(0x80)]
    public SprjChrActionRequestModule* ActionRequest;

    [FieldOffset(0x88)]
    public SprjChrThrowModule* Throw;

    /// <summary>Points to a NS_SPRJ::SprjChrHitStopModule</summary>
    [FieldOffset(0x90)]
    public nint HitStop;

    [FieldOffset(0x98)]
    [Source("constructor of the enemy variant")]
    public SprjChrDamageModule* Damage;

    [FieldOffset(0xA0)]
    public SprjChrMaterialModule* Material;

    [FieldOffset(0xA8)]
    public SprjChrKnockBackModule* KnockBack;

    [FieldOffset(0xB0)]
    public SprjChrSfxModule* Sfx;

    [FieldOffset(0xB8)]
    public SprjChrBehaviorDataModule* BehaviorData;

    /// <summary>Points to a NS_SPRJ::FdpDataExModule</summary>
    [FieldOffset(0xC0)]
    public nint DataEx;

    /// <summary>Points to a NS_SPRJ::FdpChrCeremonyModule</summary>
    [FieldOffset(0xC8)]
    public nint Ceremony;

    [FieldOffset(0xD8)]
    public FdpChrModelParamModifierModule* ModelParamModifier;

    /// <summary>Points to a NS_SPRJ::FdpChrSeAiSoundModule</summary>
    [FieldOffset(0xE0)]
    public nint SeAiSound;

    /// <summary>Points to a NS_SPRJ::CSChrDrippingModule</summary>
    [FieldOffset(0xE8)]
    public nint Dripping;

    [FieldOffset(0xF0)]
    public CSChrAccumulateFireModule* AccumulateFire;

    [FieldOffset(0xF8)]
    public CSChrFootEffectModule* FootEffect;

    /// <summary>Points to a NS_SPRJ::CSChrSwordArtsModule</summary>
    [FieldOffset(0x100)]
    public nint SwordArts;

    [FieldOffset(0x108)]
    public CSChrWetModule* Wet;

    [FieldOffset(0x110)]
    public CSChrAutoHomingModule* AutoHoming;
}
