using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::EneDatManImp</summary>
[GameClass("NS_FRPG::EneDatManImp", Vtable = 0xD89640, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x118)]
    public uint Unk_118;

    [FieldOffset(0x11C)]
    public uint Unk_11C;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x130)]
    public uint Unk_130;

    [FieldOffset(0x138)]
    public uint Unk_138;
}
