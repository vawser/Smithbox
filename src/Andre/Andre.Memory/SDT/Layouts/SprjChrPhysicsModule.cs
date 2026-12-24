using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrPhysicsModule</summary>
[GameClass("NS_SPRJ::SprjChrPhysicsModule", Vtable = 0x2A89040, Size = 0xDB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDB0)]
public unsafe struct SprjChrPhysicsModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::SprjChrPhysicsMapHitEvent, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint ChrPhysicsMapHitEvent;

    [FieldOffset(0xA2)]
    [Source("state machine 201 着地しているか")]
    public byte IsGrounded;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x1C0)]
    public CSChrPhysicsVelocityChange ChrPhysicsVelocityChange;

    [FieldOffset(0x790)]
    public CSEasingDiffValue EasingDiffValue;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x7D0)]
    public nint EasingValue;

    [FieldOffset(0x820)]
    public ulong Unk_820;

    [FieldOffset(0x828)]
    public ulong Unk_828;

    [FieldOffset(0x8D8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x928)]
    public byte Unk_928;

    [FieldOffset(0x929)]
    public byte Unk_929;

    [FieldOffset(0x940)]
    public Vector4 Unk_940;

    [FieldOffset(0x950)]
    public uint Unk_950;

    [FieldOffset(0xA48)]
    public byte Unk_A48;

    [FieldOffset(0xAC8)]
    public ulong Unk_AC8;

    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    [FieldOffset(0xB18)]
    public ulong Unk_B18;

    [FieldOffset(0xB20)]
    public ulong Unk_B20;

    [FieldOffset(0xB28)]
    public ulong Unk_B28;

    [FieldOffset(0xBBC)]
    public byte Unk_BBC;

    [FieldOffset(0xD58)]
    public ulong Unk_D58;

    [FieldOffset(0xD60)]
    public ulong Unk_D60;
}
