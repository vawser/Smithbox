using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLWriterAppender. Log destination that writes to a text writer</summary>
[GameClass("DLLG::DLWriterAppender", Vtable = 0x30C0358, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    [FieldOffset(0x0)]
    public DLAppender Base;

    /// <summary>The writer the messages go to; null while closed</summary>
    [FieldOffset(0x40)]
    [Source("the closing text goes through it; cleared when the file is closed")]
    public nint Writer;
}
