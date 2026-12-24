using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldGridAreaNvm. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldGridAreaNvm", Vtable = 0x2B91EE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSWorldGridAreaNvm
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
