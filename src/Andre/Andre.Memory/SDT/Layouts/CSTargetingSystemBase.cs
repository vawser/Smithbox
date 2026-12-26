using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjTargetingSystemBase. How one AI finds its targets by sight, sound and memory</summary>
[GameClass("NS_SPRJ::SprjTargetingSystemBase", Vtable = 0x2963FE0, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSTargetingSystemBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for: an AI or a bullet<br/>
    /// Points to a NS_SPRJ::SprjTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("623CA0 and 624B70 ask it for the character and its settings through virtual functions")]
    public nint Owner;

    /// <summary>
    /// First of the targets known: enemies, friends, and places of sounds, corpses, last sight and the like; 0 when none<br/>
    /// Points to a NS_SPRJ::TargetSearchSysSlot<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("6296E0 and 62A510 walk the list, the next one at +10; 628230 and its likes put a new one in front")]
    public nint Targets;

    /// <summary>A sound position was added to Targets since the last interrupt check, which tells the AI's script and clears this</summary>
    [FieldOffset(0x20)]
    [Source("inferred: 62A2A0 sets it when it adds a sound position, 624B70 asks for it to drop older kinds of targets; 61F0A0 raises interrupt 46 for it and clears it")]
    public bool HasHeardSound;

    /// <summary>A position given away by a full DetectionGauge was added to Targets since the last interrupt check, which clears this</summary>
    [FieldOffset(0x21)]
    [Source("inferred: 6285C0 sets it when it adds an indication position; 61F0A0 raises interrupt 53 for it and clears it")]
    public bool HasIndication;

    /// <summary>The position of a corpse was added to Targets since the last interrupt check, which clears this</summary>
    [FieldOffset(0x22)]
    [Source("inferred: 6273B0 sets it when it adds a corpse position; 61F0A0 raises interrupt 55 for it and clears it")]
    public bool HasFoundCorpse;

    /// <summary>Seconds until the next target search</summary>
    [FieldOffset(0x28)]
    [Source("623CA0 counts it down and searches again at 0, then sets a slightly random time")]
    public float SearchTimer;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x2C)]
    public uint Unk_2C;

    /// <summary>Search for targets at the next update without waiting for SearchTimer; the search clears it</summary>
    [FieldOffset(0x30)]
    [Source("625F30 allows a search before SearchTimer runs out when it is set")]
    public bool SearchNow;

    /// <summary>Forget every target at the next update</summary>
    [FieldOffset(0x31)]
    [Source("623CA0 calls the reset virtual 6227E0 when it is set, then clears it")]
    public bool ResetRequest;

    /// <summary>Forget the enemies in Targets at the next update, but keep the positions</summary>
    [FieldOffset(0x32)]
    [Source("623CA0 calls virtual 6228D0 when it is set, then clears it; 629200 takes out the targets of kind 1 only")]
    public bool EnemyResetRequest;

    /// <summary>The next update is left out, timers and requests included</summary>
    [FieldOffset(0x33)]
    [Source("623CA0 returns at once when it is set, then clears it; 61FF40 sets it")]
    public bool SkipNextUpdate;

    /// <summary>The AI no longer looks for corpses</summary>
    [FieldOffset(0x35)]
    [Source("inferred: 624850 sets it once an enemy is known, once a corpse was found or when NpcThinkParam.corpse_eye_dist_rate is 0, and looks for corpses only while it is not set")]
    public bool IgnoresCorpses;

    /// <summary>Memory source of DetectionGauges</summary>
    [FieldOffset(0x38)]
    [Source("constructor 621C60; 626130 makes the memory of the list with it")]
    public nint DetectionGaugesAllocator;

    /// <summary>First of the gauges for characters the AI senses around it, one for each character</summary>
    [FieldOffset(0x40)]
    [Source("626430 adds one for each character that comes near and 612400 fills it; 625CD0 finds the fullest")]
    public nint DetectionGauges;

    /// <summary>End of the entries in use</summary>
    [FieldOffset(0x48)]
    [Source("626430 and 6262D0")]
    public nint DetectionGaugesEnd;

    /// <summary>End of the memory reserved for the list</summary>
    [FieldOffset(0x50)]
    [Source("6262D0 makes the list larger when it reaches this")]
    public nint DetectionGaugesCapacityEnd;

    /// <summary>What the debug drawing shows for this AI</summary>
    [FieldOffset(0x5A)]
    [Source("constructor 621C60 sets it to 0; debug drawing 622AC0 tests its bits, 624B70 changes bit 11")]
    public ushort DebugFlags;

    /// <summary>Not named yet. Seen: bits FDh tested; compared with 3; compared with 2.</summary>
    [FieldOffset(0x5E)]
    public byte Unk_5E;
}
