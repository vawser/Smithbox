using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLLG::DLFileAppender. Log destination that writes to a file</summary>
[GameClass("DLLG::DLFileAppender", Vtable = 0x2DD6D10, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct DLFileAppender
{
    [FieldOffset(0x0)]
    public DLWriterAppender Base;

    /// <summary>The open file</summary>
    [FieldOffset(0x68)]
    [Source("1A63FF0 opens the file with FileStream and returns FileWriter")]
    public DLFileOutputStream FileStream;

    /// <summary>The writer over the file</summary>
    [FieldOffset(0x80)]
    [Source("1A63FF0 opens the file with FileStream and returns FileWriter")]
    public DLOutputStreamWriter FileWriter;

    /// <summary>True to write behind what the file already holds; false to write from its start</summary>
    [FieldOffset(0x90)]
    [Source("1A63FF0 passes it to the file open call 1A14690")]
    public bool IsAppending;

    /// <summary>True to put the date and time in the name of the file</summary>
    [FieldOffset(0x91)]
    [Source("1A641E0 puts date and time in the file name while it is set, and a number behind it while such a file exists")]
    public bool IsNameDated;
}
