using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>CSHkBehAnimEndAdapter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHkBehAnimEndAdapter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSHkBehAnimEndAdapter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
