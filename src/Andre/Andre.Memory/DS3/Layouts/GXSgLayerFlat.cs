using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSG::GXSgLayerFlat</summary>
[GameClass("GXSG::GXSgLayerFlat", Vtable = 0x3D4A0A8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXSgLayerFlat
{
    [FieldOffset(0x0)]
    public GXSgObject Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x34)]
    public uint Unk_34;
}
