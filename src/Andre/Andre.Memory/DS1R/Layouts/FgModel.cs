using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FgModel</summary>
[GameClass("NS_FRPG::FgModel", Vtable = 0x13DF6D0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct FgModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public FrpgFgFgEditIns* FgFgEditIns;

    [FieldOffset(0x10)]
    public FrpgFgTextureIns* FgTextureIns;

    [FieldOffset(0x18)]
    public FrpgFgGeoIns* FgGeoIns;

    [FieldOffset(0x20)]
    public FrpgFgGeoIns* FgGeoIns_20;

    [FieldOffset(0x28)]
    public FgFlverModel* FgFlverModel;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public byte Unk_3C;
}
