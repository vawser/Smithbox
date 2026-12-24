using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXModelVertexStreamPatch. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXModelVertexStreamPatch", Vtable = 0x2B78640)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXModelVertexStreamPatch
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
