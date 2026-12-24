using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSPanic. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSPanic")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSPanic
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
