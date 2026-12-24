using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSTask. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSTask")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSTask
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
