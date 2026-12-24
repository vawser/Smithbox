using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehCharaCreaterThread</summary>
[GameClass("CS::CSHkBehCharaCreaterThread", Vtable = 0x2B8D888, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public nint Unk_8;

    [FieldOffset(0x88)]
    public DLThread* DLThread;
}
