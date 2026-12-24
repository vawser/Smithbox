using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLWriterAppender. Log destination that writes to a text writer</summary>
[GameClass("DLLG::DLWriterAppender", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLWriterAppender
{
    /// <summary>The writer the messages go to; null while closed</summary>
    [FieldOffset(0x40)]
    [Source("21C8810 and destructor 21D9ED0 send the closing text through it and clear it")]
    public nint Writer;
}
