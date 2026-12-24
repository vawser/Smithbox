using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSPT::GXSpeedTreeVertexStreamPatch</summary>
[GameClass("GXSPT::GXSpeedTreeVertexStreamPatch", Vtable = 0x307FFC0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct GXSpeedTreeVertexStreamPatch
{
    [FieldOffset(0x0)]
    public GXModelVertexStreamPatch Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
