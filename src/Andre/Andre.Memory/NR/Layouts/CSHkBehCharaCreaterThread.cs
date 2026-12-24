using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehCharaCreaterThread</summary>
[GameClass("CS::CSHkBehCharaCreaterThread", Vtable = 0x2C9A998, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded hkMemoryAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint hkMemoryAllocator;

    [FieldOffset(0x88)]
    public DLThread* DLThread;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint DLNonCopyable;
}
