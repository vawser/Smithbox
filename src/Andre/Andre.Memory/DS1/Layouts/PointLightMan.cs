using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PointLightManImp</summary>
[GameClass("NS_FRPG::PointLightManImp", Vtable = 0xDAB730, Size = 0x6430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6430)]
public unsafe struct PointLightMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x6424)]
    public uint Unk_6424;
}
