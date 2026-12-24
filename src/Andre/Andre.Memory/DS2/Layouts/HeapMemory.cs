using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>HeapMemory</summary>
[GameClass("HeapMemory", Vtable = 0xEC4E30, Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct HeapMemory
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x84)]
    public uint Unk_84;
}
