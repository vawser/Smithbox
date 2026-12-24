using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSDrawGroupDebugManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDrawGroupDebugManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x127)]
public unsafe struct CSDrawGroupDebugManager
{
    [FieldOffset(0x125)]
    public byte Unk_125;

    [FieldOffset(0x126)]
    public byte Unk_126;
}
