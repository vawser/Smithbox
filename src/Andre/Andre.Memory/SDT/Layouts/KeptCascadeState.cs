using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What GXSR::GXCascadedShadowScene points to at 0xE20. It has no vtable, so the game doesn't tell its name. Progress of a kept shadow map, whose drawing can be spread over several frames.</summary>
[GameClass("GXSR::GXCascadedShadowScene+E20", Size = 0x620)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x620)]
public unsafe struct KeptCascadeState
{
    /// <summary>0 has to be drawn, 1 finished, 2 being drawn over several frames.</summary>
    [FieldOffset(0x480)]
    [Source("label \"state\" in 207220; 204B10 sets 2 when it starts a drawing over several frames, and 1 when the last step or a drawing in one go is done; 203450 clears it")]
    public int State;

    /// <summary>Which part of the map is drawn next.</summary>
    [FieldOffset(0x488)]
    [Source("label \"divisionIdx\" in 207220; 204B10 counts it up and clears it at the last step")]
    public int DrawStep;

    /// <summary>Direction of the light the map before the one in progress was drawn with.</summary>
    [FieldOffset(0x5E0)]
    [Source("204B10 copies ShownLightDirection here before it starts a drawing over several frames; 203450 copies it back when that drawing is given up")]
    public Vector4 PreviousLightDirection;

    /// <summary>Direction of the light the map was drawn with.</summary>
    [FieldOffset(0x5F0)]
    [Source("204B10 stores the direction it draws with; 204580 compares it with the current direction")]
    public Vector4 ShownLightDirection;

    [FieldOffset(0x600)]
    [Source("204580 stores the current light direction here when it asks for a redraw, and otherwise goes on with this one")]
    public Vector4 WantedLightDirection;

    /// <summary>The map is finished with this frame's drawing.</summary>
    [FieldOffset(0x610)]
    [Source("204580 sets it when DrawStep is the last one, or when the map is drawn in one go")]
    public bool IsLastStep;

    [FieldOffset(0x611)]
    [Source("204B10 sets it when it has drawn the map for the first time, in one go or its first part; 2042B0 and 204580 use ShownLightDirection only with it")]
    public bool HasMap;

    [FieldOffset(0x612)]
    [Source("203450 sets it while State is not 0; 204580 then clears a finished map so that it is drawn anew")]
    public bool IsRestartRequested;

    /// <summary>Frames since a redraw was last asked for or the wait last ran out; -1 after the kept map was cleared.</summary>
    [FieldOffset(0x614)]
    [Source("204580 counts it up every frame and when it reaches the menu's ForceUpdateWaitFrame (30) it starts over and asks for a redraw if the light has moved; 203450 sets -1")]
    public int FramesSinceRedraw;

    /// <summary>Number of redraws asked for because the light moved.</summary>
    [FieldOffset(0x618)]
    [Source("204580 counts it up when the light has turned far enough or long enough ago; 27D9F0 starts the fade when it changes")]
    public int RedrawCount;
}
