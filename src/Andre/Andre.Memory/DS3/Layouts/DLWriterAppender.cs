using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLLG::DLWriterAppender</summary>
[GameClass("DLLG::DLWriterAppender", Vtable = 0x3A11108, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    [FieldOffset(0x0)]
    public DLAppender Base;
}
