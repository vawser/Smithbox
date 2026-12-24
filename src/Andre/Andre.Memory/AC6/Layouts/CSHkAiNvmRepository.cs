using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSHkAiNvmRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSHkAiNvmRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct CSHkAiNvmRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
