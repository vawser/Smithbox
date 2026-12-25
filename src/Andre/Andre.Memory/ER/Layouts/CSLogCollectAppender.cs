using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSLogCollectAppender</summary>
[GameClass("CS::CSLogCollectAppender", Vtable = 0x2BFAA98, Size = 0x160)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSLogCollectAppender
{
    [FieldOffset(0x0)]
    public DLFileAppender Base;

    /// <summary>Allocator of BlackListBegin</summary>
    [FieldOffset(0xE0)]
    [Source("E6D030 makes the list larger through it")]
    public nint BlackListAllocator;

    /// <summary>Known missing files with the people and comments that belong to them, C0h bytes each; for development</summary>
    [FieldOffset(0xE8)]
    [Source("constructor E6A9B0 fills it from testdata:/assert/ResourceBlackList.csv; E6C450 looks a file name up in it")]
    public nint BlackListBegin;

    /// <summary>End of the entries in BlackListBegin</summary>
    [FieldOffset(0xF0)]
    [Source("E6D9A0 raises it by C0h for each entry")]
    public nint BlackListEnd;

    /// <summary>End of the memory of BlackListBegin</summary>
    [FieldOffset(0xF8)]
    [Source("E6D9A0 makes the list larger when BlackListEnd reaches it")]
    public nint BlackListCapacityEnd;

    [FieldOffset(0x100)]
    public DLHybridStr_1_7_DLCodedStr_1 DLHybridStr_1_7_DLCodedStr_1;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5034D0E.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: set to the result of 515D94E; points to an object: reads its +0 (UInt64); passed as r9 to 5A12530.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: set to the result of 50E3CF1; compared with 0.</summary>
    [FieldOffset(0x158)]
    public byte Unk_158;
}
