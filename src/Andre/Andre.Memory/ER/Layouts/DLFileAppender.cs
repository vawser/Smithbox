using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLFileAppender</summary>
[GameClass("DLLG::DLFileAppender", Vtable = 0x30BD128, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct DLFileAppender
{
    [FieldOffset(0x0)] public DLWriterAppender Base;

    /// <summary>vtable of an embedded DLIO::DLFileOutputStream, whose own fields aren't traced</summary>
    [FieldOffset(0x68)] public nint DLFileOutputStream;

    /// <summary>vtable of an embedded DLIO::DLOutputStreamWriter, whose own fields aren't traced</summary>
    [FieldOffset(0x80)] public nint DLOutputStreamWriter;
    [FieldOffset(0x90)] public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public uint Unk_D0;
    [FieldOffset(0xD4)] public byte Unk_D4;
    [FieldOffset(0xD6)] public byte Unk_D6;
    [FieldOffset(0xD7)] public byte Unk_D7;
    [FieldOffset(0xD8)] public byte Unk_D8;
}
