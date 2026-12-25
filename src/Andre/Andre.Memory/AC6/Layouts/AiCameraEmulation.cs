using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSAiThink points to at 0x64F0. It has no vtable, so the game doesn't tell its name. A camera that the AI turns like a player would.</summary>
[GameClass("CS::CSAiThink+64F0", Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct AiCameraEmulation
{
    /// <summary>Point the camera looks at.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 559560 builds it, 51A800 reads its position")]
    public CSFixedPosTarget AimTarget;

    /// <summary>How fast the camera turns up and down, in radians per second.</summary>
    [FieldOffset(0x94)]
    [Source("AI Lua SetCameraEmuSwingSpeedV")]
    public float SwingSpeedVertical;

    /// <summary>The target is in the picture.</summary>
    [FieldOffset(0x98)]
    [Source("AI Lua IsTargetInsideCamera; 51A800 aims through the camera only without it")]
    public bool IsTargetInside;

    /// <summary>How old the seen target position is, in seconds.</summary>
    [FieldOffset(0xC0)]
    [Source("AI Lua SetCameraTargetPastTime")]
    public float TargetPastTime;
}
