using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FpoRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FpoRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct FpoRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
