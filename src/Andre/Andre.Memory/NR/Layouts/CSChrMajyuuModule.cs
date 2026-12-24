using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrMajyuuModule</summary>
[GameClass("CS::CSChrMajyuuModule", Vtable = 0x2C13008, Size = 0x70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSChrMajyuuModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x48)] public ulong Unk_48;
}
