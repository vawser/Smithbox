using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSPT::GXSpeedTreeVertexStreamPatch. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSPT::GXSpeedTreeVertexStreamPatch")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct GXSpeedTreeVertexStreamPatch
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public uint Unk_20;
}
