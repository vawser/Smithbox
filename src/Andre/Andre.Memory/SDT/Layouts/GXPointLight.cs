using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXPointLight. Light that shines in every direction.</summary>
[GameClass("GXSR::GXPointLight", Vtable = 0x3249318, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct GXPointLight
{
    [FieldOffset(0x0)]
    public GXLightBase Base;

    [FieldOffset(0x190)]
    [Source("debug menu 210140 lists it as \"Position\"; 20FC80 moves it")]
    public Vector3 Position;

    /// <summary>Distance the light reaches.</summary>
    [FieldOffset(0x19C)]
    [Source("debug menu 210140 lists it as \"Radius\"; 20FD10 returns it")]
    public float Radius;

    /// <summary>Point the shadow is drawn from.</summary>
    [FieldOffset(0x1A0)]
    [Source("debug menu 210140 lists it under \"Shadow Position\"; 20FC80 moves it with Position")]
    public Vector3 ShadowPosition;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss GXSR::GXPointLight+1AC).</summary>
    [FieldOffset(0x1AC)]
    public float Unk_1AC;

    /// <summary>Shortest time in seconds for the light to fade down and come back.</summary>
    [FieldOffset(0x1C4)]
    [Source("debug menu 387F80 lists it as \"blinkCycleMin\"; 387DF0 takes a random length from it to BlinkCycleMax")]
    public float BlinkCycleMin;

    /// <summary>Longest time in seconds for the light to fade down and come back.</summary>
    [FieldOffset(0x1C8)]
    [Source("debug menu 387F80 lists it as \"blinkCycleMax\"; no blinking when both are 0 (387DF0)")]
    public float BlinkCycleMax;

    /// <summary>Lowest brightness while blinking.</summary>
    [FieldOffset(0x1CC)]
    [Source("debug menu 387F80 lists it as \"blinkFactorMin\"; starts at 1")]
    public float BlinkFactorMin;

    /// <summary>Highest brightness while blinking.</summary>
    [FieldOffset(0x1D0)]
    [Source("387DF0 goes from it down to BlinkFactorMin and back in each cycle; the constructor sets 1")]
    public float BlinkFactorMax;

    /// <summary>Length of the current blink: from full brightness down to the lowest and back.</summary>
    [FieldOffset(0x1D4)]
    [Source("387DF0 picks the next one between BlinkCycleMin and BlinkCycleMax")]
    public float BlinkCycle;

    /// <summary>Time since the current blink began.</summary>
    [FieldOffset(0x1D8)]
    [Source("387DF0 sets it to 0 and picks a new length once it is above BlinkCycle")]
    public float BlinkTimer;

    /// <summary>Current brightness from the blinking.</summary>
    [FieldOffset(0x1DC)]
    [Source("387DF0 sets it to 1 without blinking; 388130 uses it for the drawn light")]
    public float BlinkFactor;

    /// <summary>The shadow is drawn from ShadowPosition.</summary>
    [FieldOffset(0x1E0)]
    [Source("debug menu 210140 lists it as \"Enable\" under \"Shadow Position\"; 20FC80 leaves ShadowPosition alone without it")]
    public bool HasShadowPosition;
}
