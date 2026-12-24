using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PerfMan</summary>
[GameClass("NS_FRPG::PerfMan", Vtable = 0xD663C4, Size = 0x34198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34198)]
public unsafe struct PerfMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x161A0)]
    public uint Unk_161A0;

    [FieldOffset(0x34190)]
    public uint Unk_34190;
}
