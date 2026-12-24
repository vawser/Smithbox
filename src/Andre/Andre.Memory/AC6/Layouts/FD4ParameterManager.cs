using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4ParameterManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParameterManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct FD4ParameterManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
