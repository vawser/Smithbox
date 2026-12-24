using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHkAiNvvRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHkAiNvvRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSHkAiNvvRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
