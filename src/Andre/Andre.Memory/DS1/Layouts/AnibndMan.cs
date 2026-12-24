using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::AnibndMan</summary>
[GameClass("NS_FRPG::AnibndMan", Vtable = 0xDA6538, Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct AnibndMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x18)]
    public uint Unk_18;
}
