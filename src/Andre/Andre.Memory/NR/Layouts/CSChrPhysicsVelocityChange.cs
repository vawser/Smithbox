using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPhysicsVelocityChange. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrPhysicsVelocityChange", Vtable = 0x2C13840)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSChrPhysicsVelocityChange
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
