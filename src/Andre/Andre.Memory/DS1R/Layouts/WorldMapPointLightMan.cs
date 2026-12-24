using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::WorldMapPointLightManImp</summary>
[GameClass("NS_FRPG::WorldMapPointLightManImp", Vtable = 0x13448D8, Size = 0x910)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x910)]
public unsafe struct WorldMapPointLightMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x8F8)]
    public ulong Unk_8F8;
}
