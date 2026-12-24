using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGxResourceRepository. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGxResourceRepository", Vtable = 0x2C91430)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct CSGxResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Replaces every texture asked for here with a dummy one. Off by default.</summary>
    [FieldOffset(0x10)]
    [Source("C99AA0 returns SYSTEX_DummyLightmap for every name when set")]
    public bool UseDummyTexture;
}
