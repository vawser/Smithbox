using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGxResourceRepository</summary>
[GameClass("CS::CSGxResourceRepository", Vtable = 0x2B73D48, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSGxResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Replaces every texture asked for here with a dummy one. Off by default.</summary>
    [FieldOffset(0x10)]
    [Source("B564F0 returns SYSTEX_DummyLightmap for every name when set")]
    public bool UseDummyTexture;
}
