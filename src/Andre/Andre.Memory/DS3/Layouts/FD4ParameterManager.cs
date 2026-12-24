using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4ParameterManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParameterManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FD4ParameterManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
