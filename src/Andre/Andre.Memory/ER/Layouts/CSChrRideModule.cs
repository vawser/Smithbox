using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrRideModule</summary>
[GameClass("CS::CSChrRideModule", Vtable = 0x2A3F098, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct CSChrRideModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public CSRideNode* RideNode;
    [FieldOffset(0x31)] public byte Unk_31;
    [FieldOffset(0x33)] [Source("state machine 502 馬か")] public byte IsMount;
    [FieldOffset(0x110)] [Source("state machine 530 馬のダメージレベル取得")] public byte MountDamageLevel;
    [FieldOffset(0x114)] [Source("state machine 531 馬のガードレベル取得")] public uint MountGuardLevel;
    [FieldOffset(0x118)] [Source("state machine 532 馬の攻撃方向取得")] public byte MountAttackDirection;
    [FieldOffset(0x11C)] [Source("state machine 533 馬が食らったダメージ方向を取得; 8 bytes read as one, encoding not traced")] public ulong MountLastDamageDirection;
    [FieldOffset(0x124)] [Source("state machine 534 馬が食らったダメージタイプを取得")] public uint MountLastDamageType;
    [FieldOffset(0x128)] [Source("state machine 535 馬が少しでもダメージを食らったか")] public byte MountWasHit;
    [FieldOffset(0x129)] [Source("state machine 542 馬の物理属性を取得")] public byte MountPhysicalAttribute;
    [FieldOffset(0x12A)] [Source("state machine 543 馬の特殊属性を取得")] public byte MountSpecialAttribute;
    [FieldOffset(0x12C)] [Source("state machine 545 馬のHP取得")] public int MountHp;
    [FieldOffset(0x130)] [Source("state machine 538 騎乗_落下した高さを取得")] public float MountFallHeight;
    [FieldOffset(0x134)] [Source("state machine 539 騎乗_着地しているか")] public byte IsMountGrounded;
    [FieldOffset(0x135)] [Source("state machine 540 騎乗_本当に着地しているか")] public byte IsMountTrulyGrounded;
    [FieldOffset(0x136)] [Source("state machine 537 騎乗_落下しているか")] public byte IsMountFalling;
    [FieldOffset(0x140)] public ulong Unk_140;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x19C)] [Source("state machine 363 PCが馬の一定範囲にいるか")] public byte IsPlayerNearMount;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1D0)] public ulong Unk_1D0;
}
