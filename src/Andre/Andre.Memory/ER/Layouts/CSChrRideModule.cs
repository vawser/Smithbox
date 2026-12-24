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

    [FieldOffset(0x31)]
    public byte Unk_31;

    /// <summary>The behaviour script asks to get on a mount nearby; cleared once handled.</summary>
    [FieldOffset(0x32)]
    [Source("behaviour script act 3000 Mounting sets it (475180); 475CE0 then finds RideTarget and gets on")]
    public bool IsMountRequested;

    [FieldOffset(0x33)]
    [Source("state machine 502 馬か")]
    public byte IsMount;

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

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>1 while the character is in an area where riding is forbidden, 0 outside; -1 when not set.</summary>
    [FieldOffset(0x165)]
    [Source("function 4756D0 sets it to 0 or 1; 474F50 answers env 548 InNoRidingArea from it unless the byte at 1A3 or NoRidingAreaOverride decides")]
    public sbyte NoRidingAreaState;

    /// <summary>Fixed answer to whether riding is forbidden here; -1 is none.</summary>
    [FieldOffset(0x166)]
    [Source("function 474F50 answers with it instead of NoRidingAreaState unless it is negative")]
    public sbyte NoRidingAreaOverride;

    [FieldOffset(0x178)]
    public ulong Unk_178;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    /// <summary>Damage animation type used for the knockback of a rider; -1 is none.</summary>
    [FieldOffset(0x198)]
    [Source("handed to the knockback module as its damage animation type")]
    public int KnockBackDamageType;

    [FieldOffset(0x19C)]
    [Source("state machine 363 PCが馬の一定範囲にいるか")]
    public byte IsPlayerNearMount;

    /// <summary>The rider must get off now.</summary>
    [FieldOffset(0x1A0)]
    [Source("function 4751B0 sets it")]
    public bool IsDismountForced;

    [FieldOffset(0x1B0)]
    public ulong Unk_1B0;

    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;
}
