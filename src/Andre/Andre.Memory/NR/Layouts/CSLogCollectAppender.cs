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

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rdx to 730DB98.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: points to an object: reads its +8 (UInt64); address passed as rcx to 730DB98.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;
}
