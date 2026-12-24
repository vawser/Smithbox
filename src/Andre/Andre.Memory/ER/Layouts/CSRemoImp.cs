using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSRemoImp</summary>
[GameClass("CS::CSRemoImp", Vtable = 0x2B550F8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSRemoImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSRemoMan* RemoMan;
    [FieldOffset(0x2C)] public byte Unk_2C;
    [FieldOffset(0x2D)] public byte Unk_2D;
    [FieldOffset(0x2E)] public byte Unk_2E;
    [FieldOffset(0x2F)] public byte Unk_2F;
}
