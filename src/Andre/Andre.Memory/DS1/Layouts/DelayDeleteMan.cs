using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DelayDeleteManImp</summary>
[GameClass("NS_FRPG::DelayDeleteManImp", Vtable = 0xD6A45C, Size = 0x302C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x302C)]
public unsafe struct DelayDeleteMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x18)]
    public uint Unk_18;
}
