using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXWaveTerrain</summary>
[GameClass("GXSR::GXWaveTerrain", Vtable = 0x324DD70, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXWaveTerrain
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Picture of the ground under the sea, seen from above.</summary>
    [FieldOffset(0x8)]
    [Source("249F70 makes it with 1024 by 1024 pixels; 24A3D0 draws the map models into it")]
    public GXRenderToTexture* TerrainTexture;

    /// <summary>Camera that looks down on the sea.</summary>
    [FieldOffset(0x10)]
    [Source("249F70 makes it with 90h bytes; 24A3D0 draws TerrainTexture with it")]
    public nint Camera;

    [FieldOffset(0x18)]
    [Source("24B580 copies GXSeaWaveRenderObj+10 here")]
    public nint Allocator;

    /// <summary>How far from the camera the ground is drawn, in metres.</summary>
    [FieldOffset(0x20)]
    [Source("24A170 limits AreaDepth to it; starts at 512")]
    public float MaxAreaDepth;

    [FieldOffset(0x24)]
    [Source("24A170 works it out from the view angle and AreaDepth; 249F70 uses it as the camera's width")]
    public float AreaWidth;

    [FieldOffset(0x28)]
    [Source("24A170 sets it to the view distance, MaxAreaDepth at most")]
    public float AreaDepth;

    /// <summary>Graphics memory in use, in bytes.</summary>
    [FieldOffset(0x2C)]
    [Source("249F70 adds up the sizes of the two images of TerrainTexture")]
    public uint MemorySize;

    [FieldOffset(0x30)]
    [Source("249F00 releases it with 123500, which works on a GuiFramework::GUIObject; 24B740 clears it when it makes the terrain")]
    public nint DebugMenu;
}
