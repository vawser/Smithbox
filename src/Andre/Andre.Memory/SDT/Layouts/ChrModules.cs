using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrIns points to at 0x1FF8. It has no vtable, so the game doesn't tell its name. Table of the character's modules, 64 pointers. Null where the character has no such module.</summary>
[GameClass("NS_SPRJ::ChrIns+1FF8", Size = 0x200)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x200)]
public unsafe struct ChrModules
{
    /// <summary>What the animation and the last hit allow or ask for this frame.</summary>
    [FieldOffset(0x0)]
    [Source("A002F0 creates it")]
    public SprjChrActionFlagModule* ActionFlag;

    /// <summary>Answers the env and act commands of the behaviour script (HKS).</summary>
    [FieldOffset(0x8)]
    [Source("A002F0 creates it")]
    public SprjChrBehaviorScriptModule* BehaviorScript;

    /// <summary>Plays the time act events of the animations.</summary>
    [FieldOffset(0x10)]
    [Source("A002F0 creates it")]
    public SprjChrTimeActModule* TimeAct;

    /// <summary>HP, posture, deathblows left and where the character comes from in the map.</summary>
    [FieldOffset(0x18)]
    [Source("A002F0 creates it")]
    public SprjChrDataModule* Data;

    /// <summary>Build-up of status ailments.</summary>
    [FieldOffset(0x20)]
    [Source("A002F0 creates it")]
    public SprjChrResistModule* Resist;

    /// <summary>The Havok behaviour graph that animates the character.</summary>
    [FieldOffset(0x28)]
    [Source("A002F0 creates it")]
    public SprjChrBehaviorModule* Behavior;

    /// <summary>Keeps the behaviour graph the same as on another machine.</summary>
    [FieldOffset(0x30)]
    [Source("A002F0 creates it")]
    public SprjChrBehaviorSyncModule* BehaviorSync;

    /// <summary>
    /// AI state other modules ask about.<br/>
    /// Points to a NS_SPRJ::SprjChrAiModule<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("A002F0 creates it")]
    public nint Ai;

    /// <summary>Super armor against flinching.</summary>
    [FieldOffset(0x40)]
    [Source("A002F0 creates it")]
    public SprjChrSuperArmorModule* SuperArmor;

    /// <summary>Toughness (poise) of the attacks.</summary>
    [FieldOffset(0x48)]
    [Source("A002F0 creates it")]
    public CSChrToughnessModule* Toughness;

    /// <summary>Conversation state for the talk script and the behaviour script.</summary>
    [FieldOffset(0x50)]
    [Source("A002F0 creates it")]
    public SprjChrTalkModule* Talk;

    /// <summary>Animations asked for by event scripts.</summary>
    [FieldOffset(0x58)]
    [Source("A002F0 creates it")]
    public SprjChrEventModule* Event;

    /// <summary>The spell in use, which Sekiro's ninjutsu still go through.</summary>
    [FieldOffset(0x60)]
    [Source("A00110 creates it")]
    public SprjChrMagicModule* Magic;

    /// <summary>Position, collision capsule, gravity and ground contact.</summary>
    [FieldOffset(0x68)]
    [Source("A002F0 creates it")]
    public SprjChrPhysicsModule* Physics;

    /// <summary>Fall height and fall damage.</summary>
    [FieldOffset(0x70)]
    [Source("A00110 creates it; SprjPlayerFallModule on players (A34C90)")]
    public SprjChrFallModule* Fall;

    /// <summary>Climbing ladders.</summary>
    [FieldOffset(0x78)]
    [Source("A00110 creates it; SprjPlayerLadderModule on players (A34C90)")]
    public SprjChrLadderModule* Ladder;

    /// <summary>What the player's input or the AI asks the character to do.</summary>
    [FieldOffset(0x80)]
    [Source("A002F0 creates it")]
    public SprjChrActionRequestModule* ActionRequest;

    /// <summary>Deathblows, grabs and other paired animations.</summary>
    [FieldOffset(0x88)]
    [Source("A002F0 creates it")]
    public SprjChrThrowModule* Throw;

    /// <summary>The short freeze when a hit lands.</summary>
    [FieldOffset(0x90)]
    [Source("A00110 creates it; SprjPlayerHitStopModule on players (A34C90)")]
    public SprjChrHitStopModule* HitStop;

