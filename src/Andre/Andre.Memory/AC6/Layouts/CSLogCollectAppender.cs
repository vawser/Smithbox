using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSLogCollectAppender. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSLogCollectAppender", Vtable = 0x3B6BBD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x159)]
public unsafe struct CSLogCollectAppender
{
    [FieldOffset(0x0)]
    public DLFileAppender Base;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 30 of CS::CSLogCollectAppender; address passed as rcx to 2928C60; address passed as rcx to 169CFC0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: passed as rcx to 306E660.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Not named yet. Seen: passed as r8 to 306E660.</summary>
    [FieldOffset(0x11C)]
    public ushort Unk_11C;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A1BB95.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to A1BB95.</summary>
    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x158)]
    public byte Unk_158;
}
