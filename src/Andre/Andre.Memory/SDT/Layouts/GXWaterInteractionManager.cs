using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXWaterInteractionManager. Simulates the waves characters make when they move through water.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x3244498, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1D5F20 stores its argument")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("list allocator, 1D5F20")]
    public nint InteractionsAllocator;

    /// <summary>List of the running water interactions.</summary>
    [FieldOffset(0x18)]
    [Source("1D6E10 goes through the list; 1D77C0 destroys one entry")]
    public nint InteractionsBegin;

    [FieldOffset(0x20)]
    [Source("1D6780 moves it back by one entry when it removes one")]
    public nint InteractionsEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the list, 1D5F20")]
    public nint InteractionsCapacityEnd;

    /// <summary>The simulation that moves the waves this frame.</summary>
    [FieldOffset(0x30)]
    [Source("1D6E10 steps the simulation it holds")]
    public nint CurrentSimulation;

    [FieldOffset(0x38)]
    [Source("1D5F20 makes it; 1D6E10 does nothing without it")]
    public nint DefaultSimulation;

    [FieldOffset(0x48)]
    [Source("1D6E10 runs only when this and the WaterInteraction quality setting are on")]
    public bool IsEnabled;

    /// <summary>Metres one pixel of the wave texture covers.</summary>
    [FieldOffset(0x4C)]
    [Source("label Texel Size and default 0.02 in 2D0780")]
    public float TexelSize;

    /// <summary>Width and height of the wave texture in pixels.</summary>
    [FieldOffset(0x50)]
    [Source("label Texture Resolution and default 2048 in 2D0780")]
    public int TextureResolution;

    /// <summary>When true, IsEnabled, TexelSize and TextureResolution keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x54)]
    [Source("label IgnoreParamFromOutside in 1D7A30; the constructor sets 0")]
    public bool IgnoresSettings;

    [FieldOffset(0x58)]
    [Source("RTTI of the embedded lock")]
    public DLPlainLightMutex Lock;

    /// <summary>Memory of the wave textures in bytes.</summary>
    [FieldOffset(0x88)]
    [Source("1D6E10 adds up the sizes the simulations give")]
    public int MemorySize;

    /// <summary>Memory of the wave textures in megabytes.</summary>
    [FieldOffset(0x8C)]
    [Source("1D6E10 divides MemorySize by 1048576; label Use Memory Size[MB] in 1D7A30")]
    public int MemorySizeMB;

    /// <summary>Test value the debug menu can give to the water interactions.</summary>
    [FieldOffset(0x90)]
    [Source("label Override WaveSpeed in 1D7A30; the constructor sets 3.5")]
    public float DebugWaveSpeed;

    /// <summary>Off freezes the waves.</summary>
    [FieldOffset(0x94)]
    [Source("1D6E10 advances the waves only when it is set; label Update HeightMap in 1D7A30")]
    public bool IsSimulationEnabled;

    /// <summary>Most steps the waves are advanced in one frame.</summary>
    [FieldOffset(0x98)]
    [Source("1D6E10 hands it to the simulation; label Iterate Max in 1D7A30; the constructor sets 4")]
    public int MaxIterations;

    [FieldOffset(0x9C)]
    [Source("label Use New Normal Shader in 1D7A30; the constructor sets 1")]
    public bool UsesNewNormalShader;

    /// <summary>Advances the waves by TimeStep every frame; off uses the real frame time.</summary>
    [FieldOffset(0x9D)]
    [Source("1D6E10 takes TimeStep when it is set and GXRenderingSystem's FrameTime when not; the constructor sets 1")]
    public bool UsesFixedTimeStep;

    /// <summary>Seconds the simulation advances per frame while UsesFixedTimeStep is on.</summary>
    [FieldOffset(0xA0)]
    [Source("1D6E10 passes it to the simulation while UsesFixedTimeStep is set and the frame time otherwise, 1/30 by default")]
    public float TimeStep;

    [FieldOffset(0xA4)]
    [Source("1D7420 counts the time without waves only while it is set")]
    public bool ResetsWhenIdle;

    /// <summary>Seconds without waves before the simulation resets.</summary>
    [FieldOffset(0xB0)]
    [Source("1D7420 resets the simulation when its idle time is above it, 5 by default")]
    public float IdleTimeLimit;

    [FieldOffset(0xB8)]
    [Source("1D6090 releases it with 123500, which works on a GuiFramework::GUIObject; the constructor 1D5F20 clears it")]
    public nint DebugMenu;
}
