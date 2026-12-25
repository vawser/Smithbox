using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSSoundImp</summary>
[GameClass("CS::CSSoundImp", Vtable = 0x2CB6528, Size = 0x510)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x510)]
public unsafe struct CSSound
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>List of the sound instances being updated (allocator, head and count)</summary>
    [FieldOffset(0x10)]
    [Source("list {allocator, head, count} the update walks; new instances are spliced in from +28")]
    public nint ActiveFd4SoundList;

    /// <summary>Head node of the active sound instance list</summary>
    [FieldOffset(0x18)]
    [Source("list head of +10, walked by the update EF54E0")]
    public nint ActiveFd4SoundHead;

    /// <summary>Number of active sound instances</summary>
    [FieldOffset(0x20)]
    [Source("list count of +10, same update EF54E0")]
    public long ActiveFd4SoundCount;

    /// <summary>List of sound instances created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x28)]
    [Source("constructor 6AFB1B7 builds the list, EF6200 adds to it")]
    public nint PendingFd4SoundList;

    /// <summary>Head node of the new sound instance list</summary>
    [FieldOffset(0x30)]
    [Source("list head of +28 (constructor 6AFB1B7)")]
    public nint PendingFd4SoundHead;

    /// <summary>Number of sound instances waiting to be added</summary>
    [FieldOffset(0x38)]
    [Source("EF6200 increments it after adding to the list at +28")]
    public long PendingFd4SoundCount;

    /// <summary>Sound object that plays menu sounds</summary>
    [FieldOffset(0x40)]
    [Source("EF0FF0 creates it with EF3A40 and the name \"Menu\"")]
    public nint MenuSoundObj;

    /// <summary>List of the Wwise sound objects being updated (allocator, head and count)</summary>
    [FieldOffset(0x48)]
    [Source("list {allocator, head, count} EF54E0 walks after splicing +60 into it")]
    public nint ActiveSoundObjList;

    /// <summary>Head node of the active sound object list</summary>
    [FieldOffset(0x50)]
    [Source("list head of +48 (EF54E0)")]
    public nint ActiveSoundObjHead;

    /// <summary>Number of active sound objects</summary>
    [FieldOffset(0x58)]
    [Source("list count of +48 (EF54E0)")]
    public long ActiveSoundObjCount;

    /// <summary>List of the sound objects created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x60)]
    [Source("EF3A40 and EF4430 add new objects, EF54E0 splices it into +48")]
    public nint PendingSoundObjList;

    /// <summary>Head node of the new sound object list</summary>
    [FieldOffset(0x68)]
    [Source("list head of +60 (constructor 6AFB1B7)")]
    public nint PendingSoundObjHead;

    /// <summary>Number of sound objects waiting to be added</summary>
    [FieldOffset(0x70)]
    [Source("list count of +60 (EF54E0 clears it after the splice)")]
    public long PendingSoundObjCount;

    /// <summary>List of the sound objects that belong to visual effects (allocator, head and count)</summary>
    [FieldOffset(0x78)]
    [Source("list {allocator, head, count} EF54E0 fills from +90")]
    public nint ActiveSfxSoundList;

    /// <summary>Head node of the effect sound list</summary>
    [FieldOffset(0x80)]
    [Source("list head of +78 (EF54E0)")]
    public nint ActiveSfxSoundHead;

    /// <summary>Number of effect sound objects</summary>
    [FieldOffset(0x88)]
    [Source("list count of +78 (EF54E0)")]
    public long ActiveSfxSoundCount;

    /// <summary>List of the effect sound objects created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x90)]
    [Source("EF2090 adds objects named \"Sfx_s%09d\" to it")]
    public nint PendingSfxSoundList;

    /// <summary>Head node of the new effect sound list</summary>
    [FieldOffset(0x98)]
    [Source("list head of +90 (constructor 6AFB1B7)")]
    public nint PendingSfxSoundHead;

    /// <summary>Number of effect sound objects waiting to be added</summary>
    [FieldOffset(0xA0)]
    [Source("list count of +90 (constructor 6AFB1B7 builds allocator, head, count)")]
    public long PendingSfxSoundCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xA8)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xD8)]
    public nint DLNonCopyable_D8;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x108)]
    public nint DLNonCopyable_108;

    /// <summary>Set each frame the game is paused, so the sound engine pauses too</summary>
    [FieldOffset(0x138)]
    [Source("61E9A0 sets it; EF54E0 sends RTPC 1Dh and the state \"IsPause\" and clears it")]
    public bool IsPauseRequested;

    /// <summary>Whether the always-loaded sound data is ready</summary>
    [FieldOffset(0x139)]
    [Source("EF0FF0 sets it as its last step, EF45A0 clears it")]
    public bool IsResidentSoundReady;

    /// <summary>Whether the shutdown of the sound system has begun</summary>
    [FieldOffset(0x13A)]
    [Source("EF45A0 sets it before it stops the sounds")]
    public bool IsShutdownStarted;

    /// <summary>Whether the sound system has been shut down</summary>
    [FieldOffset(0x13B)]
    [Source("EF45A0 sets it after its last update, as its final step")]
    public bool IsShutdownFinished;

    /// <summary>Whether the in-game sounds (map music, zones, automatic reverb) are set up</summary>
    [FieldOffset(0x13C)]
    [Source("EF2940 returns when it is set, else sets it and sets up the in-game sounds")]
    public bool IsInGameSoundInitialized;

    /// <summary>Whether the in-game sounds have been started</summary>
    [FieldOffset(0x13D)]
    [Source("EF2680 returns when it is set, else sets it and starts the in-game sounds")]
    public bool IsInGameSoundStarted;

    /// <summary>Whether sound follows the time, weather and reverb of a cutscene</summary>
    [FieldOffset(0x13E)]
    [Source("EF50D0 sets it with the cutscene's reverb type, EF0700 clears both; while set the time and weather sent to Wwise come from the cutscene overrides")]
    public bool IsCutsceneSoundActive;

    /// <summary>Set each frame a cutscene plays, so the sound engine knows about it</summary>
    [FieldOffset(0x13F)]
    [Source("EF4F90 sets it (cutscene code BD5800, BD5BC0, BD6920); EF54E0 sends RTPC 0Bh IsPlayingCutScene and clears it")]
    public bool IsCutscenePlayingRequested;

    /// <summary>Whether the multi-vision event was running at the last update</summary>
    [FieldOffset(0x140)]
    [Source("EF54E0 compares it with the present state and sends IsMultiVisionEvent through F0DF60 on a change")]
    public bool LastMultiVisionState;

    /// <summary>Whether sound is muted while entering a map</summary>
    [FieldOffset(0x141)]
    [Source("EFA200 sets it with the times at +148 to +150; EF5350 lifts the mute through EF6640, which clears it")]
    public bool IsMapEnterMuteActive;

    /// <summary>Whether a cutscene has started drawing during the map-entry mute</summary>
    [FieldOffset(0x142)]
    [Source("EF5350 sets it when a cutscene draws during the mute, then compares +14C with +150")]
    public bool HasCutsceneDrawnInMute;

    /// <summary>Whether the player is a guest in someone else's session</summary>
    [FieldOffset(0x143)]
    [Source("EFAA50 sets it each update to whether SessionState is 6")]
    public bool IsInOthersSession;

    /// <summary>Seconds sound has been muted without a cutscene; the mute ends at 3</summary>
    [FieldOffset(0x148)]
    [Source("EF5350 adds the frame time and lifts the mute at 3 s")]
    public float MapEnterMuteTime;

    /// <summary>Seconds since the cutscene started drawing during the map-entry mute</summary>
    [FieldOffset(0x14C)]
    [Source("EF5350 adds the frame time once the cutscene draws")]
    public float CutsceneDrawTime;

    /// <summary>Seconds of cutscene drawing after which the map-entry mute ends; below 0 = never</summary>
    [FieldOffset(0x150)]
    [Source("EF5350 writes it from EnterMapMuteStopTimeOnDrawCutscene of the cutscene's row; EFA200 resets it to -1")]
    public float CutsceneMuteStopTime;

    /// <summary>Whether the local player is down: 0 alive, 1 near death, 2 dead until respawned</summary>
    [FieldOffset(0x158)]
    [Source("EFAA50 writes it; 66D700 tells near death")]
    public byte LocalPlayerDownState;

    /// <summary>Player state last sent: 0 default, 1 near death, 2 from death to respawn, 3 invisible from the ultimate art of the Duchess (the sound data calls this hero "Lady")</summary>
    [FieldOffset(0x15C)]
    [Source("EFAA50 compares it before sending the state LocalPlayerState with F0E1D0")]
    public int LocalPlayerState;

    /// <summary>File with the IDs of all sound events</summary>
    [FieldOffset(0x170)]
    [Source("EF1FA0 requests \"wwise_eventinfo:/eventinfo.eib\" and keeps the file here")]
    public nint EventInfoFile;

    /// <summary>Number of entries in EventIds</summary>
    [FieldOffset(0x178)]
    [Source("EF0F50 writes the count with the copy at +180; EEF420 searches that many")]
    public uint EventIdCount;

    /// <summary>Sorted IDs of the sound events that exist</summary>
    [FieldOffset(0x180)]
    [Source("EF0F50 copies them from the file at +170; EEF420 does a binary search in them")]
    public nint EventIds;

    /// <summary>File with extra settings of the sound events</summary>
    [FieldOffset(0x188)]
    [Source("EF1E30 requests \"wwise_moaeibnd:/AdditionalEventInfo.moaeibnd\"")]
    public nint AdditionalEventInfoFile;

    /// <summary>File with extra settings of the voice events, for the current voice language</summary>
    [FieldOffset(0x190)]
    [Source("EF1E30 requests \"wwise_moaeibnd:/%s/AdditionalEventInfo.moaeibnd\" with the voice language")]
    public nint VoiceEventInfoFile;

    /// <summary>Map of the events that may not play again for some frames (allocator, head and count)</summary>
    [FieldOffset(0x198)]
    [Source("EF9840 fills it from \"LimitedPlayFrame\"; EF15D0 asks it")]
    public nint EventPlayLimits;

    /// <summary>Head node of the play limit map</summary>
    [FieldOffset(0x1A0)]
    [Source("map head of +198 (constructor 6AFB1B7)")]
    public nint EventPlayLimitsHead;

    /// <summary>Number of events with a play limit</summary>
    [FieldOffset(0x1A8)]
    [Source("map count of +198 (constructor 6AFB1B7)")]
    public long EventPlayLimitCount;

    [FieldOffset(0x1B0)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Map of the distance within which an event may start for a visual effect (allocator, head and count)</summary>
    [FieldOffset(0x1D8)]
    [Source("EF9CF0 fills it from \"SfxEnableDist\"; EF2090 looks up by event hash")]
    public nint EventSfxDistances;

    /// <summary>Head node of the effect distance map</summary>
    [FieldOffset(0x1E0)]
    [Source("map head of +1D8 (constructor 6AFB1B7)")]
    public nint EventSfxDistancesHead;

    /// <summary>Number of events with an effect distance</summary>
    [FieldOffset(0x1E8)]
    [Source("map count of +1D8 (constructor 6AFB1B7)")]
    public long EventSfxDistanceCount;

    /// <summary>Set of the events that only sound for the local player (allocator, head and count)</summary>
    [FieldOffset(0x1F0)]
    [Source("filled near EF956C from \"IsLocalPlayerOnly\"; EF19B0 asks it")]
    public nint LocalPlayerOnlyEvents;

    /// <summary>Head node of the local player event set</summary>
    [FieldOffset(0x1F8)]
    [Source("set head of +1F0 (constructor 6AFB1B7)")]
    public nint LocalPlayerOnlyEventsHead;

    /// <summary>Number of events that only sound for the local player</summary>
    [FieldOffset(0x200)]
    [Source("set count of +1F0 (constructor 6AFB1B7)")]
    public long LocalPlayerOnlyEventCount;

    /// <summary>Measures which ground materials surround the player</summary>
    [FieldOffset(0x208)]
    [Source("EF2940 starts it (F01F80), EFA620 updates it (F02050) and sends its ratios (F01900)")]
    public SoundMaterialProbe* MaterialProbe;

    /// <summary>Picks the reverb type from the shape of the surroundings</summary>
    [FieldOffset(0x210)]
    [Source("EF2940 starts it (F045E0); reads SoundAutoReverbSelectParam")]
    public SoundAutoReverb* AutoReverb;

    /// <summary>Sound object of the environment sound that always plays</summary>
    [FieldOffset(0x218)]
    [Source("created as \"ResidentEnvSound\", plays the event of SoundCommonIngameParam row 1")]
    public MoWwiseSoundObj* ResidentEnvSoundObj;

    /// <summary>Effector at the player's position, used to read the effects that touch it</summary>
    [FieldOffset(0x220)]
    [Source("EF3FE0 creates an effector at the main player's position; EF54E0 reads the effects that touch it")]
    public nint EffectorHandle;

    /// <summary>Test of how far the listener is indoors</summary>
    [FieldOffset(0x228)]
    [Source("registered with the render stage as \"SoundListerTester\"")]
    public nint ListenerIndoorProbe;

    /// <summary>Position of the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x240)]
    [Source("EFBC00 writes it and draws the probe shape there")]
    public Vector4 ListenerProbePosition;

    /// <summary>Size of the listener's indoor test</summary>
    [FieldOffset(0x250)]
    [Source("EFBC00 copies it from +260 into the probe settings; EF2940 fills it as well")]
    public float ListenerProbeSize;

    /// <summary>Base size of the listener's indoor test</summary>
    [FieldOffset(0x260)]
    [Source("set to 1.0 and used for the probe settings")]
    public float ListenerProbeBaseSize;

    /// <summary>How far the listener is indoors: 0 outdoors, 1 indoors</summary>
    [FieldOffset(0x264)]
    [Source("EFBC00; sent as RTPC 4 ListenerIndoorRate")]
    public float ListenerIndoorRate;

    /// <summary>Map from map ID to the set of its sound occlusion parts that are switched off (allocator, head and count)</summary>
    [FieldOffset(0x268)]
    [Source("EF4730 looks up the map ID (node +20) and adds or removes the part in the inner set of shorts (node +28)")]
    public nint DisabledOcclusionMaps;

    /// <summary>Head node of the map of switched-off occlusion parts</summary>
    [FieldOffset(0x270)]
    [Source("map head of +268 (constructor 6AFB1B7, EF4730)")]
    public nint DisabledOcclusionMapsHead;

    /// <summary>Number of maps with switched-off occlusion parts</summary>
    [FieldOffset(0x278)]
    [Source("map count of +268 (constructor 6AFB1B7); each entry has its own set (EF4730)")]
    public long DisabledOcclusionMapCount;

    /// <summary>Position the sound regions and resident sounds measure their range from</summary>
    [FieldOffset(0x280)]
    [Source("EF54E0: camera position when +456 is set, player position otherwise; read by the sound regions")]
    public Vector4 RegionCheckPosition;

    /// <summary>Whether the range position is valid</summary>
    [FieldOffset(0x290)]
    [Source("EF54E0 sets it with +280")]
    public bool HasRegionCheckPosition;

    /// <summary>Set of the hit sounds played lately (allocator, head and count)</summary>
    [FieldOffset(0x298)]
    [Source("EF40D0 adds hits and keeps 16 at most")]
    public nint RecentHitSounds;

    /// <summary>Head node of the recent hit sounds</summary>
    [FieldOffset(0x2A0)]
    [Source("tree head of +298 (constructor 6AFB1B7)")]
    public nint RecentHitSoundsHead;

    /// <summary>Number of recent hit sounds</summary>
    [FieldOffset(0x2A8)]
    [Source("tree count of +298, compared with 16 in EF40D0")]
    public long RecentHitSoundCount;

    /// <summary>Environment place type now used for sound; 999 = not set</summary>
    [FieldOffset(0x2B0)]
    [Source("EFA620 compares it with the new type and sends Set_State_EnvPlaceType")]
    public short EnvPlaceType;

    /// <summary>Common place type now used for sound</summary>
    [FieldOffset(0x2B4)]
    [Source("EFA620 compares and sends state CommonPlaceType \"_%02d\"")]
    public int CommonPlaceType;

    /// <summary>Seconds left before the common place type may change again</summary>
    [FieldOffset(0x2B8)]
    [Source("EFA620 starts it when +2B4 changes and lets +2B4 change again when it has run out")]
    public float CommonPlaceTypeDelay;

    /// <summary>Reverb type last sent to Wwise; -1 = none yet</summary>
    [FieldOffset(0x2BC)]
    [Source("EFBA00 compares it with the wanted type before it calls F0D5E0")]
    public int AppliedReverbType;

    /// <summary>Reverb type set by a cutscene; -1 = none</summary>
    [FieldOffset(0x2C0)]
    [Source("EF50D0 writes it from SoundCutsceneParam.ReverbType, EF0700 sets -1; EFBA00 checks it first")]
    public int CutsceneReverbType;

    /// <summary>Reverb type of the last sound region that had one; it stays after the player leaves the region, -1 = none yet</summary>
    [FieldOffset(0x2C4)]
    [Source("EFBA00 writes it only when a sound region with a reverb type is found (WorldSoundMan C1CD90); only the constructor sets -1")]
    public int LastRegionReverbType;

    /// <summary>Reverb type that replaces the map's own; -1 = none</summary>
    [FieldOffset(0x2C8)]
    [Source("EF4FB0 sets it; EFBA00 checks it after +2C0 and +2C4")]
    public int OverrideReverbType;

    /// <summary>Reverb type the automatic reverb found</summary>
    [FieldOffset(0x2CC)]
    [Source("EFBA00 writes the type found by the object at +210")]
    public int AutoReverbType;

    /// <summary>Reverb type of the map; -1 = automatic</summary>
    [FieldOffset(0x2D0)]
    [Source("EFBA00 reads it; from the default info of the map (map info +82); below 0 the automatic reverb is used")]
    public sbyte MapReverbType;

    /// <summary>Whether the automatic reverb decides the reverb type</summary>
    [FieldOffset(0x2D1)]
    [Source("sent as RTPC UsingAutoReverb")]
    public bool IsAutoReverbUsed;

    /// <summary>Whether the automatic wind sound at cliffs is off</summary>
    [FieldOffset(0x2D2)]
    [Source("EFAA50 sets it from MapDefaultInfoParam.isDisableAutoCliffWind or the setting of the sound region")]
    public bool IsAutoCliffWindDisabled;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0x2D4)]
    [Source("EFAA50 sets it from the sound region, a cutscene or the map and sends RTPC OutdoorIndoor")]
    public int OutdoorIndoor;

    /// <summary>Hero last sent to Wwise</summary>
    [FieldOffset(0x2D8)]
    [Source("EFAA50 compares it with the player's hero type before it sends the hero state with F0DC20")]
    public byte HeroId;

    /// <summary>List of the heroes whose sound banks are loaded (allocator, begin, end and capacity end)</summary>
    [FieldOffset(0x2E0)]
    [Source("EF8B20 adds the hero IDs of the local and session players and loads \"hero%02d\"")]
    public nint LoadedHeroBanks;

    /// <summary>First hero of the loaded hero banks</summary>
    [FieldOffset(0x2E8)]
    [Source("vector begin of +2E0 (EF8B20)")]
    public nint LoadedHeroBanksBegin;

    /// <summary>End of the loaded hero banks</summary>
    [FieldOffset(0x2F0)]
    [Source("vector end of +2E0 (EF8B20)")]
    public nint LoadedHeroBanksEnd;

    /// <summary>End of the memory for the loaded hero banks</summary>
    [FieldOffset(0x2F8)]
    [Source("vector capacity end of +2E0 (EF8B20, constructor 6AFB1B7)")]
    public nint LoadedHeroBanksCapacityEnd;

    /// <summary>Simple occlusion ID last sent to Wwise</summary>
    [FieldOffset(0x300)]
    [Source("EFAA50 compares it before it sends the state EasyOcclusionID")]
    public byte EasyOcclusionId;

    /// <summary>Seconds the player height of the map kind just left is still kept</summary>
    [FieldOffset(0x304)]
    [Source("EFAA50 starts it at 7 when the kind of map changes and sets the other map kind's height RTPC to 0 when it runs out")]
    public float PlayerHeightKeepTime;

    /// <summary>Whether the player is on an open field map: 0 no, 1 yes, 255 no map yet</summary>
    [FieldOffset(0x308)]
    [Source("EFAA50 picks RTPC 1Bh PlayerPosHeight_Open when it is 1 and 1Ah PlayerPosHeight_Legacy when 0")]
    public byte IsOpenFieldMap;

    /// <summary>Chooses and plays the background music</summary>
    [FieldOffset(0x310)]
    [Source("EF2940 starts it (EFD9C0); EMEVD handlers 604E10 to 604EB0 pass their requests to it")]
    public SoundBgmController* BgmController;

    /// <summary>Plays random environment sounds around the player</summary>
    [FieldOffset(0x318)]
    [Source("EF2940 starts it (EE3D40), EF2680 calls EE3D20")]
    public SoundAutoEnvSpawner* AutoEnvSpawner;

    /// <summary>Seconds left of the fade to silence; -1 = no fade</summary>
    [FieldOffset(0x320)]
    [Source("EF1710 reads and EF2010 writes it (map change code C37850); EF54E0 counts it down")]
    public float FadeOutTime;

    /// <summary>Volume 0-1 used to fade sound at a map change</summary>
    [FieldOffset(0x324)]
    [Source("EF4C90 multiplies it into the volume; set to 0 at map end and 1 in game")]
    public float MapFadeVolume;

    /// <summary>Not named yet. Seen: mulss CS::CSSoundImp+324 MapFadeVolume.</summary>
    [FieldOffset(0x328)]
    public float Unk_328;

    /// <summary>Volume that is 0 while sound is muted, 1 otherwise</summary>
    [FieldOffset(0x32C)]
    [Source("EF4E90 multiplies it into the volume; the update sets 0 or 1 from a static flag")]
    public float MuteVolume;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSSoundImp+328.</summary>
    [FieldOffset(0x330)]
    public float Unk_330;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSSoundImp+328.</summary>
    [FieldOffset(0x334)]
    public float Unk_334;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSSoundImp+328.</summary>
    [FieldOffset(0x338)]
    public float Unk_338;

    /// <summary>Seconds left before the fade at a map change starts; -1 = idle</summary>
    [FieldOffset(0x33C)]
    [Source("EF54E0 counts it down and sets -1 when it ends")]
    public float FadeOutDelay;

    /// <summary>Seconds a voice bank stays loaded after its last use</summary>
    [FieldOffset(0x350)]
    [Source("EF2940 reads it as a parameter from 0 to 99, 6 by default")]
    public float VoiceBankKeepTime;

    /// <summary>Map of the loaded voice banks (allocator, head and count)</summary>
    [FieldOffset(0x358)]
    [Source("EEE550 adds and EFA3C0 walks and removes entries")]
    public nint VoiceBanks;

    /// <summary>Head node of the voice bank map</summary>
    [FieldOffset(0x360)]
    [Source("map head of +358 (EFA3C0)")]
    public nint VoiceBanksHead;

    /// <summary>Number of loaded voice banks</summary>
    [FieldOffset(0x368)]
    [Source("map count of +358 (constructor 6AFB1B7)")]
    public long VoiceBankCount;

    /// <summary>Whether voice banks stay loaded for a while after use</summary>
    [FieldOffset(0x370)]
    [Source("EFA3C0: when 0 banks are unloaded at once, else after their time at entry +24 runs out")]
    public bool IsVoiceBankUnloadDelayed;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x378)]
    public ulong Unk_378;

    /// <summary>Not named yet. Seen: passed as rdx to 6D6B72; set to 0.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    /// <summary>
    /// Debug: shows the IDs of the sounds that play<br/>
    /// Points to a CS::CSFD4MoWwiseDbgSoundIdViewer<br/>
    /// </summary>
    [FieldOffset(0x390)]
    [Source("EF0FF0 creates it (F0AAB0)")]
    public nint DebugSoundIdViewer;

    /// <summary>
    /// Debug: plays sounds picked by hand<br/>
    /// Points to a CS::CSFD4DbgSoundPlayer<br/>
    /// </summary>
    [FieldOffset(0x398)]
    [Source("EF0FF0 creates it (EE5A90)")]
    public nint DebugSoundPlayer;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x3A0)]
    public byte Unk_3A0;

    /// <summary>Debug: draws the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x3A2)]
    [Source("EFBC00 draws the probe shape when it is set (EFBEBD)")]
    public bool DrawListenerProbe;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x3A8)]
    public nint DLNonCopyable_3A8;

    /// <summary>Not named yet. Seen: compared with CS::CSSoundImp+3F0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x3E8)]
    public ulong Unk_3E8;

    /// <summary>Not named yet. Seen: compared with CS::CSSoundImp+3E8; compared with a calculation with CS::CSSoundImp+3E8.</summary>
    [FieldOffset(0x3F0)]
    public ulong Unk_3F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x400)]
    public ulong Unk_400;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 135740.</summary>
    [FieldOffset(0x420)]
    public ulong Unk_420;

    /// <summary>Not named yet. Seen: passed as rdx to 135740.</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 135740.</summary>
    [FieldOffset(0x438)]
    public ulong Unk_438;

    /// <summary>Not named yet. Seen: passed as rdx to 135740.</summary>
    [FieldOffset(0x440)]
    public ulong Unk_440;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x450)]
    public byte Unk_450;

    /// <summary>Debug: play region and asset sounds whatever the distance</summary>
    [FieldOffset(0x455)]
    [Source("6D8BB0 plays the asset sound without the distance test when it is set")]
    public bool ForceSoundsActive;

    /// <summary>Where sound ranges are measured from: 1 the camera (default), 0 the player</summary>
    [FieldOffset(0x456)]
    [Source("the constructor sets 1 (word at +454 = 10000h); EF54E0 copies the camera position to +280 when it isn't 0, else the main player's")]
    public bool UseCameraForRegions;

    /// <summary>Debug: tell Wwise that a movie is playing</summary>
    [FieldOffset(0x457)]
    [Source("ORed into RTPC IsPlayingMovie")]
    public bool ForceMoviePlaying;

    /// <summary>Debug: tell Wwise that the multi-vision event runs</summary>
    [FieldOffset(0x458)]
    [Source("EF54E0 ORs it into the multi-vision state")]
    public bool ForceMultiVisionEvent;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    /// <summary>Not named yet. Seen: compared with CS::CSSoundImp+4B8; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x4B0)]
    public ulong Unk_4B0;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSoundImp+4B0; compared with CS::CSSoundImp+4B0; set to 0.</summary>
    [FieldOffset(0x4B8)]
    public ulong Unk_4B8;

    /// <summary>Debug: whether ForcedEnvPlaceType replaces the environment place type</summary>
    [FieldOffset(0x501)]
    [Source("EFA669 tests it before the type of the region or map")]
    public bool IsEnvPlaceTypeForced;

    /// <summary>Debug: environment place type to use</summary>
    [FieldOffset(0x502)]
    [Source("EFA672 uses it when +501 is set")]
    public short ForcedEnvPlaceType;

    /// <summary>Debug: simple occlusion ID to use; negative = the player's own</summary>
    [FieldOffset(0x504)]
    [Source("EFAA50 uses it instead of the player's when it isn't negative")]
    public short ForcedEasyOcclusionId;
}
