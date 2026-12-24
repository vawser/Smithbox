using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrNonActiveBlockManagerImp</summary>
[GameClass("CS::ChrNonActiveBlockManagerImp", Vtable = 0x2A510D0, Size = 0x320)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x320)]
public unsafe struct ChrNonActiveBlockManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x310)] public ulong Unk_310;
    [FieldOffset(0x318)] public byte Unk_318;
}
