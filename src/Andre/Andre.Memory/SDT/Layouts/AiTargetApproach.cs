using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x7B50. It has no vtable, so the game doesn't tell its name. How fast the current target comes nearer.</summary>
[GameClass("NS_SPRJ::SprjAiThink+7B50", Size = 0x210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x210)]
public unsafe struct AiTargetApproach
{
    [FieldOffset(0x0)]
    [Source("constructor 5B21A0")]
    public CSAiThink* AiThink;

    /// <summary>Metres per second; positive while the target comes nearer.</summary>
    [FieldOffset(0x8)]
    [Source("5B5180 stores the average of Samples, in which newer ones count up to three times as much; AI Lua GetTargetApproachSpeed returns it (5B3E50)")]
    public float ApproachSpeed;

    /// <summary>Speeds of the last frames.</summary>
    [FieldOffset(0xC)]
    [Source("5B5180 writes 30 of them in turn")]
    public fixed float Samples[120];

    /// <summary>Sample that is written next.</summary>
    [FieldOffset(0x1EC)]
    [Source("5B5180")]
    public int NextSample;

    [FieldOffset(0x1F0)]
    [Source("5B5180 sets it when it comes back to the first sample")]
    public bool HasAllSamples;

    /// <summary>Handle of the target.</summary>
    [FieldOffset(0x1F4)]
    [Source("5B5180 starts again when the current target has another one")]
    public int TargetHandle;

    /// <summary>Place of the target at the last update.</summary>
    [FieldOffset(0x200)]
    [Source("5B5180")]
    public Vector4 LastTargetPosition;
}
