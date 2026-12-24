using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXSgLayerDynamicTree. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgLayerDynamicTree")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x384)]
public unsafe struct GXSgLayerDynamicTree
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x380)]
    public uint Unk_380;
}
