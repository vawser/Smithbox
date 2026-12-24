using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4ParamRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParamRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4ParamRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
