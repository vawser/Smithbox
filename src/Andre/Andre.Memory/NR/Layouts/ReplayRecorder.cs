using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::ReplayRecorder. Its size isn't known: the struct ends at the last field found. Records the last movements of the player as frames for a replay ghost.</summary>
[GameClass("CS::ReplayRecorder")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5E0)]
public unsafe struct ReplayRecorder
{
    [FieldOffset(0x0)]
    [Source("constructor argument")]
    public PlayerIns* Owner;

    /// <summary>Oldest recorded frame; the rest follow through a pointer at 0x458.</summary>
    [FieldOffset(0x10)]
    [Source("4EFB70 and 4F1070 take the oldest frame off here")]
    public nint FirstFrame;

    /// <summary>Newest recorded frame.</summary>
    [FieldOffset(0x18)]
    [Source("16419D0 adds the new frame behind it")]
    public nint LastFrame;

    [FieldOffset(0x20)]
    [Source("dropped frames go back to this list")]
    public nint FirstFreeFrame;

    [FieldOffset(0x28)]
    [Source("dropped frames are added behind it")]
    public nint LastFreeFrame;

    [FieldOffset(0x34)]
    [Source("raised by 16419D0, lowered for each dropped frame")]
    public int FrameCount;

    /// <summary>In seconds.</summary>
    [FieldOffset(0x38)]
    [Source("4F0360 records a frame when it reaches one sixth of a second, or sooner when the action changes")]
    public float TimeSinceLastFrame;

    /// <summary>Where the replay starts, relative to its map.</summary>
    [FieldOffset(0x3C)]
    [Source("set with the first frame; when old frames are dropped 4F1070 takes it from the oldest frame left with a usable position")]
    public fixed float StartPosition[3];

    /// <summary>Direction the player faced there, in radians.</summary>
    [FieldOffset(0x48)]
    [Source("taken with StartPosition")]
    public float StartYaw;

    /// <summary>Map of the start position.</summary>
    [FieldOffset(0x4C)]
    [Source("taken with StartPosition, -1 before the first")]
    public int StartMapId;

    /// <summary>Not named yet. Seen: compared with -1.</summary>
    [FieldOffset(0x5C)]
    public uint Unk_5C;

    /// <summary>Animation states for the frame that is being recorded.</summary>
    [FieldOffset(0x1F0)]
    [Source("4EF8D0 clears it with the same function as RideBehaviorStates")]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char BehaviorStates;

    /// <summary>Animation states of the mount for the frame that is being recorded.</summary>
    [FieldOffset(0x4B0)]
    [Source("same use as in ER, function 4EF8D0")]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char RideBehaviorStates;
}
