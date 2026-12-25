using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWaterInteractionManager. Simulates the waves characters make when they move through water.</summary>
[GameClass("GXSR::GXWaterInteractionManager", Vtable = 0x2F11198, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct GXWaterInteractionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1A11030 makes the default simulation with it, 1A10B50 frees the dummy handle through its owner")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("list allocator, 1A10090")]
    public nint InteractionsAllocator;

    /// <summary>List of the running water interactions.</summary>
    [FieldOffset(0x18)]
    [Source("1A11AD0 goes through the list; 1A12760 destroys one entry")]
    public nint InteractionsBegin;

    [FieldOffset(0x20)]
    [Source("1A12620 moves it back by one entry when it removes one")]
    public nint InteractionsEnd;

    [FieldOffset(0x28)]
    [Source("third pointer of the list, 1A10090")]
    public nint InteractionsCapacityEnd;

    /// <summary>The simulation that moves the waves this frame.</summary>
    [FieldOffset(0x30)]
    [Source("1A11AD0 steps the simulation it holds")]
    public nint CurrentSimulation;

    [FieldOffset(0x38)]
    [Source("1A11030 makes it with an empty material patch; 1A11AD0 does nothing without it")]
    public nint DefaultSimulation;

    [FieldOffset(0x40)]
    [Source("1A11030 makes a GXDummyWaterInteractionHandle")]
    public nint DummyHandle;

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
    [Source("list allocator, 1A10090")]
    public nint RemovedHandlesAllocator;

    /// <summary>List of handles waiting to be removed.</summary>
    [FieldOffset(0x68)]
    [Source("1A12620 finds each one's entry in the list of interactions, destroys both, and empties the list")]
    public nint RemovedHandlesBegin;

    [FieldOffset(0x70)]
    [Source("1A12620 sets it back to the start")]
    public nint RemovedHandlesEnd;

    [FieldOffset(0x78)]
    [Source("third pointer of the list, 1A10090")]
    public nint RemovedHandlesCapacityEnd;

    [FieldOffset(0x88)]
    [Source("RTTI of the embedded lock")]
    public DLPlainLightMutex Lock;

    /// <summary>Memory of the wave textures in bytes.</summary>
    [FieldOffset(0xB8)]
    [Source("1A11AD0 adds up the sizes the simulations give")]
    public int MemorySize;

    /// <summary>Memory of the wave textures in megabytes.</summary>
    [FieldOffset(0xBC)]
    [Source("1A11AD0 sets it to MemorySize shifted right by 20")]
    public int MemorySizeMB;

    /// <summary>Advances the waves by TimeStep every frame; off uses the real frame time.</summary>
    [FieldOffset(0xCD)]
    [Source("1A11AD0 takes TimeStep when it is set and GXRenderingSystem's FrameTime when not, on by default")]
    public bool UsesFixedTimeStep;

    /// <summary>Seconds the simulation advances per frame while UsesFixedTimeStep is on.</summary>
    [FieldOffset(0xD0)]
    [Source("1A11AD0 passes it to the simulation while the flag at CD is set and the frame time otherwise, 1/30 by default")]
    public float TimeStep;

    [FieldOffset(0xD4)]
    [Source("1A114E0 counts the time without waves only while it is set")]
    public bool ResetsWhenIdle;

    /// <summary>Seconds without waves before the simulation resets.</summary>
    [FieldOffset(0xE0)]
    [Source("1A114E0 resets the simulation when its idle time is above it, 5 by default")]
    public float IdleTimeLimit;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0xE8)]
    public ulong Unk_E8;
}
