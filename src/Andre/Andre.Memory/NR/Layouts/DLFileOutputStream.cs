using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLIO::DLFileOutputStream. Its size isn't known: the struct ends at the last field found. Stream that writes to a file</summary>
[GameClass("DLIO::DLFileOutputStream")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The open file; null for none</summary>
    [FieldOffset(0x8)]
    [Source("every call goes to it through 2177FF0; 2186B90 clears it at the close")]
    public nint FileOperator;

    /// <summary>True to write out what is left before the file is closed</summary>
    [FieldOffset(0x10)]
    [Source("inferred: 2186B90 runs two more calls on the file before closing it when it is set; 2186DA0 sets it")]
    public bool IsFlushedOnClose;

    /// <summary>Not named yet. Seen: returned by 2187010; passed as xmm0 to 2186CC0; asked for through 2187010 by 25AC1A0.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;
}
