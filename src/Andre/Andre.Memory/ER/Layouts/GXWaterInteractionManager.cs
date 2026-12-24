using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWaterInteractionManager. Its size isn't known: the struct ends at the last field found. Simulates the waves characters make when they move through water.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x2F11198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    [Source("1A11AD0 runs only when this and the WaterInteraction quality setting are on")]
    public bool IsEnabled;

    /// <summary>Metres one pixel of the wave texture covers.</summary>
    [FieldOffset(0x54)]
    [Source("label Texel Size and default 0.02 in 1BBD180")]
    public float TexelSize;

    /// <summary>Width and height of the wave texture in pixels.</summary>
    [FieldOffset(0x58)]
    [Source("label Texture Resolution and default 2048 in 1BBD180")]
    public int TextureResolution;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x88)]
    [Source("RTTI of the embedded lock")]
    public DLPlainLightMutex Lock;

    /// <summary>Advances the waves by TimeStep every frame; off uses the real frame time.</summary>
    [FieldOffset(0xCD)]
    [Source("1A11AD0 takes TimeStep when it is set and GXRenderingSystem's FrameTime when not, on by default")]
    public bool UsesFixedTimeStep;

    /// <summary>Seconds the simulation advances per frame while UsesFixedTimeStep is on.</summary>
    [FieldOffset(0xD0)]
    [Source("1A11AD0 passes it to the simulation while the flag at CD is set and the frame time otherwise, 1/30 by default")]
    public float TimeStep;

    [FieldOffset(0xD4)]
    public byte Unk_D4;

    [FieldOffset(0xE0)]
    public float Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
