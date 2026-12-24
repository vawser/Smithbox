using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjActionButtonRegionSystemImp</summary>
[GameClass("NS_SPRJ::SprjActionButtonRegionSystemImp", Vtable = 0x2B38A40, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjActionButtonRegionSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0xC)]
    public ulong Unk_C;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public byte Unk_1C;

    [FieldOffset(0x1D)]
    public byte Unk_1D;
}
