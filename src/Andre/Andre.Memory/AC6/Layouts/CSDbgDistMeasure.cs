using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSDbgDistMeasure. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSDbgDistMeasure")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1)]
public unsafe struct CSDbgDistMeasure
{
    [FieldOffset(0x0)]
    public byte Unk_0;
}
