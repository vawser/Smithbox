using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLAppender. Destination of log messages</summary>
[GameClass("DLLG::DLAppender", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLAppender
{
    /// <summary>The layout that turns messages into text</summary>
    [FieldOffset(0x8)]
    [Source("21C8810 and destructor 21D9ED0 ask it for the closing text and hand that to the writer")]
    public nint Layout;

    /// <summary>Name of the destination</summary>
    [FieldOffset(0x10)]
    [Source("inferred: destructor 21D9ED0 frees a string here; the only text of the base class")]
    public DLString Name;
}
