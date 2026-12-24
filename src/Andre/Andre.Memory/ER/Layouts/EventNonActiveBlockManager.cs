using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EventNonActiveBlockManagerImp</summary>
[GameClass("CS::EventNonActiveBlockManagerImp", Vtable = 0x2A76A30, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct EventNonActiveBlockManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public byte Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
}
