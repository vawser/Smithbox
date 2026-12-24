using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4HkRumblebndRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4HkRumblebndRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct FD4HkRumblebndRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
