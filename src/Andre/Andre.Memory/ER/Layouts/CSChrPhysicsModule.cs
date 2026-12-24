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

    /// <summary>Havok collision filter of the character.</summary>
    [FieldOffset(0xC8)]
    [Source("passed as the filter of the ground tests 468B20 and 4612C0")]
    public uint CollisionFilter;

    /// <summary>How far below the feet the character still sticks to the ground.</summary>
    [FieldOffset(0x104)]
    [Source("468B20 accepts ground up to this far below; 460AA0 sets it")]
    public float GroundSnapDistance;

    /// <summary>Replaces GroundSnapDistance for one update; -1 is off.</summary>
    [FieldOffset(0x108)]
    [Source("468B20 uses it instead of GroundSnapDistance when it is 0 or more; time act event 0 sets 0.1")]
    public float GroundSnapOverride;

    /// <summary>Height correction that puts the feet on the ground.</summary>
    [FieldOffset(0x10C)]
    [Source("468B20 computes it, 467990 adds it to the height")]
    public float GroundOffset;

    /// <summary>Last position before the character left the ground; the fall height is measured from it.</summary>
    [FieldOffset(0x150)]
    [Source("getter 44E320 (state machine 224 GetFallHeight) subtracts the current height from its height")]
    public Vector4 FallStartPosition;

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

    /// <summary>Multiplier on gravity for this update.</summary>
    [FieldOffset(0x1CC)]
    [Source("update 467360 multiplies the fall by it; time act event 300 sets it, each update resets it to 1")]
    public float GravityRate;

    [FieldOffset(0x1D1)]
    [Source("state machine 248 本当に着地しているか")]
    public byte IsTrulyGrounded;

    /// <summary>The character doesn't fall.</summary>
    [FieldOffset(0x1D2)]
    [Source("function 467210 sets it from the requests below, for flying and for ladders")]
    public bool IsGravityDisabled;

    /// <summary>The animation or a throw turns gravity off.</summary>
    [FieldOffset(0x1D5)]
    [Source("time act event 0 type 27 and the throw code set it, 467210 reads it")]
    public bool IsGravityDisabledByAnim;

    /// <summary>The behaviour script turns gravity off.</summary>
    [FieldOffset(0x1D6)]
    [Source("behaviour script act 107 SetUnableToFall")]
    public bool IsUnableToFall;

    /// <summary>A flying character is subject to gravity.</summary>
    [FieldOffset(0x1D9)]
    [Source("time act event 0 type 38 sets it; 467210 and 460AA0 then treat a flying character as a walking one")]
    public bool IsFlyingSuspended;

    [FieldOffset(0x240)]
    public ulong Unk_240;

    [FieldOffset(0x2B0)]
    [Source("state machine 2012 壁に当たっているか")]
    public byte IsTouchingWall;

    /// <summary>Steepest ground, in radians, on which the character can stand.</summary>
    [FieldOffset(0x314)]
    [Source("468B20 and 467360 compare the ground's angle with it")]
    public float MaxSlopeAngle;

    [FieldOffset(0x320)]
    public byte Unk_320;

    /// <summary>Height of CharacterProxy.</summary>
    [FieldOffset(0x330)]
    [Source("45F000 creates CharacterProxy with it")]
    public float ProxyHeight;

    /// <summary>Radius of CharacterProxy.</summary>
    [FieldOffset(0x334)]
    [Source("45F000 creates CharacterProxy with it")]
    public float ProxyRadius;

    /// <summary>Height of the collision capsule.</summary>
    [FieldOffset(0x340)]
    [Source("getter 45E670; 464BD0 builds the capsule from it")]
    public float CapsuleHeight;

    /// <summary>Radius of the collision capsule.</summary>
    [FieldOffset(0x344)]
    [Source("getter 45E680; 464BD0 builds the capsule from it")]
    public float CapsuleRadius;

    [FieldOffset(0x360)]
    public ulong Unk_360;

    [FieldOffset(0x368)]
    public ulong Unk_368;

    /// <summary>How the character moves in this update: 1 not at all, 2 with full collision, 3 with the simple proxy move, 4 and 5 with the ground test only, 6 in an AI jump.</summary>
    [FieldOffset(0x388)]
    [Source("update 4614F0 picks the kind of movement by it")]
    public int UpdateMode;

    [FieldOffset(0x390)]
    public ulong Unk_390;

    [FieldOffset(0x3B0)]
    public ulong Unk_3B0;

    [FieldOffset(0x400)]
    public ulong Unk_400;
}
