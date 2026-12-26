using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::StageRend points to at 0x5F8. It has no vtable, so the game doesn't tell its name. Environment maps of the loaded map blocks.</summary>
[GameClass("NS_SPRJ::StageRend+5F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22)]
public unsafe struct CSEnvMapManager
{
    [FieldOffset(0x0)]
    [Source("F1F6D0 gives the old array back to it")]
    public nint BlocksAllocator;

    /// <summary>Environment map data of each loaded map block.</summary>
    [FieldOffset(0x8)]
    [Source("F1F4D0 updates every entry from here to BlocksEnd")]
    public nint BlocksBegin;

    [FieldOffset(0x10)]
    [Source("F1F4D0")]
    public nint BlocksEnd;

    [FieldOffset(0x18)]
    [Source("F1F770 makes the array larger when BlocksEnd reaches it")]
    public nint BlocksCapacityEnd;

    /// <summary>Environment maps without diffuse or specular light are left out.</summary>
    [FieldOffset(0x21)]
    [Source("F1EF80; label \"Diffuse Speculer Optimization\"")]
    public bool UsesDiffuseSpecularFlags;
}
