using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLIO::DLOutputStreamWriter. Text writer over an output stream</summary>
[GameClass("DLIO::DLOutputStreamWriter", Vtable = 0x2DD5380, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLOutputStreamWriter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The stream the text goes to</summary>
    [FieldOffset(0x8)]
    [Source("1A5BE10 stores its argument; 1A5BE70 writes to it")]
    public nint Stream;
}
