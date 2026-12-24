using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4ParamNametdfRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4ParamNametdfRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct FD4ParamNametdfRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;
}
