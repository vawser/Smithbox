using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapViewModel</summary>
[GameClass("CS::WorldMapViewModel", Vtable = 0x2ADD450, Size = 0x450)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x450)]
public unsafe struct WorldMapViewModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA9)]
    public byte Unk_A9;

    [FieldOffset(0xB4)]
    public byte Unk_B4;

    [FieldOffset(0xB8)]
    public byte Unk_B8;

    [FieldOffset(0xC0)]
    public WorldMapLegacyConverter WorldMapLegacyConverter;

    [FieldOffset(0x280)]
    public ulong Unk_280;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    [FieldOffset(0x2F0)]
    public ulong Unk_2F0;

    [FieldOffset(0x2F8)]
    public ulong Unk_2F8;

    /// <summary>vtable of an embedded CS::WorldMapMarkerDataList, whose own fields aren't traced</summary>
    [FieldOffset(0x300)]
    public nint WorldMapMarkerDataList;

    /// <summary>vtable of an embedded CS::WorldMapMarkerDataList, whose own fields aren't traced</summary>
    [FieldOffset(0x340)]
    public nint WorldMapMarkerDataList_340;

    /// <summary>vtable of an embedded CS::WorldMapUnsearchedMask, whose own fields aren't traced</summary>
    [FieldOffset(0x380)]
    public nint WorldMapUnsearchedMask;
}
