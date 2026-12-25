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

    /// <summary>The character, as the map touch test keeps it.</summary>
    [FieldOffset(0x10)]
    [Source("460DB0 stores the character here as the first member of the map touch test (10 to 48)")]
    public ChrIns* TouchOwner;

    /// <summary>Physics module, as the map touch test keeps it.</summary>
    [FieldOffset(0x18)]
    [Source("461210 asks it for position and rotation of the touch cast (466470, 466480)")]
    public CSChrPhysicsModule* TouchPhysicsModule;

    /// <summary>Data module, as the map touch test keeps it.</summary>
    [FieldOffset(0x20)]
    [Source("4619F0 asks it whether the character can't die (4271B0) before a deadly region counts")]
    public CSChrDataModule* TouchDataModule;

    /// <summary>
    /// Shape that finds the invisible map regions the character touches.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("4615C0 builds it, a little wider than the capsule; 461210 casts it through the world")]
    public nint TouchShape;

    /// <summary>First node of the list of touched map regions; each node holds the region and the next node.</summary>
    [FieldOffset(0x30)]
    [Source("list of 16-byte nodes: 461210 adds one for each region found, 461150 applies them and frees the list")]
    public nint FirstTouchedRegion;

    /// <summary>Last node of the list of touched map regions.</summary>
    [FieldOffset(0x38)]
    [Source("461210 hangs the new node behind it")]
    public nint LastTouchedRegion;

    /// <summary>Havok collision filter of the map touch test.</summary>
    [FieldOffset(0x40)]
    [Source("461210 gives it to the cast as filter; 460DB0 sets 72h")]
    public uint TouchCollisionFilter;

    /// <summary>The touch test runs again because the character moved.</summary>
    [FieldOffset(0x45)]
    [Source("461210 casts only while it is set, then clears it; 469B20 sets it (461200) after a move")]
    public bool IsTouchTestRequested;

    /// <summary>Debug: draw the touch test's shape.</summary>
    [FieldOffset(0x47)]
    [Source("460EE0 draws TouchShape only while it is set")]
    public bool DrawsTouchShape;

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

    /// <summary>The character was moved directly, so the Havok proxies must follow.</summary>
    [FieldOffset(0x91)]
    [Source("463700 moves both proxies to Position only while it is set and clears it; 468060 sets it with a new position")]
    public bool IsProxyPositionDirty;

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

    /// <summary>
    /// Shape that is cast up to find how far the character may be lifted before it moves.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("46CD80 builds it; 46CA40 casts it up by GroundSnapDistance to find how far the capsule may be lifted")]
    public nint StepUpTestShape;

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

    /// <summary>Movement of this update before it is turned by the character's rotation.</summary>
    [FieldOffset(0xE0)]
    [Source("update 468B80 copies it from its argument; 46F8B0 turns it into the wanted speed")]
    public Vector4 MoveTranslation;

    /// <summary>Turn of this update.</summary>
    [FieldOffset(0xF0)]
    [Source("update 468B80 copies it from its argument; 470980 adds it to Rotation")]
    public Quaternion MoveRotation;

    /// <summary>How far in metres the proxies were lifted before the move of this update, so that the character climbs steps.</summary>
    [FieldOffset(0x110)]
    [Source("46E500 adds it to the height of the proxies: GroundSnapDistance, shortened by 46CA40; 469F00 clears it")]
    public float AppliedStepUp;

    /// <summary>How far below the feet the character still sticks to the ground, and how far it is lifted to climb steps.</summary>
    [FieldOffset(0x114)]
    [Source("471360 accepts ground up to this far below; 46E500 lifts the proxies by it before the move; 468B80 sets it")]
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

    /// <summary>Speed of the character in metres per second, without the movement of a throw partner.</summary>
    [FieldOffset(0x130)]
    [Source("46F8B0 stores the speed it computed before the throw partner's movement is added; 463BF0 clears it")]
    public Vector4 OwnVelocity;

    /// <summary>Speed in metres per second the character is to be moved with, before fall prevention changes it.</summary>
    [FieldOffset(0x140)]
    [Source("46F8B0 stores the final speed here, then fall prevention (46AC70) may cut it before the proxies get it; 463BF0 clears it")]
    public Vector4 Velocity;

    /// <summary>The character changed its position in the last update.</summary>
    [FieldOffset(0x150)]
    [Source("46F8B0 compares Position with PreviousPosition")]
    public bool HasMoved;

    /// <summary>How far the capsule of a flying character is tilted at the moment, in radians. It follows the tilt of Rotation with a delay.</summary>
    [FieldOffset(0x154)]
    [Source("470980 moves it towards the tilt of Rotation, at most CapsuleTiltSpeed per second, for flying characters; 46C3F0 turns the capsule by it with half-angle sine and cosine")]
    public float CapsuleTiltAngle;

    /// <summary>Fastest change of CapsuleTiltAngle in degrees per second.</summary>
    [FieldOffset(0x158)]
    [Source("470980 turns it from degrees into radians, multiplies it with the frame time and changes CapsuleTiltAngle by that at most; the constructor sets 50")]
    public float CapsuleTiltSpeed;

    /// <summary>Last position before the character left the ground; the fall height is measured from it.</summary>
    [FieldOffset(0x160)]
    [Source("getter 442070 (state machine 224 GetFallHeight) subtracts the current height from its height")]
    public Vector4 FallStartPosition;

    /// <summary>Speed in metres per second added to the character's own for one update.</summary>
    [FieldOffset(0x170)]
    [Source("46F8B0 adds it to the wanted speed; 469B20 clears it after each update")]
    public Vector4 ExtraVelocity;

    /// <summary>Turning speed in radians per second added for one update.</summary>
    [FieldOffset(0x180)]
    [Source("470980 turns the character by its Y times the frame time; 469B20 clears it after each update")]
    public Vector4 ExtraTurnVelocity;

    /// <summary>Movement in metres of the object under the character in this update; the character is moved along.</summary>
    [FieldOffset(0x190)]
    [Source("3E0670 works out the movement of the object under the character (463780) and stores it, else zero; 46E500 and 46E200 add it to Position and FallStartPosition")]
    public Vector4 GroundMove;

    /// <summary>Turn in radians of the object under the character in this update; only Y, the turn around the vertical axis, is used.</summary>
    [FieldOffset(0x1A0)]
    [Source("3E0670 stores it beside GroundMove; 470980 adds its Y to ExtraTurnVelocity times the frame time and turns the character by the sum")]
    public Vector4 GroundTurn;

    /// <summary>The character hangs in the air without falling.</summary>
    [FieldOffset(0x1B0)]
    [Source("update 468B80 sets it when StuckInAirTime reaches its limit, and then stops the proxies' speed (463BF0)")]
    public bool IsStuckInAir;

    /// <summary>The next update may count the time the character hangs in the air.</summary>
    [FieldOffset(0x1B1)]
    [Source("468B80 counts StuckInAirTime only while it is set, then clears it")]
    public bool IsStuckTestAllowed;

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

    /// <summary>Share of the proxy's movement that is taken over in this update.</summary>
    [FieldOffset(0x1D4)]
    [Source("4707B0 scales the way from Position to the proxy's result by it; 469B20 resets it to 1")]
    public float MoveCorrectionRate;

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

    /// <summary>The character is in the air, so ground must be closer to count.</summary>
    [FieldOffset(0x1E4)]
    [Source("468B80 sets it when the character isn't supported, under the simple move only after 1 second of AirTime; 471360 then leaves the capsule radius out of the reach of the ground test")]
    public bool IsAirborne;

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

    /// <summary>Ground counts only within the snap distance, not a capsule radius further, and no height step is smoothed.</summary>
    [FieldOffset(0x1EB)]
    [Source("471360 leaves the capsule radius out of the reach of the ground test while it is set and clears it when ground is found; 468B80 sets it while gravity is off, 469B20 in UpdateMode 7; 46EFA0 clears it when the character stands still on solid ground")]
    public bool IsGroundReachReduced;

    /// <summary>The next ground test belongs to an AI jump.</summary>
    [FieldOffset(0x1EC)]
    [Source("46A260 sets it in UpdateMode 6; 471360 then accepts ground one capsule radius away and clears it")]
    public bool IsAiJumpGroundTest;

    /// <summary>A flying character is subject to gravity.</summary>
    [FieldOffset(0x1ED)]
    [Source("time act event 0 type 38 sets it (40DF2B); 468B80 then treats a flying character as a walking one")]
    public bool IsFlyingSuspended;

    /// <summary>The character doesn't slide down slopes in this update.</summary>
    [FieldOffset(0x1EE)]
    [Source("461650 sets it for a touched map region; 46F8B0 then leaves out sliding; 469B20 clears it after each update")]
    public bool IsSlideDisabledOnce;

    /// <summary>The capsule stays upright whatever Rotation says.</summary>
    [FieldOffset(0x1EF)]
    [Source("46C3F0 keeps only the turn around the vertical axis while it is set; 468B80 sets it for characters that don't fly")]
    public bool IsCapsuleUpright;

    /// <summary>The movement stays level although Rotation is tilted.</summary>
    [FieldOffset(0x1F0)]
    [Source("46C290 takes only the turn around the vertical axis for the movement while it is set, otherwise the whole Rotation")]
    public bool IsMoveUpright;

    /// <summary>The character isn't moved in this update.</summary>
    [FieldOffset(0x1F1)]
    [Source("update 468B80 leaves UpdateMode at 1 while it is set; 469B20 clears it after the update")]
    public bool IsMoveSkipped;

    /// <summary>The next update runs in full although the character doesn't move.</summary>
    [FieldOffset(0x1F2)]
    [Source("468060 sets it with a new position; 46EFA0 then doesn't skip the update of a character that stands still")]
    public bool IsMoveForced;

    /// <summary>The first update after the setup uses the full collision.</summary>
    [FieldOffset(0x1F3)]
    [Source("463410 sets it; 468B80 keeps the simple move off until one full update (UpdateMode 2) has cleared it")]
    public bool NeedsFullMove;

    /// <summary>Asks for an update with the ground test only.</summary>
    [FieldOffset(0x1F4)]
    [Source("inferred: update 468B80 picks UpdateMode 5 while it is set and the character is on the ground; cleared after each update")]
    public bool IsGroundTestOnly;

    /// <summary>UpdateMode 5 does nothing to the ground contact.</summary>
    [FieldOffset(0x1F5)]
    [Source("469B20 leaves out the ground test of UpdateMode 5 while it is set")]
    public bool IsGroundTestSkipped;

    /// <summary>Asks for an update without movement, with the ground test only.</summary>
    [FieldOffset(0x1F6)]
    [Source("39D540 sets it (468010); 468B80 then picks UpdateMode 4; 469F00 clears it")]
    public bool IsStopRequested;

    /// <summary>Transform of the object the character stands on.</summary>
    [FieldOffset(0x200)]
    [Source("47CC90 fills it from the Havok body the character stands on (DA6F30)")]
    public Matrix4x4 GroundTransform;

    /// <summary>Direction the ground under the character faces.</summary>
    [FieldOffset(0x240)]
    [Source("47CB40 stores the unit normal of the ground test; getter 47CA30; the debug draw 4640B0 shows it from the feet")]
    public Vector4 GroundNormal;

    /// <summary>Handle of the map object or map piece the character stands on; -1 is none.</summary>
    [FieldOffset(0x250)]
    [Source("47CC90 copies it from offset 8 of the game object behind the ground's Havok body; 3DFE00 hands it on with the material")]
    public ulong GroundInsHandle;

    /// <summary>Which body of the physics object the character stands on.</summary>
    [FieldOffset(0x258)]
    [Source("47CC90 stores the index of the hit body inside its physics object; -1 without one")]
    public int GroundBodyIndex;

    /// <summary>Havok shape key of the triangle the character stands on.</summary>
    [FieldOffset(0x25C)]
    [Source("47CC90 stores the shape key of the ground hit and looks the material up with it")]
    public uint GroundShapeKey;

    /// <summary>HitMtrlParam ID of the ground.</summary>
    [FieldOffset(0x260)]
    [Source("3DFE00 reads HitMtrlParam with it (getter 47CA20)")]
    public int GroundHitMtrlId;

    /// <summary>The ground's material keeps the character from sliding.</summary>
    [FieldOffset(0x264)]
    [Source("47CC90 sets it for material IDs 100 to 199; 47D6C0 then never slides")]
    public bool IsNoSlideMaterial;

    /// <summary>The character slides on this ground whatever its slope.</summary>
    [FieldOffset(0x265)]
    [Source("47CC90 sets it for material IDs 400 to 599; 47D6C0 then slides at any angle")]
    public bool IsAlwaysSlideMaterial;

    /// <summary>Speed the character slides down the slope with; it fades to 0 after the slide ends.</summary>
    [FieldOffset(0x270)]
    [Source("46F8B0 adds it to the movement after 47D2E0 updated it; 47D2E0 lets it fade out when IsSliding is off; 47D270 clears it when the character stands still; a rider takes the mount's")]
    public Vector4 SlideVelocity;

    /// <summary>Points to GroundTransform, the start of the ground contact data.</summary>
    [FieldOffset(0x280)]
    [Source("47D21E stores the address of offset 200")]
    public nint GroundContact;

    /// <summary>Slope in radians above which the character slides.</summary>
    [FieldOffset(0x288)]
    [Source("47D6C0 compares the cosine with the ground normal; 47D2C0 sets it from MaxSlopeAngle")]
    public float SlideAngle;

    /// <summary>The character slides down the slope it stands on.</summary>
    [FieldOffset(0x28C)]
    [Source("47D6C0 sets it for a slope above SlideAngle or an always sliding material (getter 47D2A0)")]
    public bool IsSliding;

    /// <summary>Slopes can make the character slide; if false only the material does.</summary>
    [FieldOffset(0x28D)]
    [Source("47D6C0 compares SlideAngle only while it is set")]
    public bool IsSlideAngleChecked;

    /// <summary>Slope of the ground in degrees.</summary>
    [FieldOffset(0x290)]
    [Source("47D6C0 computes the arc cosine of the ground normal's height, turned into degrees")]
    public float GroundSlope;

    /// <summary>Sliding is possible at all.</summary>
    [FieldOffset(0x294)]
    [Source("47D6C0 tests for sliding only while it is set; 469F00 sets it to the opposite of UsesLongGroundTest")]
    public bool IsSlideTestEnabled;

    /// <summary>Direction the touched wall faces.</summary>
    [FieldOffset(0x2A0)]
    [Source("47CF40 takes it from a proxy contact; the debug draw 4640B0 shows it from WallPosition")]
    public Vector4 WallNormal;

    /// <summary>Point where the character touches the wall.</summary>
    [FieldOffset(0x2B0)]
    [Source("47CF40 takes it from a proxy contact; 47CF00 moves it when the world's origin moves")]
    public Vector4 WallPosition;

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

    /// <summary>IsProxyTilted as the setup gave it.</summary>
    [FieldOffset(0x2FC)]
    [Source("466AA0 copies it to IsProxyTilted")]
    public bool IsSetupProxyTilted;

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

    /// <summary>IsCapsuleTilted as the setup gave it.</summary>
    [FieldOffset(0x30C)]
    [Source("466AA0 copies it to IsCapsuleTilted")]
    public bool IsSetupCapsuleTilted;

    /// <summary>Mass of the Havok proxy.</summary>
    [FieldOffset(0x310)]
    [Source("D967A0 hands it to the Havok proxy as character mass; setup 468780 gives 60")]
    public float ProxyMass;

    /// <summary>Static friction of the Havok proxy.</summary>
    [FieldOffset(0x314)]
    [Source("D967A0 hands it to the Havok proxy as static friction")]
    public float ProxyStaticFriction;

    /// <summary>Dynamic friction of the Havok proxy.</summary>
    [FieldOffset(0x318)]
    [Source("D967A0 hands it to the Havok proxy as dynamic friction; setup 468780 gives 1")]
    public float ProxyDynamicFriction;

    /// <summary>Collision filter in the setup data.</summary>
    [FieldOffset(0x31C)]
    [Source("466AA0 copies it to CollisionFilter and SetupCollisionFilter")]
    public uint DefaultCollisionFilter;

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

    /// <summary>Most contacts with other bodies the character's Havok proxy collects; -1 keeps the default.</summary>
    [FieldOffset(0x330)]
    [Source("setup 468780 gives -1 or 128; the proxy setup D954A0 has D94F00 store it as limit of both hit collectors and reserve room for that many hits")]
    public int MaxHitCount;

    /// <summary>
    /// Switches of the physics setup.<br/>
    /// Bit 1: IsUprightByDefault. The capsule stays upright even while the character flies (466AA0 copies it to IsCapsuleUpright; 468B80 does so for a flying character and always sets IsCapsuleUpright for others)<br/>
    /// Bit 2: IsMoveUprightByDefault. Start value of IsMoveUpright (466AA0 copies it to IsMoveUpright)<br/>
    /// Bit 3: IsSimpleMoveForced. The character is always moved by the simple proxy move (468B80 always asks for the simple move while it is set)<br/>
    /// Bit 4: HasCapsuleShape. The character has a capsule shape of its own (466AA0 and 46C810 build CapsuleShape while it is set, else only for the player's beast form or one kind of character; 46EFA0 then never skips an update)<br/>
    /// </summary>
    [FieldOffset(0x334)]
    [Source("466AA0 and update 468B80 test its bits")]
    public byte SetupFlags;
    public readonly bool IsUprightByDefault => (SetupFlags >> 1 & 1) != 0;
    public readonly bool IsMoveUprightByDefault => (SetupFlags >> 2 & 1) != 0;
    public readonly bool IsSimpleMoveForced => (SetupFlags >> 3 & 1) != 0;
    public readonly bool HasCapsuleShape => (SetupFlags >> 4 & 1) != 0;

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

    /// <summary>CharacterProxy tilts with the character.</summary>
    [FieldOffset(0x34C)]
    [Source("466AA0 hands it to CharacterProxy; 467DE0 turns proxies through 46F300 while it or IsCapsuleTilted is set")]
    public bool IsProxyTilted;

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

    /// <summary>Fall prevention found a ledge near the character in this update.</summary>
    [FieldOffset(0x364)]
    [Source("46F8B0 stores the answer of the ledge test 46AC70, which is true when its cast hits a ledge body (filter 7Fh), whether or not the speed changes")]
    public bool IsLedgeInReach;

    /// <summary>Angle in radians, with sign, between the movement and the direction of the ledge fall prevention found.</summary>
    [FieldOffset(0x368)]
    [Source("46AC70 works it out with cross product, dot product and arc tangent and keeps the smallest one of all ledges; 46F8B0 stores it, 0 without a ledge")]
    public float LedgeAngle;

    /// <summary>Allocator of the LedgeProbe list.</summary>
    [FieldOffset(0x370)]
    [Source("DLVector: allocator at the start, 463320 frees the buffer with it")]
    public nint LedgeProbeAllocator;

    /// <summary>First entry of the ledges fall prevention found in this update.</summary>
    [FieldOffset(0x378)]
    [Source("DLVector of 32-byte entries, a point and a direction, that 46AC70 fills and 4640B0 draws as arrows; 46F8B0 empties it")]
    public nint LedgeProbeBegin;

    /// <summary>Address after the last used LedgeProbe entry.</summary>
    [FieldOffset(0x380)]
    [Source("DLVector: end of the used entries")]
    public nint LedgeProbeEnd;

    /// <summary>Address after the last LedgeProbe entry there is room for.</summary>
    [FieldOffset(0x388)]
    [Source("DLVector: end of the buffer")]
    public nint LedgeProbeCapacityEnd;

    /// <summary>Distance in metres fall prevention keeps to the ledge.</summary>
    [FieldOffset(0x394)]
    [Source("46AC70 compares the way to the ledge with it and takes it off; 466AA0 gives 0.35 instead of 0.15 to big characters")]
    public float LedgeKeepDistance;

    /// <summary>How the character moves in this update: 1 not at all, 2 with full collision, 3 with the simple proxy move, 4 and 5 with the ground test only, 6 in an AI jump.</summary>
    [FieldOffset(0x398)]
    [Source("update 469B20 picks the kind of movement by it")]
    public int UpdateMode;

    /// <summary>Havok step data with the length of the current step.</summary>
    [FieldOffset(0x3A0)]
    [Source("463410 creates it; update 468B80 writes the frame time at 8 and its inverse at C")]
    public nint StepInfo;

    /// <summary>Highest speed in metres per second along each horizontal axis in the air, set by the current animation; -1 is the default, 6 for ordinary falls.</summary>
    [FieldOffset(0x3A8)]
    [Source("46DB70 gives it out as limit for the speed along X and Z in the air (46D850, 46F8B0) when it is 0 or more; time act event 907 stores it through 467FE0; 469F00 resets it to -1 before each update")]
    public float AirSpeedLimit;

    /// <summary>Distance in metres within which the character touches breakable objects.</summary>
    [FieldOffset(0x3AC)]
    [Source("4698F0 collects breakable objects this close to the capsule with a Havok closest points test; the constructor sets 0.05")]
    public float BreakableTestDistance;

    /// <summary>Replaces the ground snap distance for one update; -1 is off.</summary>
    [FieldOffset(0x3B0)]
    [Source("update 468B80 uses it instead of DefaultGroundSnapDistance when it is 0 or more; reset to -1 each update")]
    public float SnapDistanceOverride;

    /// <summary>Replaces MaxSlopeAngle for one update, in radians; -1 is off.</summary>
    [FieldOffset(0x3B4)]
    [Source("update 468B80 uses it instead of MaxSlopeAngle when it is 0 or more; reset to -1 each update")]
    public float SlopeAngleOverride;

    /// <summary>Movement of this update in world directions.</summary>
    [FieldOffset(0x3C0)]
    [Source("46F8B0 stores MoveTranslation turned by the character's rotation")]
    public Vector4 MoveInWorld;

    /// <summary>Havok capsule that moves the character during a throw.</summary>
    [FieldOffset(0x3D0)]
    [Source("467A10 takes it from CSPairAnimManager; 467130 moves the character with it in a throw")]
    public CsChrProxy* PairAnimProxy;

    /// <summary>Ground normal used to place the characters of a throw.</summary>
    [FieldOffset(0x3E0)]
    [Source("467A10 copies GroundNormal into it when a throw starts, 463C50 stores the ground it finds for the throw; getter 465BC0")]
    public Vector4 PairAnimGroundNormal;

    /// <summary>Speed in metres per second added in the air.</summary>
    [FieldOffset(0x3F0)]
    [Source("inferred: 46F8B0 adds it to the proxies' speed while IsAirborne is set; only the constructor writes it")]
    public Vector4 AirVelocity;

    /// <summary>Speed changes in the air, such as fall control.</summary>
    [FieldOffset(0x400)]
    [Source("constructor 462B10 builds it in place with the character")]
    public CSChrPhysicsVelocityChange VelocityChange;

    /// <summary>The character has the capsule of the beast it turned into.</summary>
    [FieldOffset(0x4E6)]
    [Source("469F00 copies the beast module's flag into it and swaps the capsule sizes when it changes (457DC0 gives the beast)")]
    public bool UsesBeastCapsule;

    /// <summary>Large steps in the ground height are smoothed for the model.</summary>
    [FieldOffset(0x4E7)]
    [Source("471360 and 4707B0 ease the model's height after a step only while it is set")]
    public bool IsHeightStepEased;

    /// <summary>Time in seconds the model takes to follow a step.</summary>
    [FieldOffset(0x4E8)]
    [Source("4707B0 hands it to the model position easing with HeightStep; the constructor sets 0.5")]
    public float HeightStepEaseTime;

    /// <summary>Smallest step in metres that is smoothed.</summary>
    [FieldOffset(0x4EC)]
    [Source("471360 starts the easing when the ground is further than this from Position; the constructor sets 0.6")]
    public float HeightStepLimit;

    /// <summary>The last ground test found a step to smooth.</summary>
    [FieldOffset(0x4F0)]
    [Source("471360 sets it, 4707B0 starts the easing with it, 469B20 clears it")]
    public bool HasHeightStep;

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

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x4FC)]
    public byte Unk_4FC;

    /// <summary>Not named yet. Seen: compared with 2; compared with 1; set to 0.</summary>
    [FieldOffset(0x500)]
    public uint Unk_500;

    /// <summary>Time in seconds left after an AI jump started; -1 is none.</summary>
    [FieldOffset(0x504)]
    [Source("inferred: function 280930 (from the AI module) sets 0.3; 468B80 counts it down to -1")]
    public float AiJumpTimer;

    /// <summary>The ground is looked for far below the character, which neither falls nor slides in this update.</summary>
    [FieldOffset(0x508)]
    [Source("471360 casts 4096 m down with filter 4000069h while it is set; 469B20 then counts the character as supported and clears it; 46F8B0 leaves gravity and sliding out")]
    public bool UsesLongGroundTest;

    /// <summary>UsesLongGroundTest of the last update.</summary>
    [FieldOffset(0x509)]
    [Source("469B20 copies UsesLongGroundTest into it before clearing that")]
    public bool UsedLongGroundTest;

    /// <summary>Debug: draw the character's physics axes.</summary>
    [FieldOffset(0x50A)]
    [Source("4640B0 draws the character's transform (466620) only while it is set")]
    public bool DrawsTransform;

    /// <summary>Debug: draw the Havok proxies.</summary>
    [FieldOffset(0x50B)]
    [Source("4640B0 draws both proxies only while it is set")]
    public bool DrawsProxies;

    /// <summary>Debug: draw the proxy of a throw.</summary>
    [FieldOffset(0x50C)]
    [Source("4640B0 draws PairAnimProxy only while it is set")]
    public bool DrawsPairAnimProxy;

    /// <summary>Debug: draw the ground normal.</summary>
    [FieldOffset(0x50D)]
    [Source("4640B0 draws GroundNormal only while it is set")]
    public bool DrawsGroundNormal;

    /// <summary>Debug: draw the wall normal.</summary>
    [FieldOffset(0x50E)]
    [Source("4640B0 draws WallNormal only while it is set")]
    public bool DrawsWallNormal;

    [FieldOffset(0x50F)]
    public byte Unk_50F;

    /// <summary>How the ground normal is chosen.</summary>
    [FieldOffset(0x510)]
    [Source("471360 picks the normal by it: 0 as the cast gives it, 1 straight up when the cast's two normals differ by more than 10 degrees and a ray finds ground right below, 2 the cast's second normal, 3 from a ray test")]
    public int GroundNormalMode;

    /// <summary>Debug recorder of the last updates; null when there is none.</summary>
    [FieldOffset(0x518)]
    [Source("467DE0, 471360 and others write speeds, contacts and ground data of the update into records of a ring; only the constructor writes the pointer")]
    public nint DebugHistory;

    /// <summary>Debug: draw the ledges fall prevention found.</summary>
    [FieldOffset(0x520)]
    [Source("4640B0 draws the LedgeProbe entries as arrows only while it is set")]
    public bool DrawsLedgeProbes;

    [FieldOffset(0x521)]
    public byte Unk_521;

    [FieldOffset(0x522)]
    public byte Unk_522;

    /// <summary>Tests whether the way in front of a moving character is free.</summary>
    [FieldOffset(0x525)]
    [Source("468B80 runs the cast 46EC60 only while it is set")]
    public bool IsPathAheadTested;

    /// <summary>Nothing stands in the way in front of the moving character.</summary>
    [FieldOffset(0x526)]
    [Source("468B80 stores the result of 46EC60, true when its cast in the direction of movement hits nothing; 46E500 then leaves the slide out of the contacts")]
    public bool IsPathAheadFree;

    /// <summary>Step in metres that is smoothed.</summary>
    [FieldOffset(0x530)]
    [Source("471360 stores the height of the ground above Position")]
    public float HeightStep;

    /// <summary>Step the last easing started with.</summary>
    [FieldOffset(0x534)]
    [Source("4707B0 copies HeightStep into it when the easing starts")]
    public float EasedHeightStep;
}
