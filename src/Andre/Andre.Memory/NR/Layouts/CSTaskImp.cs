using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTaskImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSTaskImp", Vtable = 0x2CDF730)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSTaskImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public CSTaskImp_8* Unk_8;
}
