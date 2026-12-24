using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLIO::DLFileOutputStream. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLIO::DLFileOutputStream")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;
}
