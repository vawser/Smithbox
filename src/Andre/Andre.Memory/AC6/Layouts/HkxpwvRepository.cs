using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>HkxpwvRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("HkxpwvRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct HkxpwvRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
