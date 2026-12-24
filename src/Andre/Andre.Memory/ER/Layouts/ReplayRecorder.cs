using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ReplayRecorder. Records the last movements of the player as frames for a replay ghost.</summary>
[GameClass("CS::ReplayRecorder", Vtable = 0x2A4CA40, Size = 0x860)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x860)]
public unsafe struct ReplayRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("constructor argument")]
    public PlayerIns* Owner;

    /// <summary>All frames in one block.</summary>
    [FieldOffset(0x18)]
    [Source("constructor allocates them, 4E5150 frees them")]
    public nint Frames;

    /// <summary>Oldest recorded frame; the rest follow through a pointer at 0x240.</summary>
    [FieldOffset(0x20)]
    [Source("4E5580 and 4E6600 take the oldest frame off here")]
    public nint FirstFrame;

    /// <summary>Newest recorded frame.</summary>
    [FieldOffset(0x28)]
    [Source("4E5430 adds the new frame behind it")]
    public nint LastFrame;

    [FieldOffset(0x30)]
    [Source("dropped frames go back to this list")]
    public nint FirstFreeFrame;

    [FieldOffset(0x38)]
    [Source("dropped frames are added behind it")]
    public nint LastFreeFrame;

    [FieldOffset(0x44)]
    [Source("raised by 4E5430, lowered for each dropped frame")]
    public int FrameCount;

    /// <summary>In seconds.</summary>
    [FieldOffset(0x48)]
    [Source("4E5BD0 records a frame when it reaches one sixth of a second, or sooner when the action changes")]
    public float TimeSinceLastFrame;

    /// <summary>Where the replay starts, relative to its map.</summary>
    [FieldOffset(0x4C)]
    [Source("set with the first frame; when old frames are dropped 4E6600 takes it from the oldest frame left with a usable position")]
    public fixed float StartPosition[3];

    /// <summary>Direction the player faced there, in radians.</summary>
    [FieldOffset(0x58)]
    [Source("taken with StartPosition")]
    public float StartYaw;

    /// <summary>Map of the start position.</summary>
    [FieldOffset(0x5C)]
    [Source("taken with StartPosition, -1 before the first")]
    public int StartMapId;

    /// <summary>Animation states for the frame that is being recorded.</summary>
    [FieldOffset(0x2C0)]
    [Source("4E66B0 fills it from the player, 4E5BD0 packs it into the new frame and empties it")]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char BehaviorStates;

    /// <summary>Animation states of the mount for the frame that is being recorded.</summary>
    [FieldOffset(0x6B0)]
    [Source("4E66B0 fills it from the character the player rides, 4E5BD0 packs it into the new frame and empties it")]
    public NetPackingVector_BehaviorStateSyncInfo_unsigned_char RideBehaviorStates;

    [FieldOffset(0x851)]
    [Source("4E5BD0 takes the start position anew and clears it")]
    public bool RestartRequested;
}
