using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrJamaisVuModule</summary>
[GameClass("CS::CSChrJamaisVuModule", Vtable = 0x2C124C0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrJamaisVuModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
}
