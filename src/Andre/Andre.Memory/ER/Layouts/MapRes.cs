using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MapRes. A map piece's files and its model</summary>
[GameClass("CS::MapRes", Vtable = 0x2A92C90, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct MapRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The model in the world; null while the piece has none.</summary>
    [FieldOffset(0x68)]
    [Source("71CEF0 hands it the fade (9F2AC0), 71D7A0 the environment map region (9F3250)")]
    public nint ModelInstance;
}
