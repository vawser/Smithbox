using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DmgHitRecordMan. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DmgHitRecordMan")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public DmgHitRecordMan_18* Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
