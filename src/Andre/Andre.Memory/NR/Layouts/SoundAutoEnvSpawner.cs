using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSSoundImp points to at 0x318. It has no vtable, so the game doesn't tell its name. Plays random environment sounds around the player from AutoCreateEnvSoundParam</summary>
[GameClass("CS::CSSoundImp+318")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct SoundAutoEnvSpawner
{
    /// <summary>Whether a cutscene is playing, which stops new sounds</summary>
    [FieldOffset(0x0)]
    [Source("no sounds are started while it is set")]
    public bool IsCutscenePlaying;

    /// <summary>Whether random environment sounds are started</summary>
    [FieldOffset(0x1)]
    [Source("EE3E60 starts no sounds without it, but still ages and removes the running ones")]
    public bool IsEnabled;

    /// <summary>Request to stop all random environment sounds</summary>
    [FieldOffset(0x2)]
    [Source("the update removes every sound and clears it")]
    public bool IsClearRequested;

    /// <summary>Most random sounds at one time</summary>
    [FieldOffset(0x4)]
    [Source("4, compared with the list count")]
    public int MaxSounds;

    /// <summary>Seconds since the last sound was started</summary>
    [FieldOffset(0x8)]
    [Source("adds the frame time, compared with +C")]
    public float SpawnTimer;

    /// <summary>Seconds until the next sound is started</summary>
    [FieldOffset(0xC)]
    [Source("random value between +10 and +14")]
    public float NextSpawnInterval;

    /// <summary>Shortest time between two sounds in seconds</summary>
    [FieldOffset(0x10)]
    [Source("lower bound of the roll into +C in EE3E60 and EE3D40")]
    public float MinInterval;

    /// <summary>Longest time between two sounds in seconds</summary>
    [FieldOffset(0x14)]
    [Source("upper bound of the roll into +C in EE3E60 and EE3D40")]
    public float MaxInterval;

    /// <summary>Shortest distance of a new sound from the player in metres</summary>
    [FieldOffset(0x18)]
    [Source("lower bound of the distance roll in EE47D0")]
    public float MinDistance;

    /// <summary>Longest distance of a new sound from the player in metres</summary>
    [FieldOffset(0x1C)]
    [Source("upper bound of the distance roll in EE47D0")]
    public float MaxDistance;

    /// <summary>Smallest angle in degrees of a new sound to either side of the way the camera looks.</summary>
    [FieldOffset(0x20)]
    [Source("8, lower bound of a roll that gets a random sign and is added to the camera's yaw")]
    public float MinAngle;

    /// <summary>Largest angle in degrees of a new sound to either side of the way the camera looks; 180 allows sounds right behind it.</summary>
    [FieldOffset(0x24)]
    [Source("150, upper bound of the same roll")]
    public float MaxAngle;

    /// <summary>Length of the ray that puts a sound on the ground, in metres</summary>
    [FieldOffset(0x28)]
    [Source("100, length of the downward ray")]
    public float GroundRayLength;

    /// <summary>Collision filter of the ground ray</summary>
    [FieldOffset(0x2C)]
    [Source("0 from the constructor (with +28), passed as the filter to the physics ray cast DAC580")]
    public int CollisionFilter;

    /// <summary>List of the random sounds playing (allocator, head and count)</summary>
    [FieldOffset(0x30)]
    [Source("list {allocator, head, count} of the running sounds")]
    public nint SoundList;

    /// <summary>Head node of the random sound list</summary>
    [FieldOffset(0x38)]
    [Source("std::list head of +30")]
    public nint SoundListHead;

    /// <summary>Number of random sounds playing</summary>
    [FieldOffset(0x40)]
    [Source("std::list count of +30")]
    public long SoundCount;

    /// <summary>Debug: draw the sounds</summary>
    [FieldOffset(0x4C)]
    [Source("gates the debug drawing")]
    public bool IsDebugDrawOn;

    /// <summary>Debug: show text for the sounds</summary>
    [FieldOffset(0x4D)]
    [Source("gates the debug text")]
    public bool IsDebugTextOn;

    /// <summary>Debug: keep sounds that have finished</summary>
    [FieldOffset(0x4E)]
    [Source("EE4058 skips the removal of finished sounds when it is set")]
    public bool KeepsFinishedSounds;

    /// <summary>Debug: common place type to use; -1 = none</summary>
    [FieldOffset(0x50)]
    [Source("used instead of the current type when it isn't -1")]
    public int ForcedCommonPlaceType;
}
