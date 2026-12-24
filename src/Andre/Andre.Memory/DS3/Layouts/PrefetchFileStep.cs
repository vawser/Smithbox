using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PrefetchFileStep</summary>
[GameClass("NS_SPRJ::PrefetchFileStep", Vtable = 0x28629A8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct PrefetchFileStep
{
    [FieldOffset(0x0)]
    public Step_PrefetchFileStep Base;

    [FieldOffset(0x48)]
    public byte Unk_48;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x128)]
    public ulong Unk_128;
}
