using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLIO::DLFileOutputStream. Stream that writes to a file</summary>
[GameClass("DLIO::DLFileOutputStream", Vtable = 0x2DD0D48, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The open file; null for none</summary>
    [FieldOffset(0x8)]
    [Source("1A14690 stores and opens it; 1A14860 closes and clears it")]
    public nint FileOperator;

    /// <summary>True to write out what is left before the file is closed</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 1A14860 runs two more calls on the file before closing it when it is set; 1A14620 sets it at the start")]
    public bool IsFlushedOnClose;

    /// <summary>Result of the last file call; -4 if no file was ever opened</summary>
    [FieldOffset(0x14)]
    [Source("virtual 0 (1A145B0) stores the result of each file call here, virtual 10 (1A14CE0) returns it; -4 at the start and after an open without a file, 0 after 1A14860 has closed the file")]
    public int LastError;
}
