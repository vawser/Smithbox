using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTaskImp</summary>
[GameClass("CS::CSTaskImp", Vtable = 0x2C06DB0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSTaskImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSTaskImp_8* Unk_8;
}
