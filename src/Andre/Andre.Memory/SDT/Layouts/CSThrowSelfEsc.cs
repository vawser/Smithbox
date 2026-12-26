using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSThrowSelfEsc. Its size isn't known: the struct ends at the last field found. Counts the button presses and stick movements of a player who struggles in a grab</summary>
[GameClass("NS_SPRJ::CSThrowSelfEsc")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSThrowSelfEsc
{
    /// <summary>Seconds in which the inputs must be made; 0 turns the count off</summary>
    [FieldOffset(0x8)]
    [Source("debug text サイクル時間; 808600 stores it from ThrowParam.selfEscCycleTime, 803A00 skips the check while it is 0")]
    public float CheckInterval;

    /// <summary>Seconds since the inputs were last checked</summary>
    [FieldOffset(0xC)]
    [Source("debug text カレントサイクル時間; 808600 sets it to 0")]
    public float CheckTimer;

    /// <summary>Inputs needed within CheckInterval</summary>
    [FieldOffset(0x10)]
    [Source("debug text サイクルカウンタ; 808600 stores it from ThrowParam.selfEscCycleCnt")]
    public sbyte RequiredInputs;

    /// <summary>Inputs since the last check</summary>
    [FieldOffset(0x11)]
    [Source("debug text カレントサイクルカウンタ; 803A00 adds the inputs of each frame")]
    public sbyte InputCount;

    /// <summary>How far the stick must be moved for it to count</summary>
    [FieldOffset(0x14)]
    [Source("debug text 最大側 スティック距離の閾値")]
    public float StickHighLimit;

    /// <summary>How far the stick must come back for the movement to count</summary>
    [FieldOffset(0x18)]
    [Source("debug text 最小側 スティック距離の閾値")]
    public float StickLowLimit;

    /// <summary>Seconds since the last input, no more than 0.5</summary>
    [FieldOffset(0x1C)]
    [Source("808680 adds the frame time up to half a second and sets it back to 0 at an input")]
    public float IdleTime;
}
