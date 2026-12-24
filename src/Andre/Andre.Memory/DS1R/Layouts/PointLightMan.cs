using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::PointLightManImp</summary>
[GameClass("NS_FRPG::PointLightManImp", Vtable = 0x1409018, Size = 0x6430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6430)]
public unsafe struct PointLightMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x6428)]
    public ulong Unk_6428;
}
