using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>AnimThreadMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("AnimThreadMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1)]
public unsafe struct AnimThreadMan
{
    [FieldOffset(0x0)]
    public byte Unk_0;
}
