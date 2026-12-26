using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrPhysicsModule. Position, collision capsule, gravity and ground contact of the character</summary>
[GameClass("NS_SPRJ::SprjChrPhysicsModule", Vtable = 0x2A89040, Size = 0xDB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDB0)]
public unsafe struct SprjChrPhysicsModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Receives the contacts with the map.</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded NS_SPRJ::SprjChrPhysicsMapHitEvent, whose own fields aren't traced")]
    public nint MapHitEvent;

    [FieldOffset(0x20)]
    public float Unk_20;

    /// <summary>Rotation of the character in radians; Y is the direction it faces.</summary>
    [FieldOffset(0x70)]
    [Source("BBC040 asserts it as m_angle")]
    public Vector4 Rotation;

    /// <summary>Position of the feet in Havok's world.</summary>
    [FieldOffset(0x80)]
    [Source("BC4390 asserts it as m_position; BC2C50 sets it for a warp")]
    public Vector4 Position;

    /// <summary>Position of the update before.</summary>
    [FieldOffset(0x90)]
    [Source("BC4390 copies Position into it before it stores the new one; BC2C50 sets both for a warp")]
    public Vector4 PreviousPosition;

    /// <summary>The character stands on the ground. Also set while gravity is off or below its full strength.</summary>
    [FieldOffset(0xA2)]
    [Source("BC4390 (BC455B) and BCA6D0 store it; A00B40 and the fall damage B97970 test it; state machine 201 着地しているか")]
    public bool IsGrounded;

    /// <summary>The character stood on the ground in the update before.</summary>
    [FieldOffset(0xA3)]
    [Source("BC3470 copies the ground flag before it into this")]
    public bool WasGrounded;

    /// <summary>Havok capsule that moves through the world and collides with it.</summary>
    [FieldOffset(0xC0)]
    [Source("BBECE0 frees it; BBCE10 sets its velocity")]
    public CsChrProxy* CharacterProxy;

    /// <summary>Second Havok capsule; it is used instead of the first for the ground contact when it exists.</summary>
    [FieldOffset(0xC8)]
    [Source("BBECE0 frees it; BCA6D0 uses it before the first")]
    public CsChrProxy* SecondCharacterProxy;

    /// <summary>Not named yet. Seen: compared with a calculation with a calculation with a calculation with the result of BBF740; returned by BBF730; passed as xmm0 to BBF740.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    /// <summary>Receives the contacts of the character proxies.</summary>
    [FieldOffset(0xE8)]
    [Source("BC2610 creates it, BC2500 frees it")]
    public ChrInsProxyListener* ProxyListener;

    /// <summary>
    /// Collision shape of the capsule.<br/>
    /// Points to a hknpCapsuleShape<br/>
    /// </summary>
    [FieldOffset(0xF0)]
    [Source("BC1B20 creates it, BC8290 replaces it")]
    public nint CapsuleShape;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xF8)]
    public uint Unk_F8;

    /// <summary>The lower capsule for crouching is used.</summary>
    [FieldOffset(0x101)]
    [Source("BC4CC0 sets it when it changes to the crouching capsule")]
    public bool IsCrouchCapsule;

    /// <summary>The crouching capsule stays until there is room to stand up.</summary>
    [FieldOffset(0x102)]
    [Source("BC4CC0 keeps the crouching capsule while it is set and clears it once CanStandUp is set; BC2B90 sets it")]
    public bool KeepsCrouchCapsule;

    /// <summary>Velocity of the movement in m/s with gravity in it, before slopes and obstacles correct it.</summary>
    [FieldOffset(0x160)]
    [Source("HKS env 3002 and 3003 read it; BCC570 (BCCB28), BCCD50 and BCD6C0 store it, one for each MovementMode")]
    public Vector4 Velocity;

    /// <summary>Height of a step down that still counts as ground.</summary>
    [FieldOffset(0x184)]
    [Source("debug text \"Fall Height\" (BC0280); BCE730 reads it")]
    public float FallHeight;

    /// <summary>Height up to which the feet are pulled to the floor.</summary>
    [FieldOffset(0x188)]
    [Source("debug text \"Attach Height\" (BC0280); BC8430 reads it")]
    public float AttachHeight;

    /// <summary>AttachHeight on ground whose material isn't a slope.</summary>
    [FieldOffset(0x18C)]
    [Source("debug text \"Attach Height No Slope Material\" (BC0280)")]
    public float AttachHeightNoSlope;

    /// <summary>Number of updates so far.</summary>
    [FieldOffset(0x190)]
    [Source("BC4CC0 raises it by 1 each update")]
    public uint UpdateCount;

    /// <summary>Movement that replaces the normal one: jumps, homing and the flight of the grappling hook.</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor; debug menu \"ChrPhysicsVelocityChange\" (BC0280)")]
    public CSChrPhysicsVelocityChange VelocityChange;

    /// <summary>Stick angle that still swims toward the camera, in degrees.</summary>
    [FieldOffset(0x780)]
    [Source("debug text \"DivingForwardMoveStickAngle\" (BC0280)")]
    public float DiveStickAngle;

    /// <summary>Pitch the body turns to under water.</summary>
    [FieldOffset(0x790)]
    [Source("constructor; debug text \"水中目標角度X\" (BC0280)")]
    public CSEasingDiffValue DiveAngleX;

    [FieldOffset(0x7D0)]
    public CSEasingValue EasingValue;

    /// <summary>Size of the sphere that looks for the ground, as a part of the capsule.</summary>
    [FieldOffset(0x818)]
    [Source("debug text \"LandingCheckSphereCastRadiusRate\" (BC0280)")]
    public float LandingCheckRadiusRate;

    /// <summary>Looks for the ground before moving, too.</summary>
    [FieldOffset(0x81C)]
    [Source("debug text \"DoesPreLandingCheck\" (BC0280)")]
    public bool DoesPreLandingCheck;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x820)]
    public ulong Unk_820;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x828)]
    public ulong Unk_828;

    /// <summary>Ground must not be too steep to land on.</summary>
    [FieldOffset(0x840)]
    [Source("debug text \"DoesLandingCheckFloorFaceNormal\" (BC0280)")]
    public bool ChecksLandingNormal;

    /// <summary>Ground must be near enough to the middle to land on.</summary>
    [FieldOffset(0x841)]
    [Source("debug text \"DoesLandingCheckValidRadius\" (BC0280)")]
    public bool ChecksLandingRadius;

    /// <summary>How near, as a part of the capsule radius.</summary>
    [FieldOffset(0x844)]
    [Source("debug text \"LandingCheckValidRadiusRate\" (BC0280)")]
    public float LandingValidRadiusRate;

    /// <summary>Height in which the radius check counts, in metres.</summary>
    [FieldOffset(0x848)]
    [Source("debug text \"LandingCheckValidHeight\" (BC0280)")]
    public float LandingValidHeight;

    /// <summary>Where the character last stood on the ground.</summary>
    [FieldOffset(0x850)]
    [Source("BC3470 copies Position while the character stands on the ground")]
    public Vector4 LastGroundPosition;

    /// <summary>Seconds in the air; 0 on the ground.</summary>
    [FieldOffset(0x8D0)]
    [Source("debug text \"FallTime\" (BC0280); BC3470 counts it up in the air")]
    public float FallTime;

    /// <summary>The character hangs in the air on another character.</summary>
    [FieldOffset(0x8D4)]
    [Source("BC3470 sets it when ChrStuckFallTime reaches 0.5")]
    public bool IsStuckOnChr;

    /// <summary>Seconds the character has hung on another character without falling.</summary>
    [FieldOffset(0x8D8)]
    [Source("debug text \"ChrStuckFallTime\" (BC0280)")]
    public FD4TimeTemplate_float ChrStuckFallTime;

    /// <summary>The character hangs in the air on the map.</summary>
    [FieldOffset(0x8E8)]
    [Source("BC3470 sets it when MapStuckFallTime reaches 10")]
    public bool IsStuckOnMap;

    /// <summary>Seconds the character has hung on the map without falling.</summary>
    [FieldOffset(0x8F0)]
    [Source("debug text \"MapStuckFallTime\" (BC0280)")]
    public FD4TimeTemplate_float MapStuckFallTime;

    /// <summary>Seconds without ground under the feet; 0 on the ground.</summary>
    [FieldOffset(0x900)]
    [Source("BC4598 counts it up while IsGrounded isn't set")]
    public float AirTime;

    /// <summary>Not named yet. Seen: passed as rdx to 94C490; set to 0.</summary>
    [FieldOffset(0x91C)]
    public uint Unk_91C;

    /// <summary>Not named yet. Seen: set to 1f.</summary>
    [FieldOffset(0x920)]
    public float Unk_920;

    /// <summary>Angle from which straw dummies slide down, in degrees.</summary>
    [FieldOffset(0x924)]
    [Source("debug text \"藁人形滑り降り角度\" (BC0280)")]
    public float DummySlideAngle;

    /// <summary>How the character moves: 0 on foot, 1 through the air (jump, hook flight, a fall of 1 second or more), 2 under water.</summary>
    [FieldOffset(0x928)]
    [Source("7E1E20 sets it each update; BC3470 chooses the update by it; HKS act 3002 ExecAirControl asks for 1, act 3011 SetUnderwater for 2")]
    public byte MovementMode;

    /// <summary>The capsule touches ground, which may be too steep to stand on.</summary>
    [FieldOffset(0x929)]
    [Source("BA86F0 forgets the ground material without it; BCE340 and BCE730 set it")]
    public bool HasGroundContact;

    /// <summary>Gravity doesn't act in this update.</summary>
    [FieldOffset(0x92A)]
    [Source("BCC420 sets it from the flags behind it, the movement mode and the throw")]
    public bool IsGravityOff;

    /// <summary>Gravity is switched off for the character.</summary>
    [FieldOffset(0x92B)]
    [Source("9F5450 sets it, called by EventChrEntity's 750390")]
    public bool IsGravityDisabled;

    /// <summary>The behaviour script switches gravity off.</summary>
    [FieldOffset(0x92D)]
    [Source("HKS act 107 SetUnableToFall (B3263C); BCC420 tests it")]
    public bool IsFallDisabledByScript;

    /// <summary>The body stays upright and only turns around the vertical axis.</summary>
    [FieldOffset(0x932)]
    [Source("HKS act 131 ShowFixedYAxisDirectionDisplay sets it; debug text (BC0280)")]
    public bool TurnsBodyAroundY;

    /// <summary>The movement direction only turns around the vertical axis.</summary>
    [FieldOffset(0x933)]
    [Source("debug text \"移動方向をY軸中心に回転するか\" (BC0280)")]
    public bool TurnsMovementAroundY;

    /// <summary>Keeps straw dummies from slipping through the ground.</summary>
    [FieldOffset(0x938)]
    [Source("debug text \"藁人形当たり抜け対策\" (BC0280)")]
    public bool PreventsDummyPassThrough;

    /// <summary>A jump from something that moves keeps its speed.</summary>
    [FieldOffset(0x939)]
    [Source("debug text \"乗り物ジャンプ慣性を有効\" (BC0280)")]
    public bool UsesVehicleJumpInertia;

    /// <summary>There is room to stand up.</summary>
    [FieldOffset(0x93A)]
    [Source("BC4CC0 looks for room with the standing capsule")]
    public bool CanStandUp;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+9C0; address passed as rcx to BBF160; address passed as rcx to BC3340.</summary>
    [FieldOffset(0x940)]
    public Vector4 Unk_940;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+9D0; copied to NS_SPRJ::ChrIns+1AF0 GroundAlpha; set to FFFFFFFFBF800000h.</summary>
    [FieldOffset(0x950)]
    public float Unk_950;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+9E0.</summary>
    [FieldOffset(0x960)]
    public Vector4 Unk_960;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+9F0.</summary>
    [FieldOffset(0x970)]
    public Vector4 Unk_970;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+A00.</summary>
    [FieldOffset(0x980)]
    public Vector4 Unk_980;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+A10; set to 0.</summary>
    [FieldOffset(0x990)]
    public byte Unk_990;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+A20.</summary>
    [FieldOffset(0x9A0)]
    public Vector4 Unk_9A0;

    /// <summary>Not named yet. Seen: copied to NS_SPRJ::SprjChrPhysicsModule+A30.</summary>
    [FieldOffset(0x9B0)]
    public Vector4 Unk_9B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt8).</summary>
    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    /// <summary>The character slides down a slope that is too steep.</summary>
    [FieldOffset(0xA48)]
    [Source("BC5290 and BCC390 set it when the slope is steeper than the limit; HasGroundContact without it means standing")]
    public bool IsSliding;

    /// <summary>Steep slopes make the character slide.</summary>
    [FieldOffset(0xA49)]
    [Source("debug text \"斜面で滑らせるか\" (BBFF70)")]
    public bool SlidesOnSlopes;

    /// <summary>The character touches a wall, which is any surface within 30 degrees of upright.</summary>
    [FieldOffset(0xA84)]
    [Source("BC3E40 stores it (called with +A80) for a contact whose normal has a height between -0.5 and 0.5; HKS env 2012 IsHitWall reads it")]
    public bool IsTouchingWall;

    /// <summary>Direction the touched wall faces, from the wall to the character.</summary>
    [FieldOffset(0xA90)]
    [Source("BC3E40 stores it; HKS env 3007 IsWallDirectionInput compares the stick with it")]
    public Vector4 WallNormal;

    /// <summary>Where the character touches the wall.</summary>
    [FieldOffset(0xAA0)]
    [Source("BC3E40 stores it")]
    public Vector4 WallContactPosition;

    /// <summary>What the wall belongs to: 0 the map, 1 an object, 7 nothing. Contacts of kind 2 do not count as a wall.</summary>
    [FieldOffset(0xAB0)]
    [Source("BC3E40 stores the kind of the owner; HKS env 2012 and 3007 leave 2 out")]
    public int WallOwnerType;

    /// <summary>The touched object can be used for a wall jump.</summary>
    [FieldOffset(0xAB4)]
    [Source("BC3E40 stores ObjectParam.isEnableWallJump of the object (870D70); HKS env 3020 IsTouchingWallJumpWall reads it")]
    public bool IsWallJumpObject;

    /// <summary>The touched part of the map can be used for a wall jump.</summary>
    [FieldOffset(0xAB5)]
    [Source("BC3E40 stores the opposite of 9BC230, which knows the parts that are left out; HKS env 3020 IsTouchingWallJumpWall reads it")]
    public bool IsWallJumpMap;

    /// <summary>Fall prevention holds the character back at a ledge.</summary>
    [FieldOffset(0xAC0)]
    [Source("HKS env 3030 IsFallPreventionAssistActive")]
    public bool IsFallPreventionActive;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xAC8)]
    public ulong Unk_AC8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    /// <summary>Largest radius of the ledge check of fall prevention, in metres.</summary>
    [FieldOffset(0xAE8)]
    [Source("debug text \"FallAssistMaxRadius\" (BC0280)")]
    public float FallAssistMaxRadius;

    /// <summary>Smallest radius of the ledge check of fall prevention, in metres.</summary>
    [FieldOffset(0xAEC)]
    [Source("debug text \"FallAssistMinRadius\" (BC0280)")]
    public float FallAssistMinRadius;

    /// <summary>Allocator of the OverlappingAssets list.</summary>
    [FieldOffset(0xB18)]
    [Source("DLVector: BBBD30 frees the buffer with it")]
    public nint OverlappingAssetsAllocator;

    /// <summary>First of the numbers (ints) of the objects the character overlaps.</summary>
    [FieldOffset(0xB20)]
    [Source("BC4390 adds the number of every object the capsule touches, once")]
    public nint OverlappingAssetsBegin;

    /// <summary>Address after the last OverlappingAssets entry.</summary>
    [FieldOffset(0xB28)]
    [Source("DLVector: end of the used entries")]
    public nint OverlappingAssetsEnd;

    /// <summary>Distance below which an object counts as overlapping.</summary>
    [FieldOffset(0xB38)]
    [Source("debug text \"Overwrap ObjHit Distance Limit\" (BC0280)")]
    public float OverlapDistanceLimit;

    /// <summary>Height of the capsule when standing.</summary>
    [FieldOffset(0xB6C)]
    [Source("BC4CC0 makes the standing capsule with it")]
    public float CapsuleHeight;

    /// <summary>Radius of the capsule when standing.</summary>
    [FieldOffset(0xB70)]
    [Source("BC4CC0 makes the standing capsule with it")]
    public float CapsuleRadius;

    /// <summary>Not named yet. Seen: passed as xmm0 to BC8290; address passed as r8 to BC8290; address passed as r8 to BB81B0.</summary>
    [FieldOffset(0xB78)]
    public ulong Unk_B78;

    /// <summary>Height of the capsule when crouching.</summary>
    [FieldOffset(0xB84)]
    [Source("BC4CC0 changes to it for IsCrouchCapsule")]
    public float CrouchCapsuleHeight;

    /// <summary>Radius of the capsule when crouching.</summary>
    [FieldOffset(0xB88)]
    [Source("BC4CC0 changes to it for IsCrouchCapsule")]
    public float CrouchCapsuleRadius;

    /// <summary>Not named yet. Seen: address passed as r8 to BC8290; passed as xmm0 to B271D0; set to 0.</summary>
    [FieldOffset(0xB90)]
    public ulong Unk_B90;

    /// <summary>Not named yet. Seen: address passed as rdx to BC8290.</summary>
    [FieldOffset(0xB9C)]
    public float Unk_B9C;

    /// <summary>Not named yet. Seen: returned by BBF740; set to 0.</summary>
    [FieldOffset(0xBA0)]
    public float Unk_BA0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 18h); shr 6; and 98h.</summary>
    [FieldOffset(0xBBC)]
    public byte Unk_BBC;

    /// <summary>Debug: draws the position of the first capsule.</summary>
    [FieldOffset(0xBC2)]
    [Source("debug text \"プロキシ位置描画\" (BC0280)")]
    public bool ShowProxyPosition;

    /// <summary>Debug: draws the position of the second capsule.</summary>
    [FieldOffset(0xBC3)]
    [Source("debug text \"追加プロキシ位置描画\" (BC0280)")]
    public bool ShowSecondProxyPosition;

    /// <summary>Debug: draws the direction the ground faces.</summary>
    [FieldOffset(0xBF0)]
    [Source("debug text \"Debug Draw Normal\" (BC0280)")]
    public bool DrawsNormal;

    /// <summary>Debug: draws the points fall prevention has found.</summary>
    [FieldOffset(0xBF1)]
    [Source("debug text \"DispFallAssistHits\" (BC0280)")]
    public bool ShowFallAssistHits;

    /// <summary>Debug: draws the radius of fall prevention.</summary>
    [FieldOffset(0xBF2)]
    [Source("debug text \"DispFallAssistRadius\" (BC0280)")]
    public bool ShowFallAssistRadius;

    /// <summary>VelocityChange may move the character.</summary>
    [FieldOffset(0xBF3)]
    [Source("BC3470 and BC4CC0 update VelocityChange only while it is set")]
    public bool UsesVelocityChange;

    /// <summary>How far the character has risen above LastGroundPosition since it left the ground, in metres and as a negative number; 0 if it only fell.</summary>
    [FieldOffset(0xBF4)]
    [Source("BC3470 keeps the smallest height of LastGroundPosition above the feet (BC3817) and sets 0 on the ground when it is below 0")]
    public float MinFallHeight;

    /// <summary>Debug: the last value of MinFallHeight below 0, kept after landing.</summary>
    [FieldOffset(0xBF8)]
    [Source("BC3470 stores it with MinFallHeight but never clears it; debug text \"落下高さ[m] (最小値)\" (BC8FD0)")]
    public float LastMinFallHeight;

    /// <summary>Debug: draws the check for room to stand up.</summary>
    [FieldOffset(0xBFC)]
    [Source("debug text \"立ち状態なれるか判定シェープ表示\" (BC0280)")]
    public bool ShowStandUpCheck;

    /// <summary>Ground material on which the character is shifted by OffsetFloorHeight.</summary>
    [FieldOffset(0xC04)]
    [Source("debug text \"offset floor material id\" (BC0280)")]
    public int OffsetFloorMaterialId;

    /// <summary>Height of that shift in metres.</summary>
    [FieldOffset(0xC08)]
    [Source("debug text \"offset hight\" (BC0280)")]
    public float OffsetFloorHeight;

    /// <summary>Slope from which the character slides down, in degrees.</summary>
    [FieldOffset(0xC0C)]
    [Source("debug text \"SlopeFallAngle\" (BC0280)")]
    public float SlopeFallAngle;

    /// <summary>Debug: draws the ground check before moving.</summary>
    [FieldOffset(0xC10)]
    [Source("debug text \"DispPreLandingCheck\" (BC0280)")]
    public bool ShowPreLandingCheck;

    /// <summary>Debug: draws the ground check after moving.</summary>
    [FieldOffset(0xC40)]
    [Source("debug text \"DispPostLandingCheck\" (BC0280)")]
    public bool ShowPostLandingCheck;

    /// <summary>Height the feet are pulled down by the check after moving, in metres.</summary>
    [FieldOffset(0xCA0)]
    [Source("debug text \"PostLandingCheckAdsorbHeight\" (BC0280)")]
    public float PostLandingSnapHeight;

    /// <summary>Debug: draws the radius check of the ground.</summary>
    [FieldOffset(0xCA4)]
    [Source("debug text \"DispValidLandingRadiusCheck\" (BC0280)")]
    public bool ShowValidLandingRadius;

    /// <summary>The slope check only counts in the air.</summary>
    [FieldOffset(0xD00)]
    [Source("debug text \"SlopeFallOnlyInAir\" (BC0280)")]
    public bool SlidesOnlyInAir;

    /// <summary>Debug: draws the check for a ceiling.</summary>
    [FieldOffset(0xD01)]
    [Source("debug text \"DispSphereCast\" of the roof check (BC0280)")]
    public bool ShowRoofSphereCast;

    /// <summary>Debug: draws where the check has touched a ceiling.</summary>
    [FieldOffset(0xD50)]
    [Source("debug text \"DispSphereCastHitPosition\" (BC0280)")]
    public bool ShowRoofHitPosition;

    /// <summary>Allocator of the RoofHits list.</summary>
    [FieldOffset(0xD58)]
    [Source("DLVector: BBBD30 frees the buffer with it")]
    public nint RoofHitsAllocator;

    /// <summary>Debug: first of the points where the check has touched something.</summary>
    [FieldOffset(0xD60)]
    [Source("BC8430 adds points of 12 bytes only while ShowRoofHitPosition is set")]
    public nint RoofHitsBegin;

    /// <summary>Address after the last RoofHits entry.</summary>
    [FieldOffset(0xD68)]
    [Source("DLVector: end of the used entries")]
    public nint RoofHitsEnd;

    /// <summary>Address after the last RoofHits entry there is room for.</summary>
    [FieldOffset(0xD70)]
    [Source("DLVector: end of the buffer")]
    public nint RoofHitsCapacityEnd;

    /// <summary>Debug: draws the angle under water.</summary>
    [FieldOffset(0xD78)]
    [Source("debug text \"DispDivingAngle\" (BC0280)")]
    public bool ShowDivingAngle;

    /// <summary>Debug: prints the objects the character overlaps.</summary>
    [FieldOffset(0xD80)]
    [Source("debug text \"Disp Overwrap ObjHit Info\" (BC0280)")]
    public bool ShowOverlapInfo;

    /// <summary>Distance to the nearest object, below 0 when the capsule is inside it; 1 is none.</summary>
    [FieldOffset(0xD84)]
    [Source("debug text \"Overwrap ObjHit Distance\" (BC0280); BC4390 keeps the smallest")]
    public float OverlapDistance;
}
