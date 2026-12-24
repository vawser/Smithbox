using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4ReportSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ReportSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct FD4ReportSystem
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
