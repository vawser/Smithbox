using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0xE50. It has no vtable, so the game doesn't tell its name. State of the kept shadow map of one cascade.</summary>
[GameClass("GXSR::GXCascadedShadowScene+E50", Size = 0x1A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct ShadowCascadeCache
{
    /// <summary>0 nothing kept, 1 ready, 2 being drawn in parts.</summary>
    [FieldOffset(0x90)]
    [Source("label state in 23F0CB0; 23F66A0 sets and compares it (EE0 of the scene for cascade 0)")]
    public int State;

    [FieldOffset(0xB0)]
    [Source("23F66A0 and 23F22C0 set it when the shadow map of the cascade is finished (F00 of the scene for cascade 0)")]
    public bool IsNewlyDrawn;

    /// <summary>The kept shadow map no longer fits and has to be drawn again.</summary>
    [FieldOffset(0xB1)]
    [Source("23F60A0 sets it when the settings change; 23F80B0 clears it and starts the redraw (F01 of the scene for cascade 0)")]
    public bool IsRedrawRequested;

    /// <summary>Frames since the light was last checked without its threshold.</summary>
    [FieldOffset(0xB4)]
    [Source("23F66A0 adds 1 every frame and sets 0 at ForceUpdateWaitFrames or when a redraw is asked for; -1 after 23F80B0 (F04 of the scene for cascade 0)")]
    public int WaitedFrames;

    [FieldOffset(0xB8)]
    [Source("23F66A0 adds 1 each time it asks for a redraw because the light turned (F08 of the scene for cascade 0)")]
    public int LightChangeCount;
}
