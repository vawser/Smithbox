using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrFallModule</summary>
[GameClass("CS::CSChrFallModule", Vtable = 0x2A3C8B0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrFallModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
