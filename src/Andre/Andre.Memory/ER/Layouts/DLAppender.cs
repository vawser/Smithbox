using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLAppender. Destination of log messages</summary>
[GameClass("DLLG::DLAppender", Vtable = 0x30BCB88, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLAppender
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The layout that turns messages into text</summary>
    [FieldOffset(0x8)]
    [Source("the write function passes each message and the writer to it, and asks it for the opening and closing text of a file")]
    public DLLayout* Layout;

    /// <summary>Name of the destination</summary>
    [FieldOffset(0x10)]
    [Source("constructor argument; returned by the name function")]
    public DLString Name;
}
