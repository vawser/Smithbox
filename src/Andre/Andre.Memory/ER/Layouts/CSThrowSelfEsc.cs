using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSThrowSelfEsc. Counts the button presses and stick movements of a player who struggles in a grab</summary>
[GameClass("CS::CSThrowSelfEsc", Vtable = 0x2A40AA0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSThrowSelfEsc
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Throw state this belongs to</summary>
    [FieldOffset(0x8)]
    [Source("constructor 486B0D stores it, 486B90 weakens the grab through it with 483190")]
    public CSThrowNode* ThrowNode;

    /// <summary>Seconds in which the inputs must be made; 0 turns the count off</summary>
    [FieldOffset(0x10)]
    [Source("486B90 checks the inputs when CheckTimer reaches it; 484460 skips the whole check while it is 0")]
    public float CheckInterval;

    /// <summary>Seconds since the inputs were last checked</summary>
    [FieldOffset(0x14)]
    [Source("486B90 adds the frame time")]
    public float CheckTimer;

    /// <summary>Inputs needed within CheckInterval</summary>
    [FieldOffset(0x18)]
    [Source("486B90 compares InputCount with it")]
    public sbyte RequiredInputs;

    /// <summary>Inputs since the last check</summary>
    [FieldOffset(0x19)]
    [Source("486B90 adds the inputs of each frame")]
    public sbyte InputCount;

    /// <summary>How far the stick must be moved for it to count</summary>
    [FieldOffset(0x1C)]
    [Source("486D00 compares StickPeak with it; the constructor sets 0.8")]
    public float StickHighLimit;

    /// <summary>How far the stick must come back for the movement to count</summary>
    [FieldOffset(0x20)]
    [Source("486D00 compares the stick with it; the constructor sets 0.3")]
    public float StickLowLimit;

    /// <summary>Seconds since the last input, no more than 0.5</summary>
    [FieldOffset(0x24)]
    [Source("486C30 adds the frame time up to half a second and sets it back to 0")]
    public float IdleTime;

    /// <summary>Farthest the stick was moved since the last counted movement</summary>
    [FieldOffset(0x28)]
    [Source("486D00 keeps the largest stick value")]
    public float StickPeak;

    /// <summary>How hard the player struggles, 0 to 1</summary>
    [FieldOffset(0x2C)]
    [Source("486B90 replaces it with the value of 486C30, which adds 0.08 for each input, takes 0.05 off each frame once there was none for half a second and keeps it within 0 and 1")]
    public float StruggleRate;
}
