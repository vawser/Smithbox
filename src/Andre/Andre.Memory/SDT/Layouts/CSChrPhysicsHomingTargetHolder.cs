using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrPhysicsHomingTargetHolder. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSChrPhysicsHomingTargetHolder", Vtable = 0x2A87ED8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrPhysicsHomingTargetHolder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;
}
