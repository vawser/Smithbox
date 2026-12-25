using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLLG::DLFileAppender. Log destination that writes to a file and can start a new one when it gets too large</summary>
[GameClass("DLLG::DLFileAppender", Vtable = 0x30BD128, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct DLFileAppender
{
    [FieldOffset(0x0)]
    public DLWriterAppender Base;

    /// <summary>The open file</summary>
    [FieldOffset(0x68)]
    [Source("opened with the path; the writer writes to it")]
    public DLFileOutputStream FileStream;

    /// <summary>The writer over the file</summary>
    [FieldOffset(0x80)]
    [Source("constructed over FileStream; returned when the file is opened")]
    public DLOutputStreamWriter FileWriter;

    /// <summary>Path of the log file as given</summary>
    [FieldOffset(0x98)]
    [Source("text pointer of the string at 90, set from the path argument; split into name and extension for the next file")]
    public nint FilePath;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Largest size of one log file, in bytes</summary>
    [FieldOffset(0xC0)]
    [Source("compared with FileSize and with the size of the next file; set to 128000000")]
    public ulong MaxFileSize;

    /// <summary>Bytes written to the current file so far</summary>
    [FieldOffset(0xC8)]
    [Source("each message adds its length; cleared for a new file")]
    public ulong FileSize;

    /// <summary>Number of the next log file</summary>
    [FieldOffset(0xD0)]
    [Source("put into the file name by the pattern name_number and raised")]
    public uint NextFileNumber;

    /// <summary>True to write behind what the file already holds; false to write from its start</summary>
    [FieldOffset(0xD4)]
    [Source("becomes flag 4 of the file open call, which then moves to the end of the file")]
    public bool IsAppending;

    [FieldOffset(0xD6)]
    public byte Unk_D6;

    /// <summary>True to start a new file when the current one is full</summary>
    [FieldOffset(0xD7)]
    [Source("MaxFileSize only counts when it is set")]
    public bool IsSizeLimited;

    /// <summary>True once a numbered file has been started; clear it to make the next message start another one</summary>
    [FieldOffset(0xD8)]
    [Source("1F23CC0 sets it after a new file was started; 1F23BB0 starts one for the next message while it is clear and IsSizeLimited is set")]
    public bool IsFileStarted;
}
