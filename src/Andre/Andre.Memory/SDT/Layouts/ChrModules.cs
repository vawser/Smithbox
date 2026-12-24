using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1FF8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::ChrIns+1FF8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct ChrModules
{
    [FieldOffset(0x0)]
    public SprjChrActionFlagModule* ActionFlag;

    [FieldOffset(0x8)]
    public SprjChrBehaviorScriptModule* BehaviorScript;

    [FieldOffset(0x10)]
    public SprjChrTimeActModule* TimeAct;

    [FieldOffset(0x18)]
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

    [FieldOffset(0x48)]
    public CSChrToughnessModule* Toughness;

    /// <summary>Points to a NS_SPRJ::SprjChrTalkModule</summary>
    [FieldOffset(0x50)]
    public nint Talk;

    [FieldOffset(0x58)]
    public SprjChrEventModule* Event;

    [FieldOffset(0x60)]
    public SprjChrMagicModule* Magic;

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

    [FieldOffset(0x90)]
    public SprjChrHitStopModule* HitStop;

    [FieldOffset(0x98)]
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

    /// <summary>Points to a NS_SPRJ::CSChrSwordArtsModule</summary>
    [FieldOffset(0xF8)]
    public nint SwordArts;

    [FieldOffset(0x100)]
    public CSChrWetModule* Wet;

    [FieldOffset(0x108)]
    public CSChrAutoHomingModule* AutoHoming;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    /// <summary>Points to a NS_SPRJ::CSChrSoundModule</summary>
    [FieldOffset(0x140)]
    public nint Sound;
}
