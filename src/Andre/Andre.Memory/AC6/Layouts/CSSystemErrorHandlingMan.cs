using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSSystemErrorHandlingMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSSystemErrorHandlingMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct CSSystemErrorHandlingMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
