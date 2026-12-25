using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFlverResourceFactory</summary>
[GameClass("CS::CSFlverResourceFactory", Vtable = 0x3A82358, Size = 0x190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct CSFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;

    /// <summary>Textures used for a model's missing textures, one per kind of texture.</summary>
    [FieldOffset(0xE0)]
    [Source("1319670 clears B0h bytes here, stores the textures a table names by their kind and puts the entry at 1 into those left empty")]
    public fixed ulong DefaultTextures[22];
}
