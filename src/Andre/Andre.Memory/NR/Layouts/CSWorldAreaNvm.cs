using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldAreaNvm. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldAreaNvm", Vtable = 0x2C9C2C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldAreaNvm
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
