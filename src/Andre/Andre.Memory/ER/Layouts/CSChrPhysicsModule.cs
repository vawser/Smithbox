using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrPhysicsModule</summary>
[GameClass("CS::CSChrPhysicsModule", Vtable = 0x2A3E890, Size = 0x420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x420)]
public unsafe struct CSChrPhysicsModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x92)] public byte Unk_92;
    [FieldOffset(0x93)] [Source("state machine 201 着地しているか")] public byte IsGrounded;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1A8)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x1D1)] [Source("state machine 248 本当に着地しているか")] public byte IsTrulyGrounded;
    [FieldOffset(0x240)] public ulong Unk_240;
    [FieldOffset(0x2B0)] [Source("state machine 2012 壁に当たっているか")] public byte IsTouchingWall;
    [FieldOffset(0x320)] public byte Unk_320;
    [FieldOffset(0x360)] public ulong Unk_360;
    [FieldOffset(0x368)] public ulong Unk_368;
    [FieldOffset(0x390)] public ulong Unk_390;
    [FieldOffset(0x3B0)] public ulong Unk_3B0;
    [FieldOffset(0x400)] public ulong Unk_400;
}
