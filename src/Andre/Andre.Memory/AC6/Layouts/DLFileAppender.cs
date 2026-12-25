using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLLG::DLFileAppender. Log destination that writes to a file and can start a new one when it gets too large</summary>
[GameClass("DLLG::DLFileAppender", Vtable = 0x4048970, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct DLFileAppender
{
    [FieldOffset(0x0)]
    public DLWriterAppender Base;

    /// <summary>The open file</summary>
    [FieldOffset(0x68)]
    [Source("constructor 2981500 builds it with 2936680")]
    public DLFileOutputStream FileStream;

    /// <summary>The writer over the file</summary>
    [FieldOffset(0x80)]
    [Source("constructor 2981500 builds it with 297A140 over FileStream")]
    public DLOutputStreamWriter FileWriter;

    /// <summary>Path of the log file, UTF-16</summary>
    [FieldOffset(0x98)]
    [Source("text pointer of the string at 90; 2981C50 splits it for the name of the next file")]
    public nint FilePath;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Largest size of one log file, in bytes</summary>
    [FieldOffset(0xC0)]
    [Source("compared with FileSize and with the size of the next file; set to 128000000; seen in 2981B40 and 2981C50")]
    public ulong MaxFileSize;

    /// <summary>Size of the current file so far, as counted from the messages written to it; compared with MaxFileSize</summary>
    [FieldOffset(0xC8)]
    [Source("2981B40 adds the number at 68 of each message; cleared for a new file; seen in 2981B40 and 2981C50")]
    public ulong FileSize;

    /// <summary>Number of the next log file</summary>
    [FieldOffset(0xD0)]
    [Source("2981C50 puts it into the file name by the pattern name_number and raises it")]
    public uint NextFileNumber;

    /// <summary>True to start a new file when the current one is full</summary>
    [FieldOffset(0xD7)]
    [Source("MaxFileSize only counts when it is set; seen in 2981B40 and 2981C50")]
    public bool IsSizeLimited;

    /// <summary>True once a numbered file has been started; clear it to make the next message start another one</summary>
    [FieldOffset(0xD8)]
    [Source("2981C50 sets it after a new file was started; 2981B40 starts one for the next message while it is clear and IsSizeLimited is set")]
    public bool IsFileStarted;
}
