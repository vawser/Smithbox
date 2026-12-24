using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSLogCollectAppender. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLogCollectAppender", Vtable = 0x2CD9278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x150)]
public unsafe struct CSLogCollectAppender
{
    [FieldOffset(0x0)]
    public DLFileAppender Base;

    [FieldOffset(0x100)]
    public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;
}
