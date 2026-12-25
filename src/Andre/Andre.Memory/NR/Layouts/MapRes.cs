using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MapRes. Its size isn't known: the struct ends at the last field found. A map piece's files and its model</summary>
[GameClass("CS::MapRes", Vtable = 0x2C36968)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct MapRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The model in the world; null while the piece has none.</summary>
    [FieldOffset(0x68)]
    [Source("75EA10 hands it the fade (AE5480) and tests it for null")]
    public nint ModelInstance;
}
