using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EventNonActiveBlockManagerImp</summary>
[GameClass("CS::EventNonActiveBlockManagerImp", Vtable = 0x2C2B368, Size = 0x120)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct EventNonActiveBlockManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public byte Unk_118;
}
