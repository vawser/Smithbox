using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLIO::DLFileOutputStream. Stream that writes to a file</summary>
[GameClass("DLIO::DLFileOutputStream", Vtable = 0x40432F0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The open file; null for none</summary>
    [FieldOffset(0x8)]
    [Source("constructor 2936620 stores the file object")]
    public nint FileOperator;

    /// <summary>True to write out what is left before the file is closed</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 29368C0 runs two more calls on the file before closing it when it is set; 2936AD0 sets it")]
    public bool IsFlushedOnClose;

    /// <summary>Not named yet. Seen: returned by 2936D40 virtual DLIO::DLFileOutputStream[10]; passed as xmm0 to 29369F0 virtual DLIO::DLFileOutputStream[60]; asked for through 2936D40 by 2F0E580.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;
}
