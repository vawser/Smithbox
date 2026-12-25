using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrPhysicsModule. Position, collision capsule, gravity and ground contact of the character</summary>
[GameClass("CS::CSChrPhysicsModule", Vtable = 0x2A3E890, Size = 0x420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct CSChrPhysicsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The character, as the map touch test keeps it.</summary>
    [FieldOffset(0x10)]
    [Source("45A5E0 stores the character here as the first member of the map touch test (10 to 48)")]
    public ChrIns* TouchOwner;

    /// <summary>Physics module, as the map touch test keeps it.</summary>
    [FieldOffset(0x18)]
    [Source("45AB40 asks it for position and rotation of the touch cast (45E9D0, 45E9E0)")]
    public CSChrPhysicsModule* TouchPhysicsModule;

    /// <summary>Data module, as the map touch test keeps it.</summary>
    [FieldOffset(0x20)]
    [Source("45B200 asks it whether the character can't die (437A60) before a deadly region counts")]
    public CSChrDataModule* TouchDataModule;

    /// <summary>
    /// Shape that finds the invisible map regions the character touches.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0x28)]
    [Source("45AE70 builds it, a little wider than the capsule; 45AC70 casts it through the world")]
    public nint TouchShape;

    /// <summary>First node of the list of touched map regions; each node holds the region and the next node.</summary>
    [FieldOffset(0x30)]
    [Source("list of 16-byte nodes: 45B3D0 adds one for each region found, 45A950 applies them and frees the list")]
    public nint FirstTouchedRegion;

    /// <summary>Last node of the list of touched map regions.</summary>
    [FieldOffset(0x38)]
    [Source("45B3D0 hangs the new node behind it")]
    public nint LastTouchedRegion;

    /// <summary>Havok collision filter of the map touch test.</summary>
    [FieldOffset(0x40)]
    [Source("45AC70 gives it to the cast as filter; 45A5E0 sets 66h")]
    public uint TouchCollisionFilter;

    /// <summary>The touch test runs again because the character moved.</summary>
    [FieldOffset(0x45)]
    [Source("45AB40 casts only while it is set, then clears it; 4614F0 sets it (45AB30) after a move")]
    public bool IsTouchTestRequested;

    /// <summary>Debug: draw the touch test's shape.</summary>
    [FieldOffset(0x47)]
    [Source("45A710 draws TouchShape only while it is set")]
    public bool DrawsTouchShape;

    /// <summary>Rotation of the character.</summary>
    [FieldOffset(0x50)]
    [Source("teleport 45FD60 converts the target's angles and stores them here")]
    public Quaternion Rotation;

    /// <summary>Rotation used for the collision capsule, which stays upright unless Rotation may tilt it.</summary>
    [FieldOffset(0x60)]
    [Source("function 464080 computes it from Rotation; the capsule's collision tests use it")]
    public Quaternion CapsuleRotation;

    /// <summary>Position of the character (at its feet), in physics world space.</summary>
    [FieldOffset(0x70)]
    [Source("getter 45E9D0; teleport 45FD60")]
    public Vector4 Position;

    /// <summary>Position before the last move.</summary>
    [FieldOffset(0x80)]
    [Source("update 460AA0 and 467360 compare it with Position")]
    public Vector4 PreviousPosition;

    /// <summary>The character was moved directly, so the Havok proxies must follow.</summary>
    [FieldOffset(0x91)]
    [Source("45C9F0 moves both proxies to Position only while it is set and clears it; 45FF50 sets it with a new position")]
    public bool IsProxyPositionDirty;

    /// <summary>On the ground, or not subject to gravity. False means that the character is in the air.</summary>
    [FieldOffset(0x92)]
    [Source("update 4614F0 sets it when gravity is off, else by ground contact")]
    public bool IsSupported;

    [FieldOffset(0x93)]
    [Source("state machine 201 着地しているか")]
    public byte IsGrounded;

    /// <summary>Havok capsule that moves through the world and collides with it.</summary>
    [FieldOffset(0x98)]
    [Source("created by 45F000 with the size at 330 and 334")]
    public CsChrProxy* CharacterProxy;

    /// <summary>Second Havok capsule; it is used instead of the first for the ground contact when it exists.</summary>
    [FieldOffset(0xA0)]
    [Source("created by 45F000 only when its size differs from the first one")]
    public CsChrProxy* SecondCharacterProxy;

    /// <summary>Receives the contacts of the character proxies.</summary>
    [FieldOffset(0xA8)]
    [Source("created by 45C700 and given to both proxies")]
    public CSChrProxyListener* ProxyListener;

    /// <summary>
    /// Collision shape of the capsule.<br/>
    /// Points to a hknpCapsuleShape<br/>
    /// </summary>
    [FieldOffset(0xB0)]
    [Source("rebuilt by 464E30 from CapsuleHeight and CapsuleRadius")]
    public nint CapsuleShape;

    /// <summary>
    /// Shape that is cast up to find how far the character may be lifted before it moves.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0xB8)]
    [Source("464BD0 builds it; 464840 casts it up by GroundSnapDistance to find how far the capsule may be lifted")]
    public nint StepUpTestShape;

    /// <summary>
    /// Shape that is cast down to find the ground.<br/>
    /// Points to a hknpShape<br/>
    /// </summary>
    [FieldOffset(0xC0)]
    [Source("464BD0 builds it; 468B20 casts it down for the ground")]
    public nint GroundTestShape;

    /// <summary>Havok collision filter of the character.</summary>
    [FieldOffset(0xC8)]
    [Source("passed as the filter of the ground tests 468B20 and 4612C0")]
    public uint CollisionFilter;

    /// <summary>The character is moved by the simple proxy move, without full collision.</summary>
    [FieldOffset(0xCC)]
    [Source("inferred: update 460AA0 picks UpdateMode 3 instead of 2 while it is set")]
    public bool UsesSimpleMove;

    /// <summary>Movement of this update before it is turned by the character's rotation.</summary>
    [FieldOffset(0xD0)]
    [Source("update 460AA0 copies it from its argument; 467360 turns it into the wanted speed")]
    public Vector4 MoveTranslation;

    /// <summary>Turn of this update.</summary>
    [FieldOffset(0xE0)]
    [Source("update 460AA0 copies it from its argument; 467F00 adds it to Rotation")]
    public Quaternion MoveRotation;

    /// <summary>How far in metres the proxies were lifted before the move of this update, so that the character climbs steps.</summary>
    [FieldOffset(0x100)]
    [Source("466070 adds it to the height of the proxies: GroundSnapDistance, shortened by 464840; 461700 clears it")]
    public float AppliedStepUp;

    /// <summary>How far below the feet the character still sticks to the ground, and how far it is lifted to climb steps.</summary>
    [FieldOffset(0x104)]
    [Source("468B20 accepts ground up to this far below; 466070 lifts the proxies by it before the move; 460AA0 sets it")]
    public float GroundSnapDistance;

    /// <summary>Replaces GroundSnapDistance for one update; -1 is off.</summary>
    [FieldOffset(0x108)]
    [Source("468B20 uses it instead of GroundSnapDistance when it is 0 or more; time act event 0 sets 0.1")]
    public float GroundSnapOverride;

    /// <summary>Height correction that puts the feet on the ground.</summary>
    [FieldOffset(0x10C)]
    [Source("468B20 computes it, 467990 adds it to the height")]
    public float GroundOffset;

    /// <summary>How far above the feet the ground test starts.</summary>
    [FieldOffset(0x110)]
    [Source("468B20 starts its cast this far above the feet; the constructor sets 0.8")]
    public float GroundTestHeight;

    /// <summary>Speed of the character in metres per second, without the movement of a throw partner.</summary>
    [FieldOffset(0x120)]
    [Source("467360 stores the speed it computed before the throw partner's movement is added; 45CD60 clears it")]
    public Vector4 OwnVelocity;

    /// <summary>Speed in metres per second the character is to be moved with, before fall prevention changes it.</summary>
    [FieldOffset(0x130)]
    [Source("467360 stores the final speed here, then fall prevention 461D40 may cut it before the proxies get it; 45CD60 clears it")]
    public Vector4 Velocity;

    /// <summary>The character changed its position in the last update.</summary>
    [FieldOffset(0x140)]
    [Source("467360 compares Position with PreviousPosition")]
    public bool HasMoved;

    /// <summary>How far the capsule of a flying character is tilted at the moment, in radians. It follows the tilt of Rotation with a delay.</summary>
    [FieldOffset(0x144)]
    [Source("467F00 moves it towards the tilt of Rotation, at most CapsuleTiltSpeed per second, for flying characters; 464080 turns the capsule by it with half-angle sine and cosine")]
    public float CapsuleTiltAngle;

    /// <summary>Fastest change of CapsuleTiltAngle in degrees per second.</summary>
    [FieldOffset(0x148)]
    [Source("467F00 turns it from degrees into radians, multiplies it with the frame time and changes CapsuleTiltAngle by that at most; the constructor sets 50")]
    public float CapsuleTiltSpeed;

    /// <summary>Last position before the character left the ground; the fall height is measured from it.</summary>
    [FieldOffset(0x150)]
    [Source("getter 44E320 (state machine 224 GetFallHeight) subtracts the current height from its height")]
    public Vector4 FallStartPosition;

    /// <summary>Speed in metres per second added to the character's own for one update.</summary>
    [FieldOffset(0x160)]
    [Source("467360 adds it to the wanted speed; 4614F0 clears it after each update")]
    public Vector4 ExtraVelocity;

    /// <summary>Turning speed in radians per second added for one update.</summary>
    [FieldOffset(0x170)]
    [Source("467F00 turns the character by its Y times the frame time; 4614F0 clears it after each update")]
    public Vector4 ExtraTurnVelocity;

    /// <summary>Movement in metres of the object under the character in this update; the character is moved along.</summary>
    [FieldOffset(0x180)]
    [Source("3FFC20 works out the movement of the object behind GroundInsHandle (45CA70) and stores it, else zero; 466070 and 465DA0 add it to Position and FallStartPosition")]
    public Vector4 GroundMove;

    /// <summary>Turn in radians of the object under the character in this update; only Y, the turn around the vertical axis, is used.</summary>
    [FieldOffset(0x190)]
    [Source("3FFC20 stores it beside GroundMove; 467F00 adds its Y to ExtraTurnVelocity times the frame time and turns the character by the sum")]
    public Vector4 GroundTurn;

    /// <summary>The character hangs in the air without falling.</summary>
    [FieldOffset(0x1A0)]
    [Source("update 460AA0 sets it when StuckInAirTime reaches its limit, and then stops the proxies' speed (45CD60)")]
    public bool IsStuckInAir;

    /// <summary>The next update may count the time the character hangs in the air.</summary>
    [FieldOffset(0x1A1)]
    [Source("460AA0 counts StuckInAirTime only while it is set, then clears it")]
    public bool IsStuckTestAllowed;

    /// <summary>How long the character has hung in the air without falling.</summary>
    [FieldOffset(0x1A8)]
    [Source("vtable of an embedded FD4::FD4TimeTemplate<float>, whose own fields aren't traced")]
    public nint StuckInAirTime;

    /// <summary>How long the character has been in the air, in seconds.</summary>
    [FieldOffset(0x1B8)]
    [Source("update 4614F0 adds the frame time in the air, else sets 0")]
    public float AirTime;

    /// <summary>Multiplier on the turning that comes from the animation.</summary>
    [FieldOffset(0x1BC)]
    [Source("inferred: 467F00 scales the angle of the animation's rotation by it")]
    public float RootMotionTurnRate;

    /// <summary>How upright the capsule is held in this update, 0 to 1; -1 is off.</summary>
    [FieldOffset(0x1C0)]
    [Source("464080 blends from Rotation to the upright rotation by it while it is 0 or more; reset to -1 each update")]
    public float CapsuleUprightRate;

    /// <summary>Share of the proxy's movement that is taken over in this update.</summary>
    [FieldOffset(0x1C4)]
    [Source("467D40 scales the way from Position to the proxy's result by it; 4614F0 resets it to 1")]
    public float MoveCorrectionRate;

    /// <summary>The first collision filter as the setup gave it.</summary>
    [FieldOffset(0x1C8)]
    [Source("45F000 copies the setup's filter here and to CollisionFilter; the capsule casts 45CDC0 and 45EDC0 use it")]
    public uint SetupCollisionFilter;

    /// <summary>Multiplier on gravity for this update.</summary>
    [FieldOffset(0x1CC)]
    [Source("update 467360 multiplies the fall by it; time act event 300 sets it, each update resets it to 1")]
    public float GravityRate;

    /// <summary>The character is in the air, so ground must be closer to count.</summary>
    [FieldOffset(0x1D0)]
    [Source("460AA0 sets it when the character isn't supported, under the simple move only after 1 second of AirTime; 468B20 then leaves the capsule radius out of the reach of the ground test")]
    public bool IsAirborne;

    [FieldOffset(0x1D1)]
    [Source("state machine 248 本当に着地しているか")]
    public byte IsTrulyGrounded;

    /// <summary>The character doesn't fall.</summary>
    [FieldOffset(0x1D2)]
    [Source("function 467210 sets it from the requests below, for flying and for ladders")]
    public bool IsGravityDisabled;

    /// <summary>Gravity stays off, as after the character has faded out.</summary>
    [FieldOffset(0x1D3)]
    [Source("3FF9D0 sets it when a character with ChrIns IsGravityDisabledAfterFade has faded out; 467210 turns gravity off while it is set and never clears it")]
    public bool IsGravityDisabledBySystem;

    /// <summary>Gravity is off for this update.</summary>
    [FieldOffset(0x1D4)]
    [Source("update 460AA0 reads it and clears it")]
    public bool IsGravityDisabledOnce;

    /// <summary>The animation or a throw turns gravity off.</summary>
    [FieldOffset(0x1D5)]
    [Source("time act event 0 type 27 and the throw code set it, 467210 reads it")]
    public bool IsGravityDisabledByAnim;

    /// <summary>The behaviour script turns gravity off.</summary>
    [FieldOffset(0x1D6)]
    [Source("behaviour script act 107 SetUnableToFall")]
    public bool IsUnableToFall;

    /// <summary>Ground counts only within the snap distance, not a capsule radius further, and no height step is smoothed.</summary>
    [FieldOffset(0x1D7)]
    [Source("468B20 leaves the capsule radius out of the reach of the ground test while it is set and clears it when ground is found; 467210 sets it while gravity is off; 466900 clears it when the character stands still on solid ground")]
    public bool IsGroundReachReduced;

    /// <summary>The next ground test belongs to an AI jump.</summary>
    [FieldOffset(0x1D8)]
    [Source("461810 sets it in UpdateMode 6; 468B20 then accepts ground one capsule radius away and clears it")]
    public bool IsAiJumpGroundTest;

    /// <summary>A flying character is subject to gravity.</summary>
    [FieldOffset(0x1D9)]
    [Source("time act event 0 type 38 sets it; 467210 and 460AA0 then treat a flying character as a walking one")]
    public bool IsFlyingSuspended;

    /// <summary>The character doesn't slide down slopes in this update.</summary>
    [FieldOffset(0x1DA)]
    [Source("45AF00 sets it for a touched map region; 467360 then leaves out sliding; 4614F0 clears it after each update")]
    public bool IsSlideDisabledOnce;

    /// <summary>The capsule stays upright whatever Rotation says.</summary>
    [FieldOffset(0x1DB)]
    [Source("464080 keeps only the turn around the vertical axis while it is set; 460AA0 sets it for characters that don't fly")]
    public bool IsCapsuleUpright;

    /// <summary>The movement stays level although Rotation is tilted.</summary>
    [FieldOffset(0x1DC)]
    [Source("463E70 takes only the turn around the vertical axis for the movement while it is set, otherwise the whole Rotation")]
    public bool IsMoveUpright;

    /// <summary>The character isn't moved in this update.</summary>
    [FieldOffset(0x1DD)]
    [Source("update 460AA0 leaves UpdateMode at 1 while it is set; 4614F0 clears it after the update")]
    public bool IsMoveSkipped;

    /// <summary>The next update runs in full although the character doesn't move.</summary>
    [FieldOffset(0x1DE)]
    [Source("45FF50 sets it with a new position; 466900 then doesn't skip the update of a character that stands still")]
    public bool IsMoveForced;

    /// <summary>The first update after the setup uses the full collision.</summary>
    [FieldOffset(0x1DF)]
    [Source("45C700 sets it; 460AA0 keeps the simple move off until one full update (UpdateMode 2) has cleared it")]
    public bool NeedsFullMove;

    /// <summary>Asks for an update with the ground test only.</summary>
    [FieldOffset(0x1E0)]
    [Source("inferred: update 460AA0 picks UpdateMode 5 while it is set and the character is on the ground; cleared after each update")]
    public bool IsGroundTestOnly;

    /// <summary>UpdateMode 5 does nothing to the ground contact.</summary>
    [FieldOffset(0x1E1)]
    [Source("4614F0 leaves out the ground test of UpdateMode 5 while it is set")]
    public bool IsGroundTestSkipped;

    /// <summary>Asks for an update without movement, with the ground test only.</summary>
    [FieldOffset(0x1E2)]
    [Source("3C8620 sets it (45FF20); 460AA0 then picks UpdateMode 4; 461700 clears it")]
    public bool IsStopRequested;

    /// <summary>Transform of the object the character stands on.</summary>
    [FieldOffset(0x1F0)]
    [Source("472580 fills it from the Havok body the character stands on (C6CC10)")]
    public Matrix4x4 GroundTransform;

    /// <summary>Direction the ground under the character faces.</summary>
    [FieldOffset(0x230)]
    [Source("472540 stores the unit normal of the ground test; getter 4724E0; the debug draw 45D2B0 shows it from the feet")]
    public Vector4 GroundNormal;

    /// <summary>Handle of the map object or map piece the character stands on; -1 is none.</summary>
    [FieldOffset(0x240)]
    [Source("472580 copies it from offset 8 of the game object behind the ground's Havok body; 3FF6B0 hands it on with the material")]
    public ulong GroundInsHandle;

    /// <summary>Which body of the physics object the character stands on.</summary>
    [FieldOffset(0x248)]
    [Source("472580 stores the index of the hit body inside its physics object; -1 without one")]
    public int GroundBodyIndex;

    /// <summary>Havok shape key of the triangle the character stands on.</summary>
    [FieldOffset(0x24C)]
    [Source("472580 stores the shape key of the ground hit and looks the material up with it")]
    public uint GroundShapeKey;

    /// <summary>HitMtrlParam ID of the ground.</summary>
    [FieldOffset(0x250)]
    [Source("3FF6B0 reads HitMtrlParam with it (getter 4724D0)")]
    public int GroundHitMtrlId;

    /// <summary>The ground's material keeps the character from sliding.</summary>
    [FieldOffset(0x254)]
    [Source("472580 sets it for material IDs 100 to 199; 472F50 then never slides")]
    public bool IsNoSlideMaterial;

    /// <summary>The character slides on this ground whatever its slope.</summary>
    [FieldOffset(0x255)]
    [Source("472580 sets it for material IDs 400 to 599; 472F50 then slides at any angle")]
    public bool IsAlwaysSlideMaterial;

    /// <summary>Speed the character slides down the slope with; it fades to 0 after the slide ends.</summary>
    [FieldOffset(0x260)]
    [Source("467360 adds it to the movement after 472B90 updated it; 472B90 lets it fade out when IsSliding is off; 472B20 clears it when the character stands still; a rider takes the mount's")]
    public Vector4 SlideVelocity;

    /// <summary>Points to GroundTransform, the start of the ground contact data.</summary>
    [FieldOffset(0x270)]
    [Source("472AB0 stores the address of offset 1F0")]
    public nint GroundContact;

    /// <summary>Slope in radians above which the character slides.</summary>
    [FieldOffset(0x278)]
    [Source("472F50 compares the cosine with the ground normal; 472B70 sets it from MaxSlopeAngle")]
    public float SlideAngle;

    /// <summary>The character slides down the slope it stands on.</summary>
    [FieldOffset(0x27C)]
    [Source("472F50 sets it for a slope above SlideAngle or an always sliding material (getter 472B50)")]
    public bool IsSliding;

    /// <summary>Slopes can make the character slide; if false only the material does.</summary>
    [FieldOffset(0x27D)]
    [Source("472F50 compares SlideAngle only while it is set")]
    public bool IsSlideAngleChecked;

    /// <summary>Slope of the ground in degrees.</summary>
    [FieldOffset(0x280)]
    [Source("472F50 computes the arc cosine of the ground normal's height, turned into degrees")]
    public float GroundSlope;

    /// <summary>Sliding is possible at all.</summary>
    [FieldOffset(0x284)]
    [Source("472F50 tests for sliding only while it is set; 461700 sets it to the opposite of UsesLongGroundTest")]
    public bool IsSlideTestEnabled;

    /// <summary>Direction the touched wall faces.</summary>
    [FieldOffset(0x290)]
    [Source("4727F0 takes it from a proxy contact; the debug draw 45D2B0 shows it from WallPosition")]
    public Vector4 WallNormal;

    /// <summary>Point where the character touches the wall.</summary>
    [FieldOffset(0x2A0)]
    [Source("4727F0 takes it from a proxy contact; 4727B0 moves it when the world's origin moves")]
    public Vector4 WallPosition;

    [FieldOffset(0x2B0)]
    [Source("state machine 2012 壁に当たっているか")]
    public byte IsTouchingWall;

    /// <summary>Position the character was set up at.</summary>
    [FieldOffset(0x2C0)]
    [Source("45F000 copies the setup here and to Position")]
    public Vector4 SetupPosition;

    /// <summary>Rotation the character was set up with, as angles in radians.</summary>
    [FieldOffset(0x2D0)]
    [Source("45F000 builds Rotation from it, one turn around each axis")]
    public Vector4 SetupAngles;

    /// <summary>Height of the proxy before any scaling.</summary>
    [FieldOffset(0x2E0)]
    [Source("constructor 45BE80; 461700 multiplies it with CapsuleScale for the height of the proxy")]
    public float SetupProxyHeight;

    /// <summary>Radius of the proxy before any scaling.</summary>
    [FieldOffset(0x2E4)]
    [Source("45F000 copies it to ProxyRadius")]
    public float SetupProxyRadius;

    /// <summary>Collision filter of the proxy as the setup gave it.</summary>
    [FieldOffset(0x2E8)]
    [Source("45F000 copies it to the filter behind ProxyRadius (348)")]
    public uint SetupProxyFilter;

    /// <summary>IsProxyTilted as the setup gave it.</summary>
    [FieldOffset(0x2EC)]
    [Source("45F000 copies it to IsProxyTilted")]
    public bool IsSetupProxyTilted;

    /// <summary>Height of the capsule before any scaling.</summary>
    [FieldOffset(0x2F0)]
    [Source("constructor 45BE80; 461700 multiplies it with CapsuleScale for the height of the capsule")]
    public float SetupCapsuleHeight;

    /// <summary>Radius of the capsule before any scaling.</summary>
    [FieldOffset(0x2F4)]
    [Source("45F000 copies it to CapsuleRadius")]
    public float SetupCapsuleRadius;

    /// <summary>Collision filter of the capsule as the setup gave it.</summary>
    [FieldOffset(0x2F8)]
    [Source("45F000 copies it to the filter behind CapsuleRadius (358)")]
    public uint SetupCapsuleFilter;

    /// <summary>IsCapsuleTilted as the setup gave it.</summary>
    [FieldOffset(0x2FC)]
    [Source("45F000 copies it to IsCapsuleTilted")]
    public bool IsSetupCapsuleTilted;

    /// <summary>Mass of the Havok proxy.</summary>
    [FieldOffset(0x300)]
    [Source("C5D050 hands it to the Havok proxy as character mass; setup 460690 gives 60")]
    public float ProxyMass;

    /// <summary>Static friction of the Havok proxy.</summary>
    [FieldOffset(0x304)]
    [Source("C5D050 hands it to the Havok proxy as static friction")]
    public float ProxyStaticFriction;

    /// <summary>Dynamic friction of the Havok proxy.</summary>
    [FieldOffset(0x308)]
    [Source("C5D050 hands it to the Havok proxy as dynamic friction; setup 460690 gives 1")]
    public float ProxyDynamicFriction;

    /// <summary>Collision filter in the setup data.</summary>
    [FieldOffset(0x30C)]
    [Source("45F000 copies it to CollisionFilter and SetupCollisionFilter")]
    public uint DefaultCollisionFilter;

    /// <summary>Ordinary GroundSnapDistance of the character.</summary>
    [FieldOffset(0x310)]
    [Source("460AA0 copies it to GroundSnapDistance; setup 460690 gives 0.3")]
    public float DefaultGroundSnapDistance;

    /// <summary>Steepest ground, in radians, on which the character can stand.</summary>
    [FieldOffset(0x314)]
    [Source("468B20 and 467360 compare the ground's angle with it")]
    public float MaxSlopeAngle;

    /// <summary>Steepest slope, in radians, the Havok proxy climbs.</summary>
    [FieldOffset(0x318)]
    [Source("C5D050 hands it to the Havok proxy as maximum slope; setup 460690 gives 60 degrees")]
    public float ProxyMaxSlopeAngle;

    /// <summary>Most contacts with other bodies the character's Havok proxy collects; -1 keeps the default.</summary>
    [FieldOffset(0x31C)]
    [Source("setup 460690 gives -1 or 128; the proxy setup C5BFD0 has C5B8C0 store it as limit of both hit collectors and reserve room for that many hits")]
    public int MaxHitCount;

    /// <summary>
    /// Switches of the physics setup.<br/>
    /// Bit 1: IsUprightByDefault. The capsule stays upright even while the character flies (45F000 copies it to IsCapsuleUpright; 460AA0 does so for a flying character and always sets IsCapsuleUpright for others)<br/>
    /// Bit 2: IsMoveUprightByDefault. Start value of IsMoveUpright (45F000 copies it to IsMoveUpright)<br/>
    /// Bit 3: IsSimpleMoveForced. The character is always moved by the simple proxy move (460AA0 always asks for the simple move while it is set)<br/>
    /// Bit 4: HasCapsuleShape. The character has a capsule shape of its own (45F000 and 464750 build CapsuleShape only while it is set; 466900 then never skips an update)<br/>
    /// </summary>
    [FieldOffset(0x320)]
    [Source("45F000 and update 460AA0 test its bits")]
    public byte SetupFlags;
    public readonly bool IsUprightByDefault => (SetupFlags >> 1 & 1) != 0;
    public readonly bool IsMoveUprightByDefault => (SetupFlags >> 2 & 1) != 0;
    public readonly bool IsSimpleMoveForced => (SetupFlags >> 3 & 1) != 0;
    public readonly bool HasCapsuleShape => (SetupFlags >> 4 & 1) != 0;

    /// <summary>Height of CharacterProxy.</summary>
    [FieldOffset(0x330)]
    [Source("45F000 creates CharacterProxy with it")]
    public float ProxyHeight;

    /// <summary>Radius of CharacterProxy.</summary>
    [FieldOffset(0x334)]
    [Source("45F000 creates CharacterProxy with it")]
    public float ProxyRadius;

    /// <summary>Collision filter of CharacterProxy.</summary>
    [FieldOffset(0x338)]
    [Source("464750 and 45FFF0 set it; update 460AA0 gives it to CharacterProxy")]
    public uint ProxyFilter;

    /// <summary>CharacterProxy tilts with the character.</summary>
    [FieldOffset(0x33C)]
    [Source("45F000 hands it to CharacterProxy; 45FE20 turns proxies through 466AC0 while it or IsCapsuleTilted is set")]
    public bool IsProxyTilted;

    /// <summary>Height of the collision capsule.</summary>
    [FieldOffset(0x340)]
    [Source("getter 45E670; 464BD0 builds the capsule from it")]
    public float CapsuleHeight;

    /// <summary>Radius of the collision capsule.</summary>
    [FieldOffset(0x344)]
    [Source("getter 45E680; 464BD0 builds the capsule from it")]
    public float CapsuleRadius;

    /// <summary>Collision filter of SecondCharacterProxy.</summary>
    [FieldOffset(0x348)]
    [Source("464750 and 45FFF0 set it; update 460AA0 gives it to SecondCharacterProxy")]
    public uint CapsuleFilter;

    /// <summary>The capsule's axis follows CapsuleRotation in the ground tests.</summary>
    [FieldOffset(0x34C)]
    [Source("inferred: the casts 45F480 and 468B20 turn the capsule by CapsuleRotation while it is set")]
    public bool IsCapsuleTilted;

    /// <summary>Scale the special effects currently give the capsule.</summary>
    [FieldOffset(0x350)]
    [Source("461700 compares it with the scale 4F82C0 reads from the special effects and stores a new one; 464750 applies it")]
    public float CapsuleScale;

    /// <summary>Fall prevention found a ledge near the character in this update.</summary>
    [FieldOffset(0x354)]
    [Source("461D40 stores the answer of the ledge test 462750, which is true when its cast hits a ledge body (filter 6Fh), whether or not the speed changes")]
    public bool IsLedgeInReach;

    /// <summary>Angle in radians, with sign, between the movement and the direction of the ledge fall prevention found.</summary>
    [FieldOffset(0x358)]
    [Source("462750 works it out with cross product, dot product and arc tangent and keeps the smallest one of all ledges; 461D40 stores it, 0 without a ledge")]
    public float LedgeAngle;

    /// <summary>Allocator of the LedgeProbe list.</summary>
    [FieldOffset(0x360)]
    [Source("DLVector: allocator at the start, 45C490 frees the buffer with it")]
    public nint LedgeProbeAllocator;

    /// <summary>First entry of the ledges fall prevention found in this update.</summary>
    [FieldOffset(0x368)]
    [Source("DLVector of 32-byte entries, a point and a direction, that 462750 fills and 45D2B0 draws as arrows; 461D40 empties it")]
    public nint LedgeProbeBegin;

    /// <summary>Address after the last used LedgeProbe entry.</summary>
    [FieldOffset(0x370)]
    [Source("DLVector: end of the used entries")]
    public nint LedgeProbeEnd;

    /// <summary>Address after the last LedgeProbe entry there is room for.</summary>
    [FieldOffset(0x378)]
    [Source("DLVector: end of the buffer")]
    public nint LedgeProbeCapacityEnd;

    /// <summary>Distance in metres fall prevention keeps to the ledge.</summary>
    [FieldOffset(0x384)]
    [Source("462750 compares the way to the ledge with it and takes it off; 45F000 gives 0.35 instead of 0.15 to big characters")]
    public float LedgeKeepDistance;

    /// <summary>How the character moves in this update: 1 not at all, 2 with full collision, 3 with the simple proxy move, 4 and 5 with the ground test only, 6 in an AI jump.</summary>
    [FieldOffset(0x388)]
    [Source("update 4614F0 picks the kind of movement by it")]
    public int UpdateMode;

    /// <summary>Havok step data with the length of the current step.</summary>
    [FieldOffset(0x390)]
    [Source("45C700 creates it; update 460AA0 writes the frame time at 8 and its inverse at C")]
    public nint StepInfo;

    /// <summary>Highest speed in metres per second along each horizontal axis in the air, set by the current animation; -1 is the default of 6.</summary>
    [FieldOffset(0x398)]
    [Source("4654E0 limits the speed along X and Z of an airborne character to it when it is 0 or more, else to 6; time act event 907 stores it through 45FEF0; 461700 resets it to -1 before each update")]
    public float AirSpeedLimit;

    /// <summary>Distance in metres within which the character touches breakable objects.</summary>
    [FieldOffset(0x39C)]
    [Source("4612C0 collects breakable objects this close to the capsule with a Havok closest points test; the constructor sets 0.05")]
    public float BreakableTestDistance;

    /// <summary>Movement of this update in world directions.</summary>
    [FieldOffset(0x3A0)]
    [Source("467360 stores MoveTranslation turned by the character's rotation")]
    public Vector4 MoveInWorld;

    /// <summary>Havok capsule that moves the character during a throw.</summary>
    [FieldOffset(0x3B0)]
    [Source("45FC80 takes it from CSPairAnimManager; 45F480 moves the character with it in a throw")]
    public CsChrProxy* PairAnimProxy;

    /// <summary>Ground normal used to place the characters of a throw.</summary>
    [FieldOffset(0x3C0)]
    [Source("45FC80 copies GroundNormal into it when a throw starts, 45CDC0 stores the ground it finds for the throw; getter 45E0C0")]
    public Vector4 PairAnimGroundNormal;

    /// <summary>Speed in metres per second added in the air.</summary>
    [FieldOffset(0x3D0)]
    [Source("inferred: 467360 adds it to the proxies' speed while IsAirborne is set; only the constructor writes it")]
    public Vector4 AirVelocity;

    /// <summary>Large steps in the ground height are smoothed for the model.</summary>
    [FieldOffset(0x3E6)]
    [Source("468B20 and 467D40 ease the model's height after a step only while it is set")]
    public bool IsHeightStepEased;

    /// <summary>Time in seconds the model takes to follow a step.</summary>
    [FieldOffset(0x3E8)]
    [Source("467D40 hands it to the model position easing with HeightStep; the constructor sets 0.5")]
    public float HeightStepEaseTime;

    /// <summary>Smallest step in metres that is smoothed.</summary>
    [FieldOffset(0x3EC)]
    [Source("468B20 starts the easing when the ground is further than this from Position; the constructor sets 0.6")]
    public float HeightStepLimit;

    /// <summary>The last ground test found a step to smooth.</summary>
    [FieldOffset(0x3F0)]
    [Source("468B20 sets it, 467D40 starts the easing with it, 4614F0 clears it")]
    public bool HasHeightStep;

    /// <summary>The ground is looked for far below the character, which neither falls nor slides in this update.</summary>
    [FieldOffset(0x3F1)]
    [Source("468B20 casts 4096 m down with filter 200005Dh while it is set; 4614F0 then counts the character as supported and clears it; 467360 leaves gravity and sliding out")]
    public bool UsesLongGroundTest;

    /// <summary>UsesLongGroundTest of the last update.</summary>
    [FieldOffset(0x3F2)]
    [Source("4614F0 copies UsesLongGroundTest into it before clearing that")]
    public bool UsedLongGroundTest;

    /// <summary>Debug: draw the character's physics axes.</summary>
    [FieldOffset(0x3F3)]
    [Source("45D2B0 draws the character's transform (45EB80) only while it is set")]
    public bool DrawsTransform;

    /// <summary>Debug: draw the Havok proxies.</summary>
    [FieldOffset(0x3F4)]
    [Source("45D2B0 draws both proxies only while it is set")]
    public bool DrawsProxies;

    /// <summary>Debug: draw the proxy of a throw.</summary>
    [FieldOffset(0x3F5)]
    [Source("45D2B0 draws PairAnimProxy only while it is set")]
    public bool DrawsPairAnimProxy;

    /// <summary>Debug: draw the ground normal.</summary>
    [FieldOffset(0x3F6)]
    [Source("45D2B0 draws GroundNormal only while it is set")]
    public bool DrawsGroundNormal;

    /// <summary>Debug: draw the wall normal.</summary>
    [FieldOffset(0x3F7)]
    [Source("45D2B0 draws WallNormal only while it is set")]
    public bool DrawsWallNormal;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3F8)]
    public byte Unk_3F8;

    /// <summary>How the ground normal is chosen.</summary>
    [FieldOffset(0x3FC)]
    [Source("468B20 picks the normal by it: 0 as the cast gives it, 1 straight up when the cast's two normals differ by more than 10 degrees and a ray finds ground right below, 2 the cast's second normal, 3 from a ray test")]
    public int GroundNormalMode;

    /// <summary>Debug recorder of the last updates; null when there is none.</summary>
    [FieldOffset(0x400)]
    [Source("45FE20, 468B20, 46FFB0 and others write speeds, contacts and ground data of the update into records of a ring; only the constructor writes the pointer")]
    public nint DebugHistory;

    /// <summary>Debug: draw the ledges fall prevention found.</summary>
    [FieldOffset(0x408)]
    [Source("45D2B0 draws the LedgeProbe entries as arrows only while it is set")]
    public bool DrawsLedgeProbes;

    [FieldOffset(0x409)]
    public byte Unk_409;

    /// <summary>Tests whether the way in front of a moving character is free.</summary>
    [FieldOffset(0x40C)]
    [Source("460AA0 runs the cast 4663E0 only while it is set")]
    public bool IsPathAheadTested;

    /// <summary>Nothing stands in the way in front of the moving character.</summary>
    [FieldOffset(0x40D)]
    [Source("460AA0 stores the result of 4663E0, true when its cast in the direction of movement hits nothing; 466070 then leaves the slide out of the contacts")]
    public bool IsPathAheadFree;

    /// <summary>Step in metres that is smoothed.</summary>
    [FieldOffset(0x418)]
    [Source("468B20 stores the height of the ground above Position")]
    public float HeightStep;

    /// <summary>Step the last easing started with.</summary>
    [FieldOffset(0x41C)]
    [Source("467D40 copies HeightStep into it when the easing starts")]
    public float EasedHeightStep;
}
