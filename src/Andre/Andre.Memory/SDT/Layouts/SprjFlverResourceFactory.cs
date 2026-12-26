using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjFlverResourceFactory</summary>
[GameClass("NS_SPRJ::SprjFlverResourceFactory", Vtable = 0x2B538E8, Size = 0x148)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct SprjFlverResourceFactory
{
    [FieldOffset(0x0)]
    public GXFlverResourceFactory Base;

    /// <summary>Textures used for a model's missing textures, one per kind of texture.</summary>
    [FieldOffset(0xC0)]
    [Source("F42F30 finds the textures of the list at 3B145D0 by name; F43360 returns one by its kind, entry 1 for a kind above 16")]
    public fixed ulong DefaultTextures[17];
}
