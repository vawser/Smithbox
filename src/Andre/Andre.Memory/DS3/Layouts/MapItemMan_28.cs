using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::MapItemManImpl points to at 0x28. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::MapItemManImpl+28")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x538)]
public unsafe struct MapItemMan_28
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public MapItemMan_28* Unk_10;

    [FieldOffset(0x18)]
    public MapItemMan_28* Unk_18;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x30)]
    public float Unk_30;

    [FieldOffset(0x34)]
    public float Unk_34;

    [FieldOffset(0x38)]
    public float Unk_38;

    [FieldOffset(0x3C)]
    public float Unk_3C;

    [FieldOffset(0x44)]
    public float Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0xC0)]
    public FXHGSfxCtrl FXHGSfxCtrl;

    [FieldOffset(0x530)]
    public ulong Unk_530;
}
