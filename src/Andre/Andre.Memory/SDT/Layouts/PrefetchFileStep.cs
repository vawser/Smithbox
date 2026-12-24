using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PrefetchFileStep</summary>
[GameClass("NS_SPRJ::PrefetchFileStep", Vtable = 0x2A41C68, Size = 0x128)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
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
}
