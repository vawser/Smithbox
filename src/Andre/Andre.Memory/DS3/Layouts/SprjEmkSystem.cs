using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>SprjEmkSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("SprjEmkSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjEmkSystem
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public SprjEmkEventIns* EmkEventIns;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
