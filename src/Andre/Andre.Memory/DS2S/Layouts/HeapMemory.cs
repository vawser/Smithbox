using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>HeapMemory</summary>
[GameClass("HeapMemory", Vtable = 0x10C4AF8, Size = 0x658)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x658)]
public unsafe struct HeapMemory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0xA8)]
    public DLAllocator DLAllocator;

    [FieldOffset(0x4F8)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x538)]
    public byte Unk_538;
}
