using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DamageDirIndicatorImp</summary>
[GameClass("NS_FRPG::DamageDirIndicatorImp", Vtable = 0xDCAD2C, Size = 0xC)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct DamageDirIndicatorImp
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
