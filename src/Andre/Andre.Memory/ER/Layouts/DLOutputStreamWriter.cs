using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLIO::DLOutputStreamWriter. Text writer over an output stream</summary>
[GameClass("DLIO::DLOutputStreamWriter", Vtable = 0x30BA4A0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLOutputStreamWriter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The stream the text goes to</summary>
    [FieldOffset(0x8)]
    [Source("constructor argument")]
    public nint Stream;
}
