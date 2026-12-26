using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjGxResourceRepository</summary>
[GameClass("NS_SPRJ::SprjGxResourceRepository", Vtable = 0x2B5BC08, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjGxResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Replaces every texture asked for here with a dummy one. Off by default.</summary>
    [FieldOffset(0x10)]
    [Source("F6FBE0 returns SYSTEX_DummyLightmap for every name when set")]
    public bool UseDummyTexture;
}
