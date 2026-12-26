using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ReplayRecorder. Records the player's movement for the ghosts other players see</summary>
[GameClass("NS_SPRJ::ReplayRecorder", Vtable = 0x2A2E1D0, Size = 0x76D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x76D0)]
public unsafe struct ReplayRecorder
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Linked list of the packed character data of each frame.</summary>
    [FieldOffset(0x10)]
    [Source("A3BC90 adds one entry per frame")]
    public nint FrameData;

    /// <summary>Number of entries in FrameData.</summary>
    [FieldOffset(0x18)]
    [Source("A3BC90 raises it, A3CD20 lowers it")]
    public long FrameDataCount;

    /// <summary>Number of frames at which the oldest is dropped.</summary>
    [FieldOffset(0x20)]
    [Source("constructor A3A490 stores its argument; A3BC90 drops the oldest frames after adding one while there are this many")]
    public int MaxFrameCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A3C930.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Linked list of the frame headers.</summary>
    [FieldOffset(0x30)]
    [Source("A3BC90 adds one entry per frame")]
    public nint Frames;

    /// <summary>Number of recorded frames.</summary>
    [FieldOffset(0x38)]
    [Source("A3BC90 raises it, A3CD20 lowers it")]
    public long FrameCount;

    /// <summary>Seconds since the last recorded frame.</summary>
    [FieldOffset(0x40)]
    [Source("A3BC90 adds the frame time and records a frame at a fifteenth of a second, or at once when a state of the character packed by BF1540 changed")]
    public float TimeSinceFrame;

    /// <summary>Position where the recording starts.</summary>
    [FieldOffset(0x48)]
    [Source("A3BC90 stores the player's position when a recording begins, A3CD20 moves it on to the next usable frame when the first one is dropped")]
    public fixed float StartPosition[3];

    /// <summary>Rotation where the recording starts, in radians.</summary>
    [FieldOffset(0x54)]
    [Source("A3BC90 and A3CD20 store it with StartPosition")]
    public fixed float StartRotation[3];

    /// <summary>Map where the recording starts; -1 for none.</summary>
    [FieldOffset(0x60)]
    [Source("A3A490 sets -1, A3BC90 and A3CD20 store it with StartPosition")]
    public int StartMapId;

    /// <summary>Position that was last made the start: of a usable frame, or of the place taken with IsStartRequested, usable or not.</summary>
    [FieldOffset(0x64)]
    [Source("A3BC90 and A3CD20 store it and copy it to StartPosition")]
    public fixed float UsablePosition[3];

    /// <summary>Rotation at UsablePosition, in radians.</summary>
    [FieldOffset(0x70)]
    [Source("A3BC90 and A3CD20 store it and copy it to StartRotation")]
    public fixed float UsableRotation[3];

    /// <summary>Map of UsablePosition; -1 for none.</summary>
    [FieldOffset(0x7C)]
    [Source("A3A490 sets -1, A3BC90 and A3CD20 store it and copy it to StartMapId")]
    public int UsableMapId;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A3CA50.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Linked list that tells for each frame whether the player stood on safe ground, so that a ghost can start there.</summary>
    [FieldOffset(0x90)]
    [Source("A3BC90 adds one flag per frame: IsOnSafeGround of the player, but false during the debug dash, as a guest and in session state 4")]
    public nint PositionUsableList;

    /// <summary>Number of entries in PositionUsableList.</summary>
    [FieldOffset(0x98)]
    [Source("A3BC90 raises it with the list before it")]
    public long PositionUsableCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A3C9F0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Linked list of the map of each frame.</summary>
    [FieldOffset(0xA8)]
    [Source("A3BC90 adds one map ID per frame")]
    public nint MapIdList;

    /// <summary>Number of entries in MapIdList.</summary>
    [FieldOffset(0xB0)]
    [Source("A3BC90 raises it with the list before it")]
    public long MapIdCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6B4020.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: set to the result of 6B4020; is an index into a table; points to a table of 1-byte steps (UInt16).</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to A3C990.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Not named yet. Seen: set to the result of A3C990; is an index into a table; points to a table of 1-byte steps (UInt32).</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>The debug dash was used during the recording.</summary>
    [FieldOffset(0xE8)]
    [Source("A3BC90 sets it when a frame is recorded during the debug dash; A3B840 returns it")]
    public bool HasUsedDebugDash;

    /// <summary>The start still has to be moved to a usable place.</summary>
    [FieldOffset(0xE9)]
    [Source("A3BC90 sets it when a recording begins, moves the start to the first usable frame and clears it")]
    public bool NeedsUsableStart;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x2E0)]
    public ulong Unk_2E0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Place the running grappling hook move goes to; 0 while none runs.</summary>
    [FieldOffset(0x28E4)]
    [Source("A3BC90 takes FixedPosition of WireActionTargetMng with EFAE70 at each frame, 0 when no edge is fixed")]
    public fixed float WireTargetPosition[3];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x5030)]
    public ulong Unk_5030;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x5038)]
    public ulong Unk_5038;

    /// <summary>Request: take the present place as the start.</summary>
    [FieldOffset(0x76C8)]
    [Source("A3B420 sets it, but nothing was seen calling that; A3BC90 then stores the player's place as the new start and clears it")]
    public bool IsStartRequested;
}
