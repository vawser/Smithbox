using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldSfxMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldSfxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3275)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x3120)]
    public ulong Unk_3120;

    [FieldOffset(0x3270)]
    public int Unk_3270;

    [FieldOffset(0x3274)]
    public byte Unk_3274;
}
