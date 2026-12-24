using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FgModel</summary>
[GameClass("NS_FRPG::FgModel", Vtable = 0xDD606C, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FgModel
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint FgFgEditInsAddress;
    public readonly FrpgFgFgEditIns* FgFgEditIns => (FrpgFgFgEditIns*)FgFgEditInsAddress;

    [FieldOffset(0x8)]
    public uint FgTextureInsAddress;
    public readonly FrpgFgTextureIns* FgTextureIns => (FrpgFgTextureIns*)FgTextureInsAddress;

    [FieldOffset(0xC)]
    public uint FgGeoInsAddress;
    public readonly FrpgFgGeoIns* FgGeoIns => (FrpgFgGeoIns*)FgGeoInsAddress;

    [FieldOffset(0x10)]
    public uint FgGeoIns_10Address;
    public readonly FrpgFgGeoIns* FgGeoIns_10 => (FrpgFgGeoIns*)FgGeoIns_10Address;

    [FieldOffset(0x14)]
    public uint FgFlverModelAddress;
    public readonly FgFlverModel* FgFlverModel => (FgFlverModel*)FgFlverModelAddress;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public byte Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;
}
