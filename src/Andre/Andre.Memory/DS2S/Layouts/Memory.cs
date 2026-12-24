using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>Memory</summary>
[GameClass("Memory", Vtable = 0x10ACEC0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct Memory
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public ushort Unk_20;
}
