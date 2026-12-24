using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FD4RemoHkxRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4RemoHkxRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct FD4RemoHkxRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
