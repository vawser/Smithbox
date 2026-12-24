using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSBlockPlayerList. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSBlockPlayerList")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSBlockPlayerList
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
