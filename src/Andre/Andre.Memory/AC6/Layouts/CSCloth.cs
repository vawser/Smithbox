using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSCloth. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSCloth")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSCloth
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x4C)]
    public uint Unk_4C;
}
