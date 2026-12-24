using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsVelocityChange. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSChrPhysicsVelocityChange", Vtable = 0x2A86140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct CSChrPhysicsVelocityChange
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint EasingValue;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x40)]
    public nint EasingValue_40;

    [FieldOffset(0x88)]
    public CSChrPhysicsHomingTargetHolder ChrPhysicsHomingTargetHolder;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint EasingValue_E0;

    /// <summary>vtable of an embedded NS_SPRJ::CSEasingValue, whose own fields aren't traced</summary>
    [FieldOffset(0x108)]
    public nint EasingValue_108;

    [FieldOffset(0x150)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x178)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_178;

    [FieldOffset(0x208)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_208;

    [FieldOffset(0x230)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_230;

    [FieldOffset(0x308)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_308;

    [FieldOffset(0x330)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_330;

    [FieldOffset(0x400)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_400;

    [FieldOffset(0x428)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_428;

    [FieldOffset(0x520)]
    public ulong Unk_520;

    [FieldOffset(0x528)]
    public ulong Unk_528;

    [FieldOffset(0x548)]
    public ulong Unk_548;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
