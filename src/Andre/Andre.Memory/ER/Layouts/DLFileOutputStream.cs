using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLIO::DLFileOutputStream. Stream that writes to a file</summary>
[GameClass("DLIO::DLFileOutputStream", Vtable = 0x30B9468, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The open file; null for none</summary>
    [FieldOffset(0x8)]
    [Source("every call goes to it through 1EDFB00; 1EE9340 clears it at the close")]
    public nint FileOperator;

    /// <summary>True to write out what is left before the file is closed</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 1EE9340 runs two more calls on the file before closing it when it is set; 1EE9550 sets it")]
    public bool IsFlushedOnClose;

    /// <summary>Not named yet. Seen: returned by 1EE97C0 virtual DLIO::DLFileOutputStream[10]; passed as xmm0 to 1EE9470 virtual DLIO::DLFileOutputStream[60]; asked for through 1EE97C0 by 2418290.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;
}
