using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>AnimThreadMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AnimThreadMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct AnimThreadMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;
}
