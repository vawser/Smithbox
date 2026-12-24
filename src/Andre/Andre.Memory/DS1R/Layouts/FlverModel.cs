using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FlverModel</summary>
[GameClass("NS_FRPG::FlverModel", Vtable = 0x12EB760, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct FlverModel
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public MdlObj MdlObj;

    [FieldOffset(0x28)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x40)]
    public DLNonCopyable DLNonCopyable_40;

    [FieldOffset(0x58)]
    public MdlPrim MdlPrim;

    [FieldOffset(0x88)]
    public MdlMat MdlMat;

    [FieldOffset(0xA0)]
    public MdlTex MdlTex;

    [FieldOffset(0xB8)]
    public MdlDmy MdlDmy;

    [FieldOffset(0xE0)]
    public MdlDrawInfo MdlDrawInfo;

    [FieldOffset(0x100)]
    public DLNonCopyable DLNonCopyable_100;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x138)]
    public byte Unk_138;
}
