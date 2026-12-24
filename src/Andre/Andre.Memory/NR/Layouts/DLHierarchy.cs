using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLHierarchy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLLG::DLHierarchy")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct DLHierarchy
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
