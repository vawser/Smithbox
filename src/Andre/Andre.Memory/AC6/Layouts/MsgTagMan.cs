using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MsgTagMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MsgTagMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct MsgTagMan
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x238)]
    public ulong Unk_238;

    [FieldOffset(0x2B0)]
    public ulong Unk_2B0;
}
