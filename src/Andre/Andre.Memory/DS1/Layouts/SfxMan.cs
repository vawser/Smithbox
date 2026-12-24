using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::SfxMan</summary>
[GameClass("NS_FRPG::SfxMan", Vtable = 0xDA4C68, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct SfxMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    /// <summary>Points to a NS_FRPG::frpgFxManagerBase&lt;FX4HG::FXHGManager,NS_FRPG::FrpgFxAdapterBase&lt;FX4HG::FXHGAdapterBase&lt;FFX::FXAdapter&gt; &gt; &gt;</summary>
    [FieldOffset(0x14)]
    public uint frpgFxManagerBase_FXHGManager_FrpgFxAdapterBase_FXHGAdapterBase_FXAdap;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x50)]
    public float Unk_50;

    [FieldOffset(0x58)]
    public float Unk_58;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public byte Unk_78;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public uint Unk_80;

    [FieldOffset(0x84)]
    public uint Unk_84;
}
