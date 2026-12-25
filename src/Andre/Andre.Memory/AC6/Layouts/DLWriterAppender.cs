using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::DLWriterAppender. Log destination that writes to a text writer</summary>
[GameClass("DLLG::DLWriterAppender", Vtable = 0x405A718, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    [FieldOffset(0x0)]
    public DLAppender Base;

    /// <summary>The writer the messages go to; null while closed</summary>
    [FieldOffset(0x40)]
    [Source("constructor 29CEF20 clears it; 29CF000 and 29CF130 use it")]
    public nint Writer;
}
