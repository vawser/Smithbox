using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSResourceItemLotterySim</summary>
[GameClass("NS_SPRJ::CSResourceItemLotterySim", Vtable = 0x2A9E620, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSResourceItemLotterySim
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x1C)]
    public int Unk_1C;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
