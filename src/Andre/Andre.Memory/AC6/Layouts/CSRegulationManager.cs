using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSRegulationManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSRegulationManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x64)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x54)]
    public byte Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x60)]
    public uint Unk_60;
}
