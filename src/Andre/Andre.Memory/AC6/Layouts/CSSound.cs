using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSSoundImp. Plays all sound through Wwise: sounds of objects and effects, volumes, reverb and the states of the mix</summary>
[GameClass("CS::CSSoundImp", Vtable = 0x3B17108, Size = 0x4240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4240)]
public unsafe struct CSSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the list at ActiveFd4SoundsBegin</summary>
    [FieldOffset(0x10)]
    [Source("head of the vector that 1644100 walks")]
    public nint ActiveFd4SoundsAllocator;

    /// <summary>Start of the list of running sound instances</summary>
    [FieldOffset(0x18)]
    [Source("1644100 updates each entry and drops the finished ones")]
    public nint ActiveFd4SoundsBegin;

    /// <summary>End of the list of running sound instances</summary>
    [FieldOffset(0x20)]
    [Source("end of that vector (1644100)")]
    public nint ActiveFd4SoundsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x28)]
    [Source("capacity end of that vector (1644100)")]
    public nint ActiveFd4SoundsCapacityEnd;

    /// <summary>Allocator of the list at ActiveSoundObjsBegin</summary>
    [FieldOffset(0x30)]
    [Source("head of the vector that 16441E0 walks")]
    public nint ActiveSoundObjsAllocator;

    /// <summary>Start of the list of sound objects in use</summary>
    [FieldOffset(0x38)]
    [Source("16441E0 updates each with 165F590 and drops or recycles the finished ones")]
    public nint ActiveSoundObjsBegin;

    /// <summary>End of the list of sound objects in use</summary>
    [FieldOffset(0x40)]
    [Source("end of that vector (16441E0)")]
    public nint ActiveSoundObjsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x48)]
    [Source("capacity end of that vector (16441E0)")]
    public nint ActiveSoundObjsCapacityEnd;

    /// <summary>Allocator of the list at ActiveSfxSoundsBegin</summary>
    [FieldOffset(0x50)]
    [Source("head of the vector that 1643BC0 walks")]
    public nint ActiveSfxSoundsAllocator;

    /// <summary>Start of the list of effect sounds in use</summary>
    [FieldOffset(0x58)]
    [Source("1643BC0 updates each with 165DFF0")]
    public nint ActiveSfxSoundsBegin;

    /// <summary>End of the list of effect sounds in use</summary>
    [FieldOffset(0x60)]
    [Source("end of that vector (1643BC0)")]
    public nint ActiveSfxSoundsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x68)]
    [Source("capacity end of that vector (1643BC0)")]
    public nint ActiveSfxSoundsCapacityEnd;

    /// <summary>Sound object without a position that lives as long as the game; event scripts set sound states and switches with it</summary>
    [FieldOffset(0x70)]
    [Source("163DC80 creates it with the name \"ResidentSoundObj\", 163EAC0 frees it; 163C8F0 and 163CA30 post the states and switches of event scripts with it")]
    public MoWwiseSoundObj* ResidentSoundObj;

    /// <summary>Sound objects kept for reuse</summary>
    [FieldOffset(0x78)]
    [Source("array of pointers; 16441E0 puts finished objects in through 163BE90, 163C0E0 takes them out again")]
    public nint RecycledSoundObjs;

    /// <summary>Number of sound objects kept for reuse</summary>
    [FieldOffset(0x80)]
    [Source("163C0E0 lowers it when it takes an object")]
    public int RecycledSoundObjCount;

    /// <summary>Number of sound objects that can be kept for reuse</summary>
    [FieldOffset(0x84)]
    [Source("163BE90 compares the count with it")]
    public int RecycledSoundObjCapacity;

    /// <summary>Allocator of the array RecycledSoundObjs</summary>
    [FieldOffset(0x88)]
    [Source("the destructor 1637EC0 frees the array at +78 with it")]
    public nint RecycledSoundObjsAllocator;

    /// <summary>Not named yet. Seen: compared with 0; set to 1.</summary>
    [FieldOffset(0xC8)]
    public byte Unk_C8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x100)]
    public byte Unk_100;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x138)]
    public byte Unk_138;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;

    /// <summary>Number of sounds that are held back at the moment, at most 64</summary>
    [FieldOffset(0xE9C)]
    [Source("16422B0 raises it up to 40h, 1643510 lowers it")]
    public int SoundRestrictionCount;

    /// <summary>First of the sounds held back for a time, so that the same hit sound doesn't repeat (AtkParam.soundRestrictionSec)</summary>
    [FieldOffset(0xEA0)]
    [Source("1643510 walks the nodes from it: sound ID, type, seconds left at +8, key at +C")]
    public nint FirstSoundRestriction;

    /// <summary>Last of the sounds held back for a time</summary>
    [FieldOffset(0xEC8)]
    [Source("16422B0 links a new node behind it")]
    public nint LastSoundRestriction;

    /// <summary>Effect sound objects kept for reuse</summary>
    [FieldOffset(0xEE0)]
    [Source("array of pointers; 1643BC0 puts finished objects in, 1641D10 takes them out again")]
    public nint RecycledSfxSounds;

    /// <summary>Number of effect sound objects kept for reuse</summary>
    [FieldOffset(0xEE8)]
    [Source("1641D10 lowers it when it takes an object")]
    public int RecycledSfxSoundCount;

    /// <summary>Number of effect sound objects that can be kept for reuse</summary>
    [FieldOffset(0xEEC)]
    [Source("1643BC0 compares the count with it before it adds")]
    public int RecycledSfxSoundCapacity;

    /// <summary>Allocator of the array RecycledSfxSounds</summary>
    [FieldOffset(0xEF0)]
    [Source("the destructor 1637EC0 frees the array at +EE0 with it")]
    public nint RecycledSfxSoundsAllocator;

    [FieldOffset(0xEF8)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xF28)]
    public DLPlainLightMutex DLPlainLightMutex_F28;

    [FieldOffset(0xF58)]
    public DLPlainLightMutex DLPlainLightMutex_F58;

    /// <summary>Sound instances created since the last update, first buffer</summary>
    [FieldOffset(0xF88)]
    [Source("first of two buffers of 1810h bytes; 163C0E0, 1641D10 and 16404D0 put a new sound into the buffer that +3FA8 names")]
    public fixed ulong PendingFd4Sounds[256];

    /// <summary>Sound objects created since the last update, first buffer</summary>
    [FieldOffset(0x1788)]
    [Source("163C0E0 and 163DCA6 add here at the count +278C")]
    public fixed ulong PendingSoundObjs[256];

    /// <summary>Effect sounds created since the last update, first buffer</summary>
    [FieldOffset(0x1F88)]
    [Source("1641D10 adds here at the count +2790")]
    public fixed ulong PendingSfxSounds[256];

    /// <summary>Number of entries in PendingFd4Sounds</summary>
    [FieldOffset(0x2788)]
    [Source("raised for each entry of +F88 (1641670)")]
    public int PendingFd4SoundCount;

    /// <summary>Number of entries in PendingSoundObjs</summary>
    [FieldOffset(0x278C)]
    [Source("163C0E0 raises it")]
    public int PendingSoundObjCount;

    /// <summary>Number of entries in PendingSfxSounds</summary>
    [FieldOffset(0x2790)]
    [Source("1641D10 raises it")]
    public int PendingSfxSoundCount;

    /// <summary>Sound instances created since the last update, second buffer</summary>
    [FieldOffset(0x2798)]
    [Source("second buffer, used when +3FA8 is 1 (163C0E0, 1641D10, 16404D0)")]
    public fixed ulong PendingFd4Sounds2[256];

    /// <summary>Sound objects created since the last update, second buffer</summary>
    [FieldOffset(0x2F98)]
    [Source("second buffer, used when +3FA8 is 1 (163C0E0)")]
    public fixed ulong PendingSoundObjs2[256];

    /// <summary>Effect sounds created since the last update, second buffer</summary>
    [FieldOffset(0x3798)]
    [Source("second buffer, used when +3FA8 is 1 (1641D10)")]
    public fixed ulong PendingSfxSounds2[256];

    /// <summary>Number of entries in PendingFd4Sounds2</summary>
    [FieldOffset(0x3F98)]
    [Source("count of +2798 (1641670)")]
    public int PendingFd4SoundCount2;

    /// <summary>Number of entries in PendingSoundObjs2</summary>
    [FieldOffset(0x3F9C)]
    [Source("count of +2F98 (163C0E0)")]
    public int PendingSoundObjCount2;

    /// <summary>Number of entries in PendingSfxSounds2</summary>
    [FieldOffset(0x3FA0)]
    [Source("count of +3798 (1641D10)")]
    public int PendingSfxSoundCount2;

    /// <summary>Which of the two buffers new sounds go into</summary>
    [FieldOffset(0x3FA8)]
    [Source("163C0E0, 1641D10 and 16404D0 pick the first buffer with 0 and the second with 1")]
    public int PendingBuffer;

    /// <summary>Whether the game asked for a sound pause this frame</summary>
    [FieldOffset(0x3FAC)]
    [Source("126E930 sets it each frame while the game is paused, the update 163ECD0 clears it; one of four flags behind RTPC IsPause")]
    public bool IsPauseRequested;

    /// <summary>Whether an event script paused the sound</summary>
    [FieldOffset(0x3FAD)]
    [Source("event instruction 2010[10] sets it (B030B0)")]
    public bool IsPausedByEventScript;

    /// <summary>Whether a menu paused the sound</summary>
    [FieldOffset(0x3FAE)]
    [Source("menu jobs set it (B00660, D56F40), the map steps 1261AF0 and 126C420 clear it")]
    public bool IsPausedByMenu;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x3FAF)]
    public byte Unk_3FAF;

    /// <summary>Whether the always-loaded sound data is ready</summary>
    [FieldOffset(0x3FB0)]
    [Source("164C280 (STEP_WaitLoadResidentData) sets it to 1; 163DF00 and 163D610 clear it")]
    public bool IsResidentSoundReady;

    /// <summary>Whether the sound system has started shutting down</summary>
    [FieldOffset(0x3FB1)]
    [Source("163DF00 sets it when it begins the teardown")]
    public bool IsFinalizeStarted;

    /// <summary>Whether the sound system has finished shutting down</summary>
    [FieldOffset(0x3FB2)]
    [Source("163DF00 sets it when the teardown is done")]
    public bool IsFinalizeFinished;

    /// <summary>Whether the sound of a map is set up</summary>
    [FieldOffset(0x3FB3)]
    [Source("163D370, called at MoveMapStep::STEP_BeginInit, sets it; 163D610 clears it")]
    public bool IsInGameSoundInitialized;

    /// <summary>Whether the start of the map's sound was done</summary>
    [FieldOffset(0x3FB4)]
    [Source("163D1B0, called at MoveMapStep::STEP_TexStabilizeWait, runs once behind it; 163D610 clears it")]
    public bool IsInGameSoundStarted;

    /// <summary>Whether sound follows the time, weather and reverb of a cutscene</summary>
    [FieldOffset(0x3FB5)]
    [Source("163E8B0 sets it, 163BE70 clears it")]
    public bool IsCutsceneSoundActive;

    /// <summary>Whether a cutscene plays this frame</summary>
    [FieldOffset(0x3FB6)]
    [Source("sent as RTPC IsPlayingCutScene by 163ECD0, which clears it afterwards")]
    public bool IsPlayingCutscene;

    /// <summary>Whether a movie plays</summary>
    [FieldOffset(0x3FB7)]
    [Source("163E5C0 sets it; sent as RTPC IsPlayingMovie")]
    public bool IsPlayingMovie;

    /// <summary>Whether a mission briefing plays</summary>
    [FieldOffset(0x3FB8)]
    [Source("163E5A0 sets it; sent as RTPC IsPlayingBriefing")]
    public bool IsPlayingBriefing;

    /// <summary>Whether an interlude plays</summary>
    [FieldOffset(0x3FB9)]
    [Source("163E5B0 sets it; sent as RTPC IsPlayingInterlude")]
    public bool IsPlayingInterlude;

    /// <summary>Whether sound is muted while entering a map</summary>
    [FieldOffset(0x3FBA)]
    [Source("1642D60 sets it; 163EB40 lifts the mute")]
    public bool IsMapEnterMuteActive;

    /// <summary>Whether a cutscene has started drawing during the map-entry mute</summary>
    [FieldOffset(0x3FBB)]
    [Source("163EB40 sets it when a cutscene draws during the mute")]
    public bool HasCutsceneDrawnInMute;

    /// <summary>Seconds sound has been muted without a cutscene; the mute ends at 3</summary>
    [FieldOffset(0x3FBC)]
    [Source("163EB40 adds the frame time and lifts the mute at 3 s")]
    public float MapEnterMuteTime;

    /// <summary>Seconds since the cutscene started drawing during the map-entry mute</summary>
    [FieldOffset(0x3FC0)]
    [Source("163EB40 adds the frame time once the cutscene draws")]
    public float CutsceneDrawTime;

    /// <summary>Seconds of cutscene drawing after which the map-entry mute ends; below 0 = never</summary>
    [FieldOffset(0x3FC4)]
    [Source("163EB40 fills it from SoundCutsceneParam and compares it with +3FC0")]
    public float CutsceneMuteStopTime;

    /// <summary>Cutscene that plays while entering the map</summary>
    [FieldOffset(0x3FC8)]
    [Source("163EB40 passes it to 1637880 for the SoundCutsceneParam row")]
    public int MapEnterCutsceneId;

    /// <summary>Which part of the sound system runs: 0 none, 1 update, 2 a second update step, 3 shutdown, 4 end of a map</summary>
    [FieldOffset(0x3FCC)]
    [Source("163ECD0 takes the lock with 1, 163E670 with 2, 163DF00 (the shutdown) with 3, 163D610 with 4; all put 0 back")]
    public int UpdatePhase;

    /// <summary>Sound that an event script plays without a position: 1 stopped, 2 playing</summary>
    [FieldOffset(0x3FD0)]
    [Source("163C740 starts the sound of event instruction 2010[07]; 1642F40 sets 2 while it plays and 1 when it stopped")]
    public int EventLoopSoundState;

    /// <summary>State asked for that event script sound; 0 = no change</summary>
    [FieldOffset(0x3FD4)]
    [Source("1642F40 carries it out in the next update and clears it: 1 stop, 2 play")]
    public int RequestedEventLoopSoundState;

    /// <summary>Wwise playing ID of that event script sound</summary>
    [FieldOffset(0x3FD8)]
    [Source("163C740 stores the ID that Wwise returns")]
    public int EventLoopSoundPlayingId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3FE0)]
    public ulong Unk_3FE0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x3FE8)]
    public ulong Unk_3FE8;

    /// <summary>File with the IDs of all sound events</summary>
    [FieldOffset(0x3FF0)]
    [Source("163CD00 requests \"wwise_eventinfo:/eventinfo.eib\" and keeps the file here")]
    public nint EventInfoFile;

    /// <summary>Map from a sound event to the distance beyond which its effect sound isn't started (allocator, head and count)</summary>
    [FieldOffset(0x3FF8)]
    [Source("std::map looked up by 1639F60 with the event of \"Sfx_s%09d\"")]
    public nint EventSfxDistances;

    /// <summary>Head node of the effect distance map</summary>
    [FieldOffset(0x4000)]
    [Source("node +20 is a distance; 1639F60 and 163A300 make no effect sound farther away unless node +24 is set")]
    public nint EventSfxDistancesHead;

    /// <summary>Number of sound events with such a distance</summary>
    [FieldOffset(0x4008)]
    [Source("count of that map (1637EC0 clears it)")]
    public long EventSfxDistanceCount;

    /// <summary>Measures the space around the listener and picks a reverb type for it</summary>
    [FieldOffset(0x4010)]
    [Source("1647B50 starts it with SoundAutoReverbEvaluationDistParam, 1648140 updates it, 1648070 stops it; its result goes to +40B8")]
    public nint AutoReverb;

    /// <summary>Sound object of the environment sound that always plays</summary>
    [FieldOffset(0x4018)]
    [Source("1642D60 plays event 999999950 on it, 1641550 stops that event")]
    public MoWwiseSoundObj* ResidentEnvSoundObj;

    /// <summary>Effector at the player's position, used to measure the wind of effects there</summary>
    [FieldOffset(0x4020)]
    [Source("163DB50 creates an effector with 268F440 at the main player's position; 16446A0 takes the largest strength of the effects that touch it, which 1659240 sends as WindStrength; 163E9B0 frees it")]
    public nint EffectorHandle;

    /// <summary>Test of how far the listener is indoors</summary>
    [FieldOffset(0x4028)]
    [Source("16406D0 registers it with the name \"SoundListerTester\", 16413A0 frees it")]
    public nint ListenerIndoorProbe;

    /// <summary>Shape of the listener's indoor test</summary>
    [FieldOffset(0x4030)]
    [Source("16370A0 sets 1; copied into the probe with position and size (16406D0)")]
    public int ListenerProbeShapeType;

    /// <summary>Position of the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x4040)]
    [Source("1643D30 writes it and draws the probe shape there")]
    public Vector4 ListenerProbePosition;

    /// <summary>Radius in metres of the listener's indoor test</summary>
    [FieldOffset(0x4060)]
    [Source("the constructor sets 6; 1643D30 draws the probe with it")]
    public float ListenerProbeRadius;

    /// <summary>How far the listener is indoors: 0 outdoors, 1 indoors</summary>
    [FieldOffset(0x4064)]
    [Source("sent as RTPC ListenerIndoorRate by 163ECD0")]
    public float ListenerIndoorRate;

    /// <summary>Allocator of the list at EnvRegionIdsBegin</summary>
    [FieldOffset(0x4068)]
    [Source("head of the vector that 1643210 fills")]
    public nint EnvRegionIdsAllocator;

    /// <summary>Start of the list of environment IDs of the sound regions the player is in, filled anew each frame</summary>
    [FieldOffset(0x4070)]
    [Source("1643210 sends the first two entries with 1658A70 as Env_Region_1st and Env_Region_2nd")]
    public nint EnvRegionIdsBegin;

    /// <summary>End of that list</summary>
    [FieldOffset(0x4078)]
    [Source("end of that vector (1643210)")]
    public nint EnvRegionIdsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x4080)]
    [Source("capacity end of that vector (1643210)")]
    public nint EnvRegionIdsCapacityEnd;

    /// <summary>Allocator of the list at WindRegionIdsBegin</summary>
    [FieldOffset(0x4088)]
    [Source("head of the vector that 1643210 fills for wind")]
    public nint WindRegionIdsAllocator;

    /// <summary>Start of the list of wind IDs of the sound regions the player is in, filled anew each frame</summary>
    [FieldOffset(0x4090)]
    [Source("1643210 sends the first two entries with 1658AA0 as Env_Wind_1st and Env_Wind_2nd")]
    public nint WindRegionIdsBegin;

    /// <summary>End of that list</summary>
    [FieldOffset(0x4098)]
    [Source("end of that vector (1643210)")]
    public nint WindRegionIdsEnd;

    /// <summary>End of the memory of that list</summary>
    [FieldOffset(0x40A0)]
    [Source("capacity end of that vector (1643210)")]
    public nint WindRegionIdsCapacityEnd;

    /// <summary>Reverb type in use</summary>
    [FieldOffset(0x40A8)]
    [Source("1643A00 stores the chosen type here and sends it when it changes")]
    public int ReverbType;

    /// <summary>Reverb type set by a cutscene; 0 or below = none</summary>
    [FieldOffset(0x40AC)]
    [Source("163E8B0 stores the cutscene's value, or 0 when it has none; 1643A00 takes it before all others when it is above 0")]
    public int CutsceneReverbType;

    /// <summary>Reverb type of the last sound region that had one; it stays after the player leaves the region, -1 = none yet</summary>
    [FieldOffset(0x40B0)]
    [Source("1643A00 writes it only when a sound region with a reverb type is found (WorldSoundMan 12565C0)")]
    public int LastRegionReverbType;

    /// <summary>Reverb type of the ground the player stands on, which replaces the map's own; 0 or below = none</summary>
    [FieldOffset(0x40B4)]
    [Source("163E5D0 stores it, 1278170 gives it the type of the ground under the player (ChrIns+40DC) or the cutscene's; 1643A00 uses it when it is above 0, unless a region or cutscene sets a type")]
    public int OverrideReverbType;

    /// <summary>Reverb type found by the automatic reverb; -1 = none</summary>
    [FieldOffset(0x40B8)]
    [Source("1643940 copies the result of the automatic reverb")]
    public int AutoReverbType;

    /// <summary>Reverb type set for the whole map; -1 = none</summary>
    [FieldOffset(0x40BC)]
    [Source("1643A00 reads it from the map's settings; the automatic reverb is used only while it is -1")]
    public sbyte MapReverbType;

    /// <summary>Whether the automatic reverb decides the reverb type</summary>
    [FieldOffset(0x40BD)]
    [Source("sent as RTPC UsingAutoReverb by 1643A00")]
    public bool IsAutoReverbUsed;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0x40C0)]
    [Source("1643600 takes it from the player's character, then from the sound region")]
    public int OutdoorIndoor;

    /// <summary>Not named yet. Seen: used in mulss with CS::CSSoundImp+40C8.</summary>
    [FieldOffset(0x40C4)]
    public float Unk_40C4;

    /// <summary>Not named yet. Seen: mulss CS::CSSoundImp+40C4.</summary>
    [FieldOffset(0x40C8)]
    public float Unk_40C8;

    /// <summary>Volume that is 0 while sound is muted, 1 otherwise</summary>
    [FieldOffset(0x40CC)]
    [Source("163E430 sets 0 or 1 from a static flag; multiplied into MasterVolume")]
    public float MuteVolume;

    /// <summary>Volume that turns to 0 when the game window closes</summary>
    [FieldOffset(0x40D0)]
    [Source("the window procedure 1777970 sets it through 163E330; multiplied into MasterVolume")]
    public float WindowVolume;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSSoundImp+40C8.</summary>
    [FieldOffset(0x40D4)]
    public float Unk_40D4;

    /// <summary>Allocator of the list at SoundBulletsHead</summary>
    [FieldOffset(0x40D8)]
    [Source("head of the std::list that 163DE30 adds to")]
    public nint SoundBulletsAllocator;

    /// <summary>Head node of the list of bullets whose sounds are handled in the next update</summary>
    [FieldOffset(0x40E0)]
    [Source("688AC0 adds a bullet through 163DE30; 16430F0 calls 688B20 for each and empties the list")]
    public nint SoundBulletsHead;

    /// <summary>Number of bullets in that list</summary>
    [FieldOffset(0x40E8)]
    [Source("count of that list (163DE30 raises it)")]
    public long SoundBulletCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x40F0)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x4128)]
    public ulong Unk_4128;

    /// <summary>Debug: plays sounds picked by hand</summary>
    [FieldOffset(0x4138)]
    [Source("created with that class's vtable at 5FF8406 (1641205 frees it)")]
    public CSFD4DbgSoundPlayer* DebugSoundPlayer;

    /// <summary>Debug: draws the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x4143)]
    [Source("1643D30 draws the shape at +4040 with the radius +4060 when it is set")]
    public bool DrawListenerProbe;

    /// <summary>Debug: whether the main sound banks must be loaded again</summary>
    [FieldOffset(0x4145)]
    [Source("163C8B0 sets it; 163ECD0 then unloads all banks but \"init\" and loads cs_main, weapon, bullet_glide and the others again")]
    public bool IsBankReloadRequested;

    /// <summary>Debug: whether the reload has already removed the old banks</summary>
    [FieldOffset(0x4146)]
    [Source("163ECD0 sets it between the unload and the new load (1639770)")]
    public bool AreOldBanksUnloaded;

    /// <summary>Debug: whether the bank cs_smain must be loaded again</summary>
    [FieldOffset(0x4148)]
    [Source("163C8D0 sets it; 163ECD0 loads the bank \"cs_smain\" again with 1639830")]
    public bool IsSmainReloadRequested;

    /// <summary>Debug: whether the reload has already removed the old cs_smain</summary>
    [FieldOffset(0x4149)]
    [Source("set after 1638AC0 has unloaded the old bank")]
    public bool IsOldSmainUnloaded;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x414A)]
    public byte Unk_414A;

    [FieldOffset(0x414B)]
    public byte Unk_414B;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x4188)]
    public ulong Unk_4188;

    /// <summary>Not named yet. Seen: compared with CS::CSSoundImp+4198; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x4190)]
    public ulong Unk_4190;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSoundImp+4190; compared with CS::CSSoundImp+4190; set to 0.</summary>
    [FieldOffset(0x4198)]
    public ulong Unk_4198;

    /// <summary>Where the reverb type comes from: 0 automatic, 1 map, 2 ground under the player (OverrideReverbType), 3 sound region, 4 cutscene</summary>
    [FieldOffset(0x41B0)]
    [Source("1643A00 stores which branch chose the type")]
    public byte ReverbTypeSource;

    [FieldOffset(0x41C0)]
    public ulong Unk_41C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x41D8)]
    public ulong Unk_41D8;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x41E0)]
    public ulong Unk_41E0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 6126E84.</summary>
    [FieldOffset(0x4208)]
    public ulong Unk_4208;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x4210)]
    public ulong Unk_4210;
}
