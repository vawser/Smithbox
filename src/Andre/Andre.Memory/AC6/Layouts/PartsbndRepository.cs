using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>PartsbndRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("PartsbndRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct PartsbndRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
