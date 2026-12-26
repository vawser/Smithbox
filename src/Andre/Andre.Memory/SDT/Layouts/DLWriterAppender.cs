using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLWriterAppender. Log destination that writes to a text writer</summary>
[GameClass("DLLG::DLWriterAppender", Vtable = 0x2DDEC08, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    [FieldOffset(0x0)]
    public DLAppender Base;

    /// <summary>The writer the messages go to; null while closed</summary>
    [FieldOffset(0x40)]
    [Source("1A92650 writes through it; 1A925B0 writes the closing text and clears it")]
    public nint Writer;
}
