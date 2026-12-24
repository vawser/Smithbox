using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSFD4RumbleHkManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSFD4RumbleHkManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4RumbleHkManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
