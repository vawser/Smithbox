using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPhysicsAppendData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPhysicsAppendData", Vtable = 0x2C9EC58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSPhysicsAppendData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
