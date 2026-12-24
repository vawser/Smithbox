using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLIO::DLFileOutputStream. Output stream to a file</summary>
[GameClass("DLIO::DLFileOutputStream", Vtable = 0x30B9468, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLFileOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;
}
