using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xC0C0. It has no vtable, so the game doesn't tell its name. Ray tracing textures and settings of a scene.</summary>
[GameClass("GXSR::GXSceneContext+C0C0", Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct GXSceneRayTracing
{
    [FieldOffset(0x0)]
    [Source("1A5C000 makes the ambient occlusion textures only when it is set")]
    public bool MakesAoTextures;

    [FieldOffset(0x1)]
    [Source("1A5C000 makes the sun shadow textures only when it is set")]
    public bool MakesSunShadowTextures;

    [FieldOffset(0x2)]
    [Source("1A5C000 halves the width and height of the sun shadow texture when set")]
    public bool IsSunShadowHalfSize;

    [FieldOffset(0x4)]
    [Source("textures are made again when it changes")]
    public uint Width;

    [FieldOffset(0x8)]
    [Source("textures are made again when it changes")]
    public uint Height;

    [FieldOffset(0x10)]
    public GXTexture2D* GXTexture2D;

    [FieldOffset(0x18)]
    public GXTexture2D* GXTexture2D_18;

    [FieldOffset(0x20)]
    public GXTexture2D* GXTexture2D_20;

    [FieldOffset(0x28)]
    public GXTexture2D* GXTexture2D_28;

    [FieldOffset(0x30)]
    public GXTexture2D* GXTexture2D_30;

    [FieldOffset(0x40)]
    public GXTexture2D* GXTexture2D_40;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x1A8)]
    [Source("set by the scene's ray tracing setter")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x1B0)]
    [Source("set by the scene's ray tracing setter")]
    public fixed int ConfigTo[2];

    [FieldOffset(0x1B8)]
    [Source("weight between the two GPARAM rows")]
    public float ConfigBlend;
}
