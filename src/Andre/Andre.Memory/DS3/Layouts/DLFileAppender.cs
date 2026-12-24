using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLLG::DLFileAppender</summary>
[GameClass("DLLG::DLFileAppender", Vtable = 0x3A04C88, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct DLFileAppender
{
    [FieldOffset(0x0)]
    public DLWriterAppender Base;

    [FieldOffset(0x68)]
    public DLOutputStream DLOutputStream;

    [FieldOffset(0x90)]
    public byte Unk_90;

    [FieldOffset(0x92)]
    public byte Unk_92;
}
