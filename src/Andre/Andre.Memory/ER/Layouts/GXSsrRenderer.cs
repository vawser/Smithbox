using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXSR::GXSceneContext points to at 0xBF18. It has no vtable, so the game doesn't tell its name. Screen space reflections.</summary>
[GameClass("GXSR::GXSceneContext+BF18", Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct GXSsrRenderer
{
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x6C)]
    [Source("copied from ReflectionEnabled of the quality settings")]
    public bool IsEnabled;

    [FieldOffset(0x6D)]
    public byte Unk_6D;

    /// <summary>GPARAM id and time id to blend from.</summary>
    [FieldOffset(0x78)]
    [Source("set together with the other GPARAM pairs of the scene")]
    public fixed int ConfigFrom[2];

    /// <summary>GPARAM id and time id to blend to.</summary>
    [FieldOffset(0x80)]
    [Source("set together with the other GPARAM pairs of the scene")]
    public fixed int ConfigTo[2];

    [FieldOffset(0x88)]
    [Source("weight between the two GPARAM rows")]
    public float ConfigBlend;

    [FieldOffset(0x90)]
    [Source("constructed in place")]
    public GXDepthStencilBuffer DepthBuffer;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    [Source("class known from its constructor")]
    public GXRenderTarget2D* RenderTarget;
}
