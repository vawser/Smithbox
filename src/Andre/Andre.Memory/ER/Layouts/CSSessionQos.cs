using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSessionQos</summary>
[GameClass("CS::CSSessionQos", Vtable = 0x2B9F928, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSSessionQos
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public FD4Time FD4Time;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x80)]
    public DLFileOutputStream DLFileOutputStream;
}
