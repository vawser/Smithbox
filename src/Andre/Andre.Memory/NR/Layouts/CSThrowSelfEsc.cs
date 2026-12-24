using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSThrowSelfEsc. Counts the button presses and stick movements of a player who struggles in a grab</summary>
[GameClass("CS::CSThrowSelfEsc", Vtable = 0x2C14C30, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSThrowSelfEsc
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Throw state this belongs to</summary>
    [FieldOffset(0x8)]
    [Source("constructor 4973C0 stores it, 497440 weakens the grab through it with 493A70")]
    public CSThrowNode* ThrowNode;

    /// <summary>Seconds in which the inputs must be made; 0 turns the count off</summary>
    [FieldOffset(0x10)]
    [Source("function 497440 checks the inputs when CheckTimer reaches it; 494F80 skips the whole check while it is 0, as the constructor leaves it")]
    public float CheckInterval;

    /// <summary>Seconds since the inputs were last checked</summary>
    [FieldOffset(0x14)]
    [Source("function 497440 adds the frame time and starts again at 0 when it reaches CheckInterval")]
    public float CheckTimer;

    /// <summary>Inputs needed within CheckInterval</summary>
    [FieldOffset(0x18)]
    [Source("function 497440 weakens the grab only when InputCount has reached it")]
    public sbyte RequiredInputs;

    /// <summary>Inputs since the last check</summary>
    [FieldOffset(0x19)]
    [Source("function 497440 adds the inputs of each frame and clears it at each check")]
    public sbyte InputCount;

    /// <summary>How far the stick must be moved for it to count</summary>
    [FieldOffset(0x1C)]
    [Source("function 497440 counts a stick movement when the stick was above it; the constructor sets 0.8")]
    public float StickHighLimit;

    /// <summary>How far the stick must come back for the movement to count</summary>
    [FieldOffset(0x20)]
    [Source("function 497440 counts a stick movement once the stick is back below it; the constructor sets 0.3")]
    public float StickLowLimit;

    /// <summary>Seconds since the last input</summary>
    [FieldOffset(0x24)]
    [Source("function 497440 adds the frame time and clears it at each input; StruggleRate falls once it reaches 0.5")]
    public float IdleTime;

    /// <summary>Farthest the stick was moved since the last counted movement</summary>
    [FieldOffset(0x28)]
    [Source("function 497440 keeps the largest stick value and clears it after a counted movement")]
    public float StickPeak;

    /// <summary>How hard the player struggles, 0 to 1</summary>
    [FieldOffset(0x2C)]
    [Source("function 497440 adds 0.08 for each input and takes 0.05 off while there is none, within 0 and 1")]
    public float StruggleRate;
}
