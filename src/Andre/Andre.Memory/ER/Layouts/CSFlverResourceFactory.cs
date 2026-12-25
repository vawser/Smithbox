using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFlverResourceFactory</summary>
[GameClass("CS::CSFlverResourceFactory", Vtable = 0x2B74940, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct CSFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;

    /// <summary>Textures used for a model's missing textures, one per kind of texture.</summary>
    [FieldOffset(0xC0)]
    [Source("B58110 finds the textures of the list at 3B3FD20 (SYSTEX_Dummy_a, SYSTEX_Dummy_n, c80_SYSTEX_BLACK and others) by name; B58420 returns one by its kind, the second when out of range")]
    public fixed ulong DefaultTextures[22];
}
