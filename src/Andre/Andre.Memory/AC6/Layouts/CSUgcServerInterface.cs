using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSUgcServerInterface. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSUgcServerInterface")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct CSUgcServerInterface
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
