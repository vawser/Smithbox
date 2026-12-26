using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldSfxManImp</summary>
[GameClass("NS_SPRJ::WorldSfxManImp", Vtable = 0x29ED328, Size = 0x14D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14D0)]
public unsafe struct WorldSfxMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World layout the effect areas are made from</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8A2EC0 takes the counts of areas and blocks from it")]
    public nint WorldInfo;

    /// <summary>Whether a map effect in view needs the shadow from above</summary>
    [FieldOffset(0x18)]
    [Source("8A0DD0 sets it when a shown map effect asks for it in its map data; 8A3700 clears it each frame")]
    public bool IsAboveShadowNeeded;

    /// <summary>Seconds the shadow from above stays on</summary>
    [FieldOffset(0x1C)]
    [Source("8A3700 sets it to 10 while +18 is set and counts it down; it keeps the render setting IsAboveShadowActive on")]
    public float AboveShadowTimeLeft;

    /// <summary>Number of map areas</summary>
    [FieldOffset(0x20)]
    [Source("from the world info; 8A3700 loops over +28 with it")]
    public int AreaCount;

    /// <summary>Array of the areas' effect data</summary>
    [FieldOffset(0x28)]
    [Source("8A2EC0 points it at +40; entries of 20h bytes, WorldAreaSfx")]
    public nint Areas;

    /// <summary>Number of map blocks</summary>
    [FieldOffset(0x30)]
    [Source("from the world info; number of entries at +38")]
    public int BlockCount;

    /// <summary>Array of the map blocks' effect data</summary>
    [FieldOffset(0x38)]
    [Source("8A2EC0 points it at +2C0; entries of 90h bytes, WorldBlockSfx")]
    public nint Blocks;

    /// <summary>Number of effects placed on the loaded blocks</summary>
    [FieldOffset(0x14C0)]
    [Source("8A26C0 adds the effects of each block; shown by the debug menu 8A0A70")]
    public int SfxCount;

    /// <summary>Number of those effects that are ready</summary>
    [FieldOffset(0x14C4)]
    [Source("8A26C0 counts the effects that are set up; shown by the debug menu 8A0A70")]
    public int ReadySfxCount;

    /// <summary>Number of those effects that are shown</summary>
    [FieldOffset(0x14C8)]
    [Source("8A26C0 counts the effects that are shown; shown by the debug menu 8A0A70")]
    public int ShownSfxCount;
}
