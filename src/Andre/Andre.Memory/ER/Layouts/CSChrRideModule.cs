using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrRideModule. Riding: the mount of a rider, or the rider of a mount</summary>
[GameClass("CS::CSChrRideModule", Vtable = 0x2A3F098, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct CSChrRideModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public CSRideNode* RideNode;

    /// <summary>Mount the character could get on.</summary>
    [FieldOffset(0x18)]
    [Source("function 474940 finds it")]
    public ChrIns* RideTarget;

    /// <summary>RideParam row for RideTarget.</summary>
    [FieldOffset(0x20)]
    [Source("function 474940 finds it together with RideTarget")]
    public int RideParamId;

    /// <summary>On a mount: handle of the character whose AI has reserved it; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("function 475290 stores the handle of the character whose AI script called ReserveRide for this mount; refused while it isn't -1")]
    public ulong ReservedRiderHandle;

    /// <summary>The character can ride or be ridden, so the module is updated.</summary>
    [FieldOffset(0x31)]
    [Source("function 473AC0 sets it when RideParam names the character as rider or mount; update 475CE0 does nothing without it")]
    public bool IsRideEnabled;

    /// <summary>The behaviour script asks to get on a mount nearby; cleared once handled.</summary>
    [FieldOffset(0x32)]
    [Source("behaviour script act 3000 Mounting sets it (475180); 475CE0 then finds RideTarget and gets on")]
    public bool IsMountRequested;

    [FieldOffset(0x33)]
    [Source("state machine 502 馬か")]
    public byte IsMount;

    /// <summary>Transform that stands for the character while it rides, for instance for the camera and the AI's sight.</summary>
    [FieldOffset(0x40)]
    [Source("functions 474CC0 and 474D20 give out its position and the opposite of its X axis, which 3F0FE0 and 3F5F80 use instead of the character's own while it rides; 475BE0 moves its last row with the origin of the world")]
    public Matrix4x4 RideTransform;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addps CS::CSChrRideModule+B0).</summary>
    [FieldOffset(0xB0)]
    public Vector4 Unk_B0;

    [FieldOffset(0xD0)]
    public float Unk_D0;

    [FieldOffset(0xD4)]
    public float Unk_D4;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrRideModule+D8).</summary>
    [FieldOffset(0xD8)]
    public float Unk_D8;

    [FieldOffset(0xDC)]
    public float Unk_DC;

    /// <summary>On a rider: position of the mount.</summary>
    [FieldOffset(0xE0)]
    [Source("update 475CE0 has 45E9F0 copy Position of the mount's physics module; 475BE0 moves it with the world's origin")]
    public Vector4 MountPosition;

    /// <summary>On a rider: rotation of the mount.</summary>
    [FieldOffset(0xF0)]
    [Source("update 475CE0 has 45E9F0 copy the CapsuleRotation of the mount's physics module, turned to the axes of the model")]
    public Quaternion MountRotation;

    /// <summary>On a rider: speed of the mount.</summary>
    [FieldOffset(0x100)]
    [Source("update 475CE0 has 45E9F0 copy the speed that the mount's character proxy gives")]
    public Vector4 MountVelocity;

    [FieldOffset(0x110)]
    [Source("state machine 530 馬のダメージレベル取得")]
    public byte MountDamageLevel;

    [FieldOffset(0x114)]
    [Source("state machine 531 馬のガードレベル取得")]
    public uint MountGuardLevel;

    [FieldOffset(0x118)]
    [Source("state machine 532 馬の攻撃方向取得")]
    public byte MountAttackDirection;

    [FieldOffset(0x11C)]
    [Source("state machine 533 馬が食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")]
    public ulong MountLastDamageDirection;

    [FieldOffset(0x124)]
    [Source("state machine 534 馬が食らったダメージタイプを取得")]
    public uint MountLastDamageType;

    [FieldOffset(0x128)]
    [Source("state machine 535 馬が少しでもダメージを食らったか")]
    public byte MountWasHit;

    [FieldOffset(0x129)]
    [Source("state machine 542 馬の物理属性を取得")]
    public byte MountPhysicalAttribute;

    [FieldOffset(0x12A)]
    [Source("state machine 543 馬の特殊属性を取得")]
    public byte MountSpecialAttribute;

    [FieldOffset(0x12C)]
    [Source("state machine 545 馬のHP取得")]
    public int MountHp;

    [FieldOffset(0x130)]
    [Source("state machine 538 騎乗_落下した高さを取得")]
    public float MountFallHeight;

    [FieldOffset(0x134)]
    [Source("state machine 539 騎乗_着地しているか")]
    public byte IsMountGrounded;

    [FieldOffset(0x135)]
    [Source("state machine 540 騎乗_本当に着地しているか")]
    public byte IsMountTrulyGrounded;

    [FieldOffset(0x136)]
    [Source("state machine 537 騎乗_落下しているか")]
    public byte IsMountFalling;

    /// <summary>The mount is on a slope that it slides down.</summary>
    [FieldOffset(0x137)]
    [Source("function 3F4A20 answers it for the mount, the test behind env 317 IsSlope")]
    public bool IsMountOnSlope;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4768A0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: used in sub with CS::CSChrRideModule+158; tested for 0; set to 0.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: sub CS::CSChrRideModule+148; set to 0.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>The animation has just begun to move the rider onto the mount.</summary>
    [FieldOffset(0x161)]
    [Source("time act event 906 (42C310) stores here through 475670 whether the event began in this frame; 475720 clears it with 162 when the rider becomes attached")]
    public bool IsAttachStarted;

    /// <summary>The animation is moving the rider onto the mount in this frame.</summary>
    [FieldOffset(0x162)]
    [Source("function 475670 sets it when time act event 906 runs")]
    public bool IsAttachEventActive;

    /// <summary>On a rider: the mount moves bones by its bone move module.</summary>
    [FieldOffset(0x163)]
    [Source("update 475CE0 copies 4326E0 of the mount's bone move module, true with a bit in ActiveEntryMask; 475720 clears it on detaching")]
    public bool HasMountBoneMove;

    /// <summary>1 while the character is in an area where riding is forbidden, 0 outside; -1 when not set.</summary>
    [FieldOffset(0x165)]
    [Source("function 4756D0 sets it to 0 or 1; 474F50 answers env 548 InNoRidingArea from it unless the byte at 1A3 or NoRidingAreaOverride decides")]
    public sbyte NoRidingAreaState;

    /// <summary>Fixed answer to whether riding is forbidden here; -1 is none.</summary>
    [FieldOffset(0x166)]
    [Source("function 474F50 answers with it instead of NoRidingAreaState unless it is negative")]
    public sbyte NoRidingAreaOverride;

    /// <summary>How far the rider has been moved onto the mount, 0 to 1.</summary>
    [FieldOffset(0x168)]
    [Source("time act event 906 stores the share of the event that has passed through 475670")]
    public float AttachEventProgress;

    /// <summary>Not named yet. Seen: returned by 474D10; asked for through 474D10 by 41B3D0.</summary>
    [FieldOffset(0x16C)]
    public float Unk_16C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 476940.</summary>
    [FieldOffset(0x178)]
    public ulong Unk_178;

    /// <summary>Not named yet. Seen: used in sub with CS::CSChrRideModule+190; tested for 0; set to 0.</summary>
    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Not named yet. Seen: sub CS::CSChrRideModule+180; set to 0.</summary>
    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Damage animation type used for the knockback of a rider; -1 is none.</summary>
    [FieldOffset(0x198)]
    [Source("handed to the knockback module as its damage animation type")]
    public int KnockBackDamageType;

    [FieldOffset(0x19C)]
    [Source("state machine 363 PCが馬の一定範囲にいるか")]
    public byte IsPlayerNearMount;

    /// <summary>The rider should be attached to the mount at the next update.</summary>
    [FieldOffset(0x19E)]
    [Source("update 475CE0 calls 475720 with 1 for it, as time act event 900 does, and clears it")]
    public bool IsAttachRequested;

    /// <summary>The rider should be detached from the mount at the next update.</summary>
    [FieldOffset(0x19F)]
    [Source("update 475CE0 calls 475720 with 0 for it, as time act event 900 does with its argument off, and clears it")]
    public bool IsDetachRequested;

    /// <summary>The rider must get off now.</summary>
    [FieldOffset(0x1A0)]
    [Source("function 4751B0 sets it")]
    public bool IsDismountForced;

    /// <summary>A ride may start.</summary>
    [FieldOffset(0x1A1)]
    [Source("function 4751C0 starts no ride and 475990 goes on with none without it; starts as true")]
    public bool CanRide;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x1A2)]
    public byte Unk_1A2;

    /// <summary>Answer to "is this a no-riding area" that comes before all others; 0 no, 1 yes, -1 not set.</summary>
    [FieldOffset(0x1A3)]
    [Source("function 474F50 takes it before NoRidingAreaOverride and NoRidingAreaState when it is not negative")]
    public sbyte NoRidingAreaForced;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 116780.</summary>
    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;
}
