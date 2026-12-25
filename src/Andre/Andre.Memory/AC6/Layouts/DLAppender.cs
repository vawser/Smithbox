using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::DLAppender. Destination of log messages</summary>
[GameClass("DLLG::DLAppender", Vtable = 0x423F968, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct DLAppender
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The layout that turns messages into text</summary>
    [FieldOffset(0x8)]
    [Source("the write function passes each message and the writer to it, and asks it for the opening and closing text of a file; constructor 298EAB0 stores it, 2981B40 asks it for the closing text")]
    public DLLayout* Layout;

    /// <summary>Name of the destination</summary>
    [FieldOffset(0x10)]
    [Source("constructor 298EAB0 copies its argument to it")]
    public DLString Name;
}
