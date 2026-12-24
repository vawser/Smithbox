using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PrefetchFileStep</summary>
[GameClass("NS_FRPG::PrefetchFileStep", Vtable = 0x12F7F38, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct PrefetchFileStep
{
    [FieldOffset(0x0)]
    public Step_PrefetchFileStep Base;

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
