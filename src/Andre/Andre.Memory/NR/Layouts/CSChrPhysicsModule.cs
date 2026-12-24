using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPhysicsModule</summary>
[GameClass("CS::CSChrPhysicsModule", Vtable = 0x2C13720, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct CSChrPhysicsModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x92)] public byte Unk_92;
    [FieldOffset(0x93)] [Source("state machine 201 着地しているか")] public byte IsGrounded;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1B8)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x1E5)] [Source("state machine 248 本当に着地しているか")] public byte IsTrulyGrounded;
    [FieldOffset(0x250)] public ulong Unk_250;
    [FieldOffset(0x2C0)] [Source("state machine 2012 壁に当たっているか")] public byte IsTouchingWall;
    [FieldOffset(0x334)] public byte Unk_334;
    [FieldOffset(0x370)] public ulong Unk_370;
    [FieldOffset(0x378)] public ulong Unk_378;
    [FieldOffset(0x3A0)] public ulong Unk_3A0;
    [FieldOffset(0x3D0)] public ulong Unk_3D0;
    [FieldOffset(0x400)] public CSChrPhysicsVelocityChange ChrPhysicsVelocityChange;
    [FieldOffset(0x518)] public ulong Unk_518;
}
