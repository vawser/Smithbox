using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>MsgRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("MsgRepository")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct MsgRepository
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
