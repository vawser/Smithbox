using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSMemory. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSMemory")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B1)]
public unsafe struct CSMemory
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public CSMemory_8* Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public nint Unk_20;

    [FieldOffset(0x38)]
    public nint Unk_38;

    [FieldOffset(0x2B0)]
    public byte Unk_2B0;
}
