using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MoWwiseSoundObj. One source of sound with a position, on which up to 64 sounds play at once</summary>
[GameClass("CS::MoWwiseSoundObj", Vtable = 0x3B1D500, Size = 0xA80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA80)]
public unsafe struct MoWwiseSoundObj
{
    [FieldOffset(0x0)]
    public DLReferenceCountObject Base;

    /// <summary>Position and rotation the sound follows</summary>
    [FieldOffset(0x18)]
    [Source("165C230 stores it")]
    public CSFD4LocationMtx44Entity* Location;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2CE750.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Name of the sound object in Wwise</summary>
    [FieldOffset(0x28)]
    [Source("text object from +20; 165BE20 prints \"%s_%I64x\" into it")]
    public nint Name;

    /// <summary>Not named yet. Seen: compared with 10h; set to Fh.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Seconds until all sounds of the object are stopped, -1 = never</summary>
    [FieldOffset(0x58)]
    [Source("165F590 lowers it, then stops all sounds and closes the object; -1 = off")]
    public float CloseTimer;

    /// <summary>Shape of the source: 0 point, 1-3 a shape around the position</summary>
    [FieldOffset(0x60)]
    [Source("165EC50 uses the emitter for 1 to 3 and the point for 0")]
    public int ShapeType;

    /// <summary>Radius of the source for shape type 2</summary>
    [FieldOffset(0xCC)]
    [Source("165EC50 gives it to the emitter for shape type 2")]
    public float ShapeRadius;

    /// <summary>Wwise object of a sound that comes from a point</summary>
    [FieldOffset(0xD0)]
    [Source("165FF70 takes it when bit 1 of +1D0 is clear")]
    public MOGameObject GameObject;

    /// <summary>Wwise object of a sound that comes from a shape</summary>
    [FieldOffset(0x130)]
    [Source("165FF70 takes it when bit 1 of +1D0 is set")]
    public MOEmitterObject Emitter;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 66BE6EC.</summary>
    [FieldOffset(0x1A0)]
    public ulong Unk_1A0;

    /// <summary>
    /// Bit 0: IsPlaying. Whether the object plays a sound (1660520 sets it while +9E4 isn't 0 or an effect sound has a playing ID)<br/>
    /// Bit 1: IsEmitter. Whether the sound comes from a shape instead of a point (set for shape types 1-3 in 165EC50; the emitter at +130 is then used instead of the object at +D0)<br/>
    /// Bit 2: IsRegistered. Whether the object is registered with Wwise (165EC50 sets it when Wwise accepts the object; every call needs it)<br/>
    /// Bit 3: IsClosed. Whether the object takes no more sounds (165F450 and 165F590 set it; the play functions refuse when it is set)<br/>
    /// Bit 6: CanBeRecycled. Whether the object is kept for reuse after its last sound (16441E0 and 1643BC0 keep a finished object for reuse only when it is set)<br/>
    /// </summary>
    [FieldOffset(0x1D0)]
    public byte Flags_1D0;
    public readonly bool IsPlaying => (Flags_1D0 >> 0 & 1) != 0;
    public readonly bool IsEmitter => (Flags_1D0 >> 1 & 1) != 0;
    public readonly bool IsRegistered => (Flags_1D0 >> 2 & 1) != 0;
    public readonly bool IsClosed => (Flags_1D0 >> 3 & 1) != 0;
    public readonly bool CanBeRecycled => (Flags_1D0 >> 6 & 1) != 0;

    /// <summary>Bit 1: IsFixedSfxSound. Whether this is an effect sound that uses the stored position (165DD70 sets it; 165D510 then uses the position at +A20)</summary>
    [FieldOffset(0x1D1)]
    public byte Flags_1D1;
    public readonly bool IsFixedSfxSound => (Flags_1D1 >> 1 & 1) != 0;

    /// <summary>vtable of an embedded CS::CSFixedList&lt;CS::MoWwiseSoundObj::PlayingSoundInfo,32&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x1D8)]
    public nint FixedList_PlayingSoundInfo_32;

    /// <summary>Number of sounds that play on the object</summary>
    [FieldOffset(0x9E4)]
    [Source("count of the list of 64 nodes at +1D8 (165E6E0 compares it with 40h); 1660520 tests it")]
    public int PlayingSoundCount;

    /// <summary>First node of the list of playing sounds</summary>
    [FieldOffset(0x9E8)]
    [Source("165F590 walks the nodes from it: playing ID, previous, next")]
    public nint OldestPlayingSound;

    /// <summary>Wwise playing ID of the effect sound</summary>
    [FieldOffset(0xA10)]
    [Source("165DBD0 stores the ID that Wwise returns; 165FF70 clears it")]
    public int SfxPlayingId;

    /// <summary>Sound of the effect (ID and type)</summary>
    [FieldOffset(0xA18)]
    [Source("165DBD0 stores the sound ID and type; 165FFE0 prints \"Sfx_s%09d\" from it")]
    public long SfxSoundId;

    /// <summary>Position of the effect sound</summary>
    [FieldOffset(0xA20)]
    [Source("165DD70 takes it from the matrix it gets; 165FFE0 plays there")]
    public Vector4 SfxPosition;

    /// <summary>Distance from the listener within which the effect sound plays, -1 = everywhere</summary>
    [FieldOffset(0xA30)]
    [Source("165DFF0 stops the sound 40 m beyond it and starts it again 40 m before it")]
    public float SfxPlayDistance;

    /// <summary>Whether the effect sound stops and starts again with the distance</summary>
    [FieldOffset(0xA34)]
    [Source("165DFF0 does the distance test only when it is set")]
    public bool RestartsByDistance;

    /// <summary>Whether the effect sound is near enough to play</summary>
    [FieldOffset(0xA36)]
    [Source("165FFE0 sets it when it starts the sound, 165FF70 clears it")]
    public bool IsSfxInRange;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA37)]
    public byte Unk_A37;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA60)]
    public ulong Unk_A60;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xA68)]
    public ulong Unk_A68;
}
