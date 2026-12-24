using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWordChecker. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWordChecker")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSWordChecker
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
