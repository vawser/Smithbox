using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTargetVelocityRecorder. Its size isn't known: the struct ends at the last field found. Follows how fast a target moves, over the last updates</summary>
[GameClass("NS_SPRJ::CSTargetVelocityRecorder", Vtable = 0x2949288)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF40)]
public unsafe struct CSTargetVelocityRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The movement in each recorded update: 240 entries of 16 bytes, the last 4 bytes of each are its length in seconds. Starts at the next multiple of 16.</summary>
    [FieldOffset(0x8)]
    [Source("5AC4E0 puts the movement and the frame time of an update at the end")]
    public fixed byte History[3856];

    /// <summary>Number of recorded updates, at most 240.</summary>
    [FieldOffset(0xF18)]
    [Source("5AC4E0 raises it by one for each entry it adds and drops the oldest at 240")]
    public ulong HistoryCount;

    /// <summary>Position of the target in the update before.</summary>
    [FieldOffset(0xF20)]
    [Source("5AC6F0 moves Position here first; 5AC4B0 clears both")]
    public Vector4 PreviousPosition;

    /// <summary>Position of the target in this update.</summary>
    [FieldOffset(0xF30)]
    [Source("5AC6F0 stores its argument and records the difference to PreviousPosition")]
    public Vector4 Position;
}
