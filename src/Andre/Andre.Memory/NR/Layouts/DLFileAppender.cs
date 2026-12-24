using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLLG::DLFileAppender. Log destination that writes to a file and can start a new one when it gets too large</summary>
[GameClass("DLLG::DLFileAppender", Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct DLFileAppender
{
    /// <summary>The open file</summary>
    [FieldOffset(0x68)]
    [Source("constructor 21C8050 makes it; 21C7F60 opens the file with it")]
    public DLFileOutputStream FileStream;

    /// <summary>The writer over the file</summary>
    [FieldOffset(0x80)]
    [Source("constructor 21C8050 makes it over FileStream; 21C7F60 returns it once the file is open")]
    public DLOutputStreamWriter FileWriter;

    /// <summary>Path of the log file as given</summary>
    [FieldOffset(0x98)]
    [Source("text pointer of the string at 90; 21C81E0 sets it, 21C8AB0 takes the name from it for the next file")]
    public nint FilePath;

    /// <summary>Largest size of one log file, in bytes</summary>
    [FieldOffset(0xC0)]
    [Source("constructor 21C8050 sets 128000000; 21C8810 starts a new file when FileSize is over it")]
    public ulong MaxFileSize;

    /// <summary>Bytes written to the current file so far</summary>
    [FieldOffset(0xC8)]
    [Source("21C8810 adds to it for each message and clears it for a new file")]
    public ulong FileSize;

    /// <summary>Number of the next log file</summary>
    [FieldOffset(0xD0)]
    [Source("21C8AB0 and 21C8810 put it into the file name by the pattern name_number and raise it")]
    public uint NextFileNumber;

    /// <summary>True to write behind what the file already holds; false to write from its start</summary>
    [FieldOffset(0xD4)]
    [Source("21C7F60 passes it to the file open call as its third argument")]
    public bool IsAppending;

    /// <summary>True to start a new file when the current one is full</summary>
    [FieldOffset(0xD7)]
    [Source("21C8810 and 21C8AB0 only look at MaxFileSize when it is set")]
    public bool IsSizeLimited;

    /// <summary>True once a numbered file has been started; clear it to make the next message start another one, if the size is limited</summary>
    [FieldOffset(0xD8)]
    [Source("21C8AB0 sets it; while it is not set 21C8810 starts a numbered file, but only if IsSizeLimited is set")]
    public bool IsFileStarted;
}
