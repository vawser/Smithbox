using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldMapMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldMapMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C2D)]
public unsafe struct WorldMapMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x60)]
    public int Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x6C00)]
    public ulong Unk_6C00;

    [FieldOffset(0x6C18)]
    public ulong Unk_6C18;

    [FieldOffset(0x6C20)]
    public ulong Unk_6C20;

    [FieldOffset(0x6C28)]
    public float Unk_6C28;

    [FieldOffset(0x6C2C)]
    public byte Unk_6C2C;
}
