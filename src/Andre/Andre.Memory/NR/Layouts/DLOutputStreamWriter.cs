using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLIO::DLOutputStreamWriter. Its size isn't known: the struct ends at the last field found. Text writer over an output stream</summary>
[GameClass("DLIO::DLOutputStreamWriter")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLOutputStreamWriter
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The stream the text goes to</summary>
    [FieldOffset(0x8)]
    [Source("21AEF40 passes its call on to it; constructor 21AEE60 is given the stream")]
    public nint Stream;
}
