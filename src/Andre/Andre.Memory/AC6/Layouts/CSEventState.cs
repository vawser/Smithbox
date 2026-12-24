using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSEventState. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSEventState")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x36)]
public unsafe struct CSEventState
{
    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public byte Unk_30;

    [FieldOffset(0x33)]
    public byte Unk_33;

    [FieldOffset(0x34)]
    public ushort Unk_34;
}
