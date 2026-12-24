using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ChrNonActiveBlockManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::ChrNonActiveBlockManagerImp", Vtable = 0x2C1BE38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x619)]
public unsafe struct ChrNonActiveBlockManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x610)] public ulong Unk_610;
    [FieldOffset(0x618)] public byte Unk_618;
}
