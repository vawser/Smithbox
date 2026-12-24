using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FlverModel</summary>
[GameClass("NS_FRPG::FlverModel", Vtable = 0xD715D0, Size = 0xC4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC4)]
public unsafe struct FlverModel
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public MdlObj MdlObj;

    [FieldOffset(0x14)]
    public MdlMtx MdlMtx;

    [FieldOffset(0x24)]
    public MdlMtx MdlMtx_24;

    /// <summary>vtable of an embedded NS_FRPG::MdlPrim, whose own fields aren't traced</summary>
    [FieldOffset(0x34)]
    public uint MdlPrim;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x54)]
    public MdlMat MdlMat;

    /// <summary>vtable of an embedded NS_FRPG::MdlTex, whose own fields aren't traced</summary>
    [FieldOffset(0x60)]
    public uint MdlTex;

    [FieldOffset(0x6C)]
    public MdlDmy MdlDmy;

    [FieldOffset(0x80)]
    public MdlDrawInfo MdlDrawInfo;

    [FieldOffset(0x94)]
    public MdlMtx MdlMtx_94;

    [FieldOffset(0xA5)]
    public byte Unk_A5;
}
