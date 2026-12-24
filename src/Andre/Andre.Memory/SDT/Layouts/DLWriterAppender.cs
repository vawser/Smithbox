using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLWriterAppender</summary>
[GameClass("DLLG::DLWriterAppender", Vtable = 0x2DDEC08, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    [FieldOffset(0x0)]
    public DLAppender Base;
}
