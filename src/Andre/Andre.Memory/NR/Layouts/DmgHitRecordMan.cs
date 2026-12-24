using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::DmgHitRecordManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::DmgHitRecordManImp", Vtable = 0x2C1C328)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct DmgHitRecordMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public DmgHitRecordMan_18* Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public DLNonCopyable DLNonCopyable;
}
