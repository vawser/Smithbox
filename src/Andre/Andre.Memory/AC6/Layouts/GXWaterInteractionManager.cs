using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXWaterInteractionManager. Simulates the waves characters make when they move through water.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x3E6A9F0, Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("2438580 makes the default simulation with it, 24380F0 frees the dummy handle through its owner")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("list allocator, 2436680")]
    public nint InteractionsAllocator;

    /// <summary>List of the running water interactions.</summary>
    [FieldOffset(0x18)]
    [Source("2438D80 goes through the list; 24398A0 destroys one entry")]
    public nint InteractionsBegin;

    [FieldOffset(0x20)]
    [Source("2439760 moves it back by one entry when it removes one")]
    public nint InteractionsEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the list, 2436680")]
    public nint InteractionsCapacityEnd;

    /// <summary>The simulation that moves the waves this frame.</summary>
    [FieldOffset(0x30)]
    [Source("2438D80 steps the simulation it holds")]
    public nint CurrentSimulation;

    [FieldOffset(0x38)]
    [Source("2438580 makes it with an empty material patch; 2438D80 does nothing without it")]
    public nint DefaultSimulation;

    [FieldOffset(0x60)]
    [Source("2438D80 runs only when this and the WaterInteraction quality setting are on")]
    public bool IsEnabled;

    /// <summary>Metres one pixel of the wave texture covers.</summary>
    [FieldOffset(0x64)]
    [Source("label Texel Size in its menu 2436FB0; default 0.02")]
    public float TexelSize;

    /// <summary>Width and height of the wave texture in pixels.</summary>
    [FieldOffset(0x68)]
    [Source("label Texture Resolution in its menu 2436FB0; default 2048")]
    public int TextureResolution;

    [FieldOffset(0x70)]
    [Source("list allocator, 2436680")]
    public nint RemovedHandlesAllocator;

    /// <summary>List of handles waiting to be removed.</summary>
    [FieldOffset(0x78)]
    [Source("2439760 finds each one's entry in the list of interactions, destroys both, and empties the list")]
    public nint RemovedHandlesBegin;

    [FieldOffset(0x80)]
    [Source("2439760 sets it back to the start")]
    public nint RemovedHandlesEnd;

    [FieldOffset(0x88)]
    [Source("third pointer of the list, 2436680")]
    public nint RemovedHandlesCapacityEnd;

    /// <summary>When true, the settings keep their values and new ones are not copied in.</summary>
    [FieldOffset(0x90)]
    [Source("label IgnoreParamFromOutside in 2436FB0")]
    public bool IgnoresSettings;

    [FieldOffset(0x98)]
    [Source("the constructor 2436680 calls the lock's constructor 293CEC0 on it")]
    public DLPlainLightMutex Lock;

    /// <summary>Memory of the wave textures in bytes.</summary>
    [FieldOffset(0xC8)]
    [Source("2438D80 adds up the sizes the simulations give")]
    public int MemorySize;

    /// <summary>Memory of the wave textures in megabytes.</summary>
    [FieldOffset(0xCC)]
    [Source("2438D80 sets it to MemorySize shifted right by 20")]
    public int MemorySizeMB;

    /// <summary>Debug: speed of the waves in place of the usual one.</summary>
    [FieldOffset(0xD0)]
    [Source("label Override WaveSpeed in 2436FB0")]
    public float WaveSpeedOverride;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0xD4)]
    [Source("label Update HeightMap in 2436FB0")]
    public bool UpdatesHeightMap;

    /// <summary>Most simulation steps per frame.</summary>
    [FieldOffset(0xD8)]
    [Source("label Iterate Max in 2436FB0")]
    public int IterationMax;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0xDC)]
    [Source("label Use New Normal Shader in 2436FB0")]
    public bool UsesNewNormalShader;

    /// <summary>Advances the waves by TimeStep every frame; off uses the real frame time.</summary>
    [FieldOffset(0xDD)]
    [Source("2438D80 takes TimeStep when it is set and GXRenderingSystem's FrameTime when not, on by default")]
    public bool UsesFixedTimeStep;

    /// <summary>Seconds the simulation advances per frame while UsesFixedTimeStep is on.</summary>
    [FieldOffset(0xE0)]
    [Source("2438D80 passes it to the simulation while UsesFixedTimeStep is set and the frame time otherwise, 1/30 by default")]
    public float TimeStep;

    [FieldOffset(0xE4)]
    [Source("24389F0 counts the time without waves only while it is set")]
    public bool ResetsWhenIdle;

    /// <summary>0 reset, 1 waiting for new waves, 2 in use this frame.</summary>
    [FieldOffset(0xE8)]
    [Source("24389F0 sets 2 while a wave is running, 1 while it counts IdleTime and 0 after the reset; at 0 nothing is drawn any more")]
    public int IdleState;

    /// <summary>Seconds since the last wave.</summary>
    [FieldOffset(0xEC)]
    [Source("24389F0 adds the frame time; above IdleTimeLimit it resets the simulation")]
    public float IdleTime;

    /// <summary>Seconds without waves before the simulation resets.</summary>
    [FieldOffset(0xF0)]
    [Source("24389F0 resets the simulation when its idle time is above it, 5 by default")]
    public float IdleTimeLimit;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;
}
