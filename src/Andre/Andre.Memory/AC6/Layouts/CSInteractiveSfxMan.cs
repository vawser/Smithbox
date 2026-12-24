using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSInteractiveSfxMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSInteractiveSfxMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2009)]
public unsafe struct CSInteractiveSfxMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x2008)]
    public byte Unk_2008;
}
