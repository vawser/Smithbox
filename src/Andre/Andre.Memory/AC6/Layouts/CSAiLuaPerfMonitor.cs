using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSAiLuaPerfMonitor. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSAiLuaPerfMonitor")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSAiLuaPerfMonitor
{
    [FieldOffset(0x0)]
    public float Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