    /// <summary>Works out the hits the character takes and holds its running attacks.</summary>
    [FieldOffset(0x98)]
    [Source("A00110 creates it; players have SprjPlayerDamageModule (A34C90)")]
    public SprjChrDamageModule* Damage;

    /// <summary>Materials that decide hit and footstep sounds and effects.</summary>
    [FieldOffset(0xA0)]
    [Source("A00110 creates it; SprjPlayerMaterialModule on players (A34C90)")]
    public SprjChrMaterialModule* Material;

    /// <summary>Pushes the character back after a hit.</summary>
    [FieldOffset(0xA8)]
    [Source("A00110 creates it; SprjPlayerKnockBackModule on players (A34C90)")]
    public SprjChrKnockBackModule* KnockBack;

    /// <summary>Effects on the character's body.</summary>
    [FieldOffset(0xB0)]
    [Source("A00110 creates it; SprjPlayerSfxModule on players (A34C90)")]
    public SprjChrSfxModule* Sfx;

    /// <summary>Values the behaviour script and the animations set for the behaviour graph.</summary>
    [FieldOffset(0xB8)]
    [Source("A002F0 creates it")]
    public SprjChrBehaviorDataModule* BehaviorData;

    /// <summary>Stealth state.</summary>
    [FieldOffset(0xC0)]
    [Source("A002F0 creates it")]
    public FdpDataExModule* DataEx;

    /// <summary>Carrying a body to a ceremony, a leftover with its own debug menu.</summary>
    [FieldOffset(0xC8)]
    [Source("A002F0 creates it")]
    public FdpChrCeremonyModule* Ceremony;

    /// <summary>Changes material values of the model.</summary>
    [FieldOffset(0xD8)]
    [Source("A002F0 creates it")]
    public FdpChrModelParamModifierModule* ModelParamModifier;

    /// <summary>
    /// Noises of the character that enemies can hear.<br/>
    /// Points to a NS_SPRJ::FdpChrSeAiSoundModule<br/>
    /// </summary>
    [FieldOffset(0xE0)]
    [Source("A002F0 creates it")]
    public nint SeAiSound;

    /// <summary>Drips from the character's body.</summary>
    [FieldOffset(0xE8)]
    [Source("A002F0 creates it")]
    public CSChrDrippingModule* Dripping;

    /// <summary>Gauges that special effects fill.</summary>
    [FieldOffset(0xF0)]
    [Source("A002F0 creates it")]
    public SpEffectGauges* AccumulateFire;

    /// <summary>Cost of the combat art in use.</summary>
    [FieldOffset(0xF8)]
    [Source("A002F0 creates it")]
    public CSChrSwordArtsModule* SwordArts;

    /// <summary>Wetness of the character and its wet footprints.</summary>
    [FieldOffset(0x100)]
    [Source("A002F0 creates it")]
    public CSChrWetModule* Wet;

    /// <summary>Targets that attacks turn to without lock-on.</summary>
    [FieldOffset(0x108)]
    [Source("A002F0 creates it")]
    public CSChrAutoHomingModule* AutoHoming;

    /// <summary>Finds the edges of walkable ground near the player.</summary>
    [FieldOffset(0x120)]
    [Source("A34C90 creates it on the main player only")]
    public NtcChrHitWallModule* HitWall;

    /// <summary>Holding on to things: ledges, walls to hug, and water.</summary>
    [FieldOffset(0x128)]
    [Source("A34C90 creates it on the main player only")]
    public CSChrDockingModule* Docking;

    /// <summary>Path check of the grappling hook.</summary>
    [FieldOffset(0x130)]
    [Source("A34C90 creates it on players")]
    public CSWireActionModule* WireAction;

    /// <summary>Collision with the object the grappling hook is aimed at.</summary>
    [FieldOffset(0x138)]
    [Source("A34C90 creates it on the main player only")]
    public CSWireActionHitChangeModule* WireActionHitChange;

    /// <summary>Boss and battle music state of the character.</summary>
    [FieldOffset(0x140)]
    [Source("A002F0 creates it")]
    public CSChrSoundModule* Sound;
}
