using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFile. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFile")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFile
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
