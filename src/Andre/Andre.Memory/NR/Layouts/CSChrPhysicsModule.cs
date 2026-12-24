using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPhysicsModule. Position, collision capsule, gravity and ground contact of the character</summary>
[GameClass("CS::CSChrPhysicsModule", Vtable = 0x2C13720, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct CSChrPhysicsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Rotation of the character.</summary>
    [FieldOffset(0x50)]
    [Source("same use as in ER, function 462B10")]
    public Quaternion Rotation;

    /// <summary>Rotation used for the collision capsule, which stays upright unless Rotation may tilt it.</summary>
    [FieldOffset(0x60)]
    [Source("function 46C3F0 computes it from Rotation; the capsule's collision tests use it")]
    public Quaternion CapsuleRotation;

    /// <summary>Position of the character (at its feet), in physics world space.</summary>
    [FieldOffset(0x70)]
    [Source("same use as in ER, function 462B10")]
    public Vector4 Position;

    /// <summary>Position before the last move.</summary>
    [FieldOffset(0x80)]
    [Source("update 468B80 takes the height moved since the last update from it")]
    public Vector4 PreviousPosition;

    [FieldOffset(0x91)]
    public byte Unk_91;

    /// <summary>On the ground, or not subject to gravity. False means that the character is in the air.</summary>
    [FieldOffset(0x92)]
    [Source("update 469B20 sets it when gravity is off, else by ground contact")]
    public bool IsSupported;

    [FieldOffset(0x93)]
    [Source("state machine 201 着地しているか")]
    public byte IsGrounded;

    /// <summary>Havok capsule that moves through the world and collides with it.</summary>
    [FieldOffset(0x98)]
    [Source("created by 466AA0 with the size at 330 and 334")]
    public CsChrProxy* CharacterProxy;

    /// <summary>Second Havok capsule; it is used instead of the first for the ground contact when it exists.</summary>
    [FieldOffset(0xA0)]
    [Source("created by 466AA0 only when its size differs from the first one")]
    public CsChrProxy* SecondCharacterProxy;

    /// <summary>Receives the contacts of the character proxies.</summary>
    [FieldOffset(0xA8)]
    [Source("created by 463410 and given to both proxies")]
    public CSChrProxyListener* ProxyListener;

    /// <summary>
    /// Collision shape of the capsule.<br/>
    /// Points to a hknpCapsuleShape<br/>
    /// </summary>
    [FieldOffset(0xB0)]
    [Source("same use as in ER, function 462B10")]
    public nint CapsuleShape;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>
    /// Shape that is cast down to find the ground.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0xC0)]
    [Source("46CD80 builds it; 471360 casts it down for the ground")]
    public nint GroundTestShape;

    /// <summary>Havok collision filter of the character.</summary>
    [FieldOffset(0xC8)]
    [Source("466AA0 takes it from the setup, 468100 sets it; the ground test 471360 passes it while UsesSecondFilter is off")]
    public uint CollisionFilter;

    /// <summary>Havok collision filter used while UsesSecondFilter is set.</summary>
    [FieldOffset(0xCC)]
    [Source("466AA0 takes it from the setup, 468100 sets it; the ground test 471360 passes it instead of CollisionFilter while UsesSecondFilter is set")]
    public uint SecondCollisionFilter;

    /// <summary>The character is moved by the simple proxy move, without full collision.</summary>
    [FieldOffset(0xD0)]
    [Source("inferred: update 468B80 picks UpdateMode 3 instead of 2 while it is set")]
    public bool UsesSimpleMove;

    /// <summary>How far below the feet the character still sticks to the ground.</summary>
    [FieldOffset(0x114)]
    [Source("471360 accepts ground up to this far below; 468B80 sets it")]
    public float GroundSnapDistance;

    /// <summary>Replaces GroundSnapDistance for one update; -1 is off.</summary>
    [FieldOffset(0x118)]
    [Source("471360 uses it instead of GroundSnapDistance when it is 0 or more; time act event 0 sets 0.1")]
    public float GroundSnapOverride;

    /// <summary>Height correction that puts the feet on the ground.</summary>
    [FieldOffset(0x11C)]
    [Source("471360 computes it, 4703F0 adds it to the height")]
    public float GroundOffset;

    /// <summary>How far above the feet the ground test starts.</summary>
    [FieldOffset(0x120)]
    [Source("471360 starts its cast this far above the feet; the constructor sets 0.8")]
    public float GroundTestHeight;

    [FieldOffset(0x154)]
    public float Unk_154;

    /// <summary>Last position before the character left the ground; the fall height is measured from it.</summary>
    [FieldOffset(0x160)]
    [Source("getter 442070 (state machine 224 GetFallHeight) subtracts the current height from its height")]
    public Vector4 FallStartPosition;

    [FieldOffset(0x194)]
    public float Unk_194;

    /// <summary>The character hangs in the air without falling.</summary>
    [FieldOffset(0x1B0)]
    [Source("update 468B80 sets it when StuckInAirTime reaches its limit, and then stops the proxies' speed (463BF0)")]
    public bool IsStuckInAir;

    /// <summary>How long the character has hung in the air without falling.</summary>
    [FieldOffset(0x1B8)]
    [Source("update 468B80 adds time while the height changes less than 0.02 in the air")]
    public FD4TimeTemplate_float StuckInAirTime;

    /// <summary>How long the character has been in the air, in seconds.</summary>
    [FieldOffset(0x1C8)]
    [Source("update 469B20 adds the frame time in the air, else sets 0")]
    public float AirTime;

    /// <summary>Multiplier on the turning that comes from the animation.</summary>
    [FieldOffset(0x1CC)]
    [Source("inferred: 470980 scales the angle of the animation's rotation by it")]
    public float RootMotionTurnRate;

    /// <summary>How upright the capsule is held in this update, 0 to 1; -1 is off.</summary>
    [FieldOffset(0x1D0)]
    [Source("46C3F0 blends from Rotation to the upright rotation by it while it is 0 or more; reset to -1 each update")]
    public float CapsuleUprightRate;

    /// <summary>The first collision filter as the setup gave it.</summary>
    [FieldOffset(0x1D8)]
    [Source("466AA0 copies the setup's filter here and to CollisionFilter; the capsule casts 463C50 and 466860 use it")]
    public uint SetupCollisionFilter;

    /// <summary>The second collision filter as the setup gave it.</summary>
    [FieldOffset(0x1DC)]
    [Source("466AA0 copies the setup's second filter here and to SecondCollisionFilter; 467130 uses it while UsesSecondFilter is set")]
    public uint SetupSecondCollisionFilter;

    /// <summary>Multiplier on gravity for this update; below 1 the character counts as supported.</summary>
    [FieldOffset(0x1E0)]
    [Source("time act event 162 and others set it, 471360 reads it, 469F00 resets it to 1 after each update")]
    public float GravityRate;

    [FieldOffset(0x1E4)]
    public byte Unk_1E4;

    [FieldOffset(0x1E5)]
    [Source("state machine 248 本当に着地しているか")]
    public byte IsTrulyGrounded;

    /// <summary>The character doesn't fall.</summary>
    [FieldOffset(0x1E6)]
    [Source("update 468B80 sets it from the requests below, for flying, ladders, throws and riding")]
    public bool IsGravityDisabled;

    /// <summary>Gravity is off until it is allowed again.</summary>
    [FieldOffset(0x1E7)]
    [Source("function 3D6480 sets it for replays and afterimages, 3E2020 when a dead character has faded out; 468B80 reads it and never clears it")]
    public bool IsGravityDisabledBySystem;

    /// <summary>Gravity is off for this update.</summary>
    [FieldOffset(0x1E8)]
    [Source("update 468B80 reads it and clears it")]
    public bool IsGravityDisabledOnce;

    /// <summary>The animation or a throw turns gravity off.</summary>
    [FieldOffset(0x1E9)]
    [Source("time act event 0 type 27 and the throw code 494260 set it; 468B80 reads and clears it")]
    public bool IsGravityDisabledByAnim;

    /// <summary>The behaviour script turns gravity off.</summary>
    [FieldOffset(0x1EA)]
    [Source("behaviour script act 107 SetUnableToFall (3F5A99); 468B80 reads it")]
    public bool IsUnableToFall;

    [FieldOffset(0x1EB)]
    public byte Unk_1EB;

    [FieldOffset(0x1EC)]
    public byte Unk_1EC;

    /// <summary>A flying character is subject to gravity.</summary>
    [FieldOffset(0x1ED)]
    [Source("time act event 0 type 38 sets it (40DF2B); 468B80 then treats a flying character as a walking one")]
    public bool IsFlyingSuspended;

    /// <summary>The capsule stays upright whatever Rotation says.</summary>
    [FieldOffset(0x1EF)]
    [Source("46C3F0 keeps only the turn around the vertical axis while it is set; 468B80 sets it for characters that don't fly")]
    public bool IsCapsuleUpright;

    /// <summary>The character isn't moved in this update.</summary>
    [FieldOffset(0x1F1)]
    [Source("update 468B80 leaves UpdateMode at 1 while it is set; 469B20 clears it after the update")]
    public bool IsMoveSkipped;

    /// <summary>Asks for an update with the ground test only.</summary>
    [FieldOffset(0x1F4)]
    [Source("inferred: update 468B80 picks UpdateMode 5 while it is set and the character is on the ground; cleared after each update")]
    public bool IsGroundTestOnly;

    [FieldOffset(0x250)]
    public ulong Unk_250;

    [FieldOffset(0x2A0)]
    public Vector4 Unk_2A0;

    [FieldOffset(0x2B0)]
    public Vector4 Unk_2B0;

    [FieldOffset(0x2C0)]
    [Source("state machine 2012 壁に当たっているか")]
    public byte IsTouchingWall;

    /// <summary>Position the character was set up at.</summary>
    [FieldOffset(0x2D0)]
    [Source("466AA0 copies the setup here and to Position")]
    public Vector4 SetupPosition;

    /// <summary>Rotation the character was set up with, as angles in radians.</summary>
    [FieldOffset(0x2E0)]
    [Source("466AA0 builds Rotation from it, one turn around each axis")]
    public Vector4 SetupAngles;

    /// <summary>Height of the proxy before any scaling.</summary>
    [FieldOffset(0x2F0)]
    [Source("466AA0 copies it to ProxyHeight; 469F00 scales it for special effects")]
    public float SetupProxyHeight;

    /// <summary>Radius of the proxy before any scaling.</summary>
    [FieldOffset(0x2F4)]
    [Source("466AA0 copies it to ProxyRadius")]
    public float SetupProxyRadius;

    /// <summary>Collision filter of the proxy as the setup gave it.</summary>
    [FieldOffset(0x2F8)]
    [Source("466AA0 copies it to the filter behind ProxyRadius (348)")]
    public uint SetupProxyFilter;

    /// <summary>Height of the capsule before any scaling.</summary>
    [FieldOffset(0x300)]
    [Source("466AA0 copies it to CapsuleHeight; 469F00 scales it for special effects")]
    public float SetupCapsuleHeight;

    /// <summary>Radius of the capsule before any scaling.</summary>
    [FieldOffset(0x304)]
    [Source("466AA0 copies it to CapsuleRadius")]
    public float SetupCapsuleRadius;

    /// <summary>Collision filter of the capsule as the setup gave it.</summary>
    [FieldOffset(0x308)]
    [Source("466AA0 copies it to the filter behind CapsuleRadius (358)")]
    public uint SetupCapsuleFilter;

    /// <summary>Ordinary GroundSnapDistance of the character.</summary>
    [FieldOffset(0x324)]
    [Source("update 468B80 copies it to GroundSnapDistance unless SnapDistanceOverride is 0 or more; setup 0.3")]
    public float DefaultGroundSnapDistance;

    /// <summary>Steepest ground, in radians, on which the character can stand.</summary>
    [FieldOffset(0x328)]
    [Source("setup 468780 gives 50 degrees; update 468B80 hands it to the ground contact unless SlopeAngleOverride is 0 or more")]
    public float MaxSlopeAngle;

    /// <summary>Steepest slope, in radians, the Havok proxy climbs.</summary>
    [FieldOffset(0x32C)]
    [Source("setup 468780 gives 60 degrees; 466AA0 hands it to the Havok proxy (D967A0)")]
    public float ProxyMaxSlopeAngle;

    /// <summary>Number the setup gives to the Havok proxy; -1 is none.</summary>
    [FieldOffset(0x330)]
    [Source("inferred: setup 468780 gives -1 or 128; 466AA0 hands it to the proxy")]
    public int ShapeId;

    [FieldOffset(0x334)]
    public byte Unk_334;

    /// <summary>Height of CharacterProxy.</summary>
    [FieldOffset(0x340)]
    [Source("466AA0 creates CharacterProxy with it")]
    public float ProxyHeight;

    /// <summary>Radius of CharacterProxy.</summary>
    [FieldOffset(0x344)]
    [Source("466AA0 creates CharacterProxy with it")]
    public float ProxyRadius;

    /// <summary>Collision filter of CharacterProxy.</summary>
    [FieldOffset(0x348)]
    [Source("46C810 and 468100 set it; update 468B80 gives it to CharacterProxy")]
    public uint ProxyFilter;

    [FieldOffset(0x34C)]
    public byte Unk_34C;

    /// <summary>Height of the collision capsule.</summary>
    [FieldOffset(0x350)]
    [Source("same use as in ER, function 462B10")]
    public float CapsuleHeight;

    /// <summary>Radius of the collision capsule.</summary>
    [FieldOffset(0x354)]
    [Source("getter 466160; 46CD80 builds the capsule from it")]
    public float CapsuleRadius;

    /// <summary>Collision filter of SecondCharacterProxy.</summary>
    [FieldOffset(0x358)]
    [Source("46C810 and 468100 set it; update 468B80 gives it to SecondCharacterProxy")]
    public uint CapsuleFilter;

    /// <summary>The capsule's axis follows CapsuleRotation in the ground tests.</summary>
    [FieldOffset(0x35C)]
    [Source("inferred: the casts 467130 and 471360 turn the capsule by CapsuleRotation while it is set")]
    public bool IsCapsuleTilted;

    /// <summary>Scale the special effects currently give the capsule.</summary>
    [FieldOffset(0x360)]
    [Source("469F00 reads the special effects' size value (506640) and scales all four sizes by it when it changes")]
    public float CapsuleScale;

    [FieldOffset(0x370)]
    public ulong Unk_370;

    [FieldOffset(0x378)]
    public ulong Unk_378;

    [FieldOffset(0x380)]
    public ulong Unk_380;

    /// <summary>How the character moves in this update: 1 not at all, 2 with full collision, 3 with the simple proxy move, 4 and 5 with the ground test only, 6 in an AI jump.</summary>
    [FieldOffset(0x398)]
    [Source("update 469B20 picks the kind of movement by it")]
    public int UpdateMode;

    /// <summary>Havok step data with the length of the current step.</summary>
    [FieldOffset(0x3A0)]
    [Source("463410 creates it; update 468B80 writes the frame time at 8 and its inverse at C")]
    public nint StepInfo;

    [FieldOffset(0x3AC)]
    public float Unk_3AC;

    /// <summary>Replaces the ground snap distance for one update; -1 is off.</summary>
    [FieldOffset(0x3B0)]
    [Source("update 468B80 uses it instead of DefaultGroundSnapDistance when it is 0 or more; reset to -1 each update")]
    public float SnapDistanceOverride;

    /// <summary>Replaces MaxSlopeAngle for one update, in radians; -1 is off.</summary>
    [FieldOffset(0x3B4)]
    [Source("update 468B80 uses it instead of MaxSlopeAngle when it is 0 or more; reset to -1 each update")]
    public float SlopeAngleOverride;

    /// <summary>Havok capsule that moves the character during a throw.</summary>
    [FieldOffset(0x3D0)]
    [Source("467A10 takes it from CSPairAnimManager; 467130 moves the character with it in a throw")]
    public CsChrProxy* PairAnimProxy;

    [FieldOffset(0x3E0)]
    public Vector4 Unk_3E0;

    [FieldOffset(0x400)]
    public CSChrPhysicsVelocityChange ChrPhysicsVelocityChange;

    /// <summary>The character has the capsule of the beast it turned into.</summary>
    [FieldOffset(0x4E6)]
    [Source("469F00 copies the beast module's flag into it and swaps the capsule sizes when it changes (457DC0 gives the beast)")]
    public bool UsesBeastCapsule;

    [FieldOffset(0x4E7)]
    public byte Unk_4E7;

    [FieldOffset(0x4EC)]
    public float Unk_4EC;

    /// <summary>The second collision filters are in use.</summary>
    [FieldOffset(0x4F1)]
    [Source("469D90 sets it while the proxies report it or one of the two timers below runs; every cast then takes the second filter")]
    public bool UsesSecondFilter;

    /// <summary>Time in seconds the second filter stays on; negative is off.</summary>
    [FieldOffset(0x4F4)]
    [Source("469D90 counts it down and sets UsesSecondFilter while it is 0 or more")]
    public float SecondFilterTimer;

    /// <summary>Second timer that keeps the second filter on; negative is off.</summary>
    [FieldOffset(0x4F8)]
    [Source("469D90 counts it down and sets UsesSecondFilter while it is 0 or more")]
    public float SecondFilterTimer2;

    [FieldOffset(0x4FC)]
    public byte Unk_4FC;

    [FieldOffset(0x500)]
    public uint Unk_500;

    /// <summary>Time in seconds left after an AI jump started; -1 is none.</summary>
    [FieldOffset(0x504)]
    [Source("inferred: function 280930 (from the AI module) sets 0.3; 468B80 counts it down to -1")]
    public float AiJumpTimer;

    [FieldOffset(0x508)]
    public byte Unk_508;

    [FieldOffset(0x50A)]
    public byte Unk_50A;

    [FieldOffset(0x50B)]
    public byte Unk_50B;

    [FieldOffset(0x50C)]
    public ulong Unk_50C;

    [FieldOffset(0x518)]
    public ulong Unk_518;

    [FieldOffset(0x520)]
    public byte Unk_520;

    [FieldOffset(0x521)]
    public byte Unk_521;

    [FieldOffset(0x522)]
    public byte Unk_522;

    [FieldOffset(0x525)]
    public byte Unk_525;
}
