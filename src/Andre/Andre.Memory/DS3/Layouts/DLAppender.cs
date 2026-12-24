using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLLG::DLAppender</summary>
[GameClass("DLLG::DLAppender", Vtable = 0x3A047C8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DLAppender
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ushort Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
