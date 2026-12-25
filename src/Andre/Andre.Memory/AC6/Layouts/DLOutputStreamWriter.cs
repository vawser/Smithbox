using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLIO::DLOutputStreamWriter. Text writer over an output stream</summary>
[GameClass("DLIO::DLOutputStreamWriter", Vtable = 0x40474C0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLOutputStreamWriter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The stream the text goes to</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument; seen in 297A140 and 297A160")]
    public nint Stream;
}
