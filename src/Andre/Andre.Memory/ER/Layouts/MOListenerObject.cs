using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLMOW::MOListenerObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLMOW::MOListenerObject", Vtable = 0x3147FA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x45)]
public unsafe struct MOListenerObject
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public byte Unk_44;
}
