using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjChrPhysicsModule</summary>
[GameClass("NS_SPRJ::SprjChrPhysicsModule", Vtable = 0x289C1B0, Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct SprjChrPhysicsModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded NS_SPRJ::SprjChrPhysicsMapHitEvent, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint ChrPhysicsMapHitEvent;

    [FieldOffset(0xA2)]
    [Source("state machine 201 着地しているか")]
    public byte IsGrounded;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0x1D9)]
    public byte Unk_1D9;

    [FieldOffset(0x1F0)]
    public uint Unk_1F0;

    [FieldOffset(0x1F4)]
    public uint Unk_1F4;

    [FieldOffset(0x2D8)]
    public byte Unk_2D8;

    [FieldOffset(0x310)]
    [Source("state machine 2012 壁に当たっているか")]
    public byte IsTouchingWall;

    [FieldOffset(0x38C)]
    public byte Unk_38C;
}
