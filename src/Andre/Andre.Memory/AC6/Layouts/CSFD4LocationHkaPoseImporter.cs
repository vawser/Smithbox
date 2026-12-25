using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4LocationHkaPoseImporter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSFD4LocationHkaPoseImporter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSFD4LocationHkaPoseImporter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
