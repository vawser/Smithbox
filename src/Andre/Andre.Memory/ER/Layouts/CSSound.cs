using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSoundImp</summary>
[GameClass("CS::CSSoundImp", Vtable = 0x2BC7E30, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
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
    [Source("std::list head of +10")]
    public nint ActiveFd4SoundHead;

    /// <summary>Number of active sound instances</summary>
    [FieldOffset(0x20)]
    [Source("std::list count of +10")]
    public long ActiveFd4SoundCount;

    /// <summary>List of sound instances created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x28)]
    [Source("DAEC50, DAED40 and DAEF20 add new CSFD4LocateSoundIns and CSFD4SystemSoundIns")]
    public nint PendingFd4SoundList;

    /// <summary>Head node of the new sound instance list</summary>
    [FieldOffset(0x30)]
    [Source("std::list head of +28")]
    public nint PendingFd4SoundHead;

    /// <summary>Number of new sound instances</summary>
    [FieldOffset(0x38)]
    [Source("std::list count of +28")]
    public long PendingFd4SoundCount;

    /// <summary>Sound object that plays the map's background music</summary>
    [FieldOffset(0x40)]
    [Source("DAFD20 creates it with the name \"MapBgm\", DB1100 releases it")]
    public nint MapBgmSoundObj;

    /// <summary>Sound object that plays menu sounds</summary>
    [FieldOffset(0x48)]
    [Source("DAFDF0 creates it with the name \"Menu\", DB1180 releases it; system sounds are made on it")]
    public nint MenuSoundObj;

    /// <summary>List of the Wwise sound objects being updated (allocator, head and count)</summary>
    [FieldOffset(0x50)]
    [Source("list {allocator, head, count} the update walks; +68 is spliced into it")]
    public nint ActiveSoundObjList;

    /// <summary>Head node of the active sound object list</summary>
    [FieldOffset(0x58)]
    [Source("std::list head of +50")]
    public nint ActiveSoundObjHead;

    /// <summary>Number of active sound objects</summary>
    [FieldOffset(0x60)]
    [Source("std::list count of +50")]
    public long ActiveSoundObjCount;

    /// <summary>List of sound objects created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x68)]
    [Source("DABE60, DABF90 and DAC5C0 add new MoWwiseSoundObj")]
    public nint PendingSoundObjList;

    /// <summary>Head node of the new sound object list</summary>
    [FieldOffset(0x70)]
    [Source("std::list head of +68")]
    public nint PendingSoundObjHead;

    /// <summary>Number of new sound objects</summary>
    [FieldOffset(0x78)]
    [Source("std::list count of +68")]
    public long PendingSoundObjCount;

    /// <summary>List of the sound objects that belong to visual effects (allocator, head and count)</summary>
    [FieldOffset(0x80)]
    [Source("list {allocator, head, count} filled from +98 on update")]
    public nint ActiveSfxSoundList;

    /// <summary>Head node of the effect sound list</summary>
    [FieldOffset(0x88)]
    [Source("std::list head of +80")]
    public nint ActiveSfxSoundHead;

    /// <summary>Number of active effect sounds</summary>
    [FieldOffset(0x90)]
    [Source("std::list count of +80")]
    public long ActiveSfxSoundCount;

    /// <summary>List of effect sounds created since the last update (allocator, head and count)</summary>
    [FieldOffset(0x98)]
    [Source("DAAB40 adds objects named \"Sfx_s%09d\"")]
    public nint PendingSfxSoundList;

    /// <summary>Head node of the new effect sound list</summary>
    [FieldOffset(0xA0)]
    [Source("std::list head of +98")]
    public nint PendingSfxSoundHead;

    /// <summary>Number of new effect sounds</summary>
    [FieldOffset(0xA8)]
    [Source("std::list count of +98")]
    public long PendingSfxSoundCount;

    [FieldOffset(0xB0)]
    public DLPlainLightMutex DLPlainLightMutex;

    [FieldOffset(0xE0)]
    public DLPlainLightMutex DLPlainLightMutex_E0;

    [FieldOffset(0x110)]
    public DLPlainLightMutex DLPlainLightMutex_110;

    /// <summary>Set each frame the game is paused, so the sound engine pauses too</summary>
    [FieldOffset(0x140)]
    [Source("CSPauseManImp 5556F0 sets it; the update sends RTPC and state \"IsPause\" and clears it")]
    public bool IsPauseRequested;

    /// <summary>Whether the always-loaded sound data is ready</summary>
    [FieldOffset(0x141)]
    [Source("set at the end of init after STEP_WaitLoadResidentData, cleared at teardown")]
    public bool IsResidentSoundReady;

    /// <summary>Whether the sound system has started shutting down</summary>
    [FieldOffset(0x142)]
    [Source("DAC720 sets it when it begins the teardown")]
    public bool IsFinalizeStarted;

    /// <summary>Whether the sound system has finished shutting down</summary>
    [FieldOffset(0x143)]
    [Source("DAC720 sets it when the teardown is done")]
    public bool IsFinalizeFinished;

    /// <summary>Whether the in-game sounds (map music, zones, automatic reverb) are set up</summary>
    [FieldOffset(0x144)]
    [Source("DAB1B0 runs once behind it; DABCB0 clears it at map end")]
    public bool IsInGameSoundInitialized;

    /// <summary>Whether the in-game sounds have been started</summary>
    [FieldOffset(0x145)]
    [Source("DAB090 starts the resident environment sound, BGM and automatic environment sounds and sets it")]
    public bool IsInGameSoundStarted;

    /// <summary>Whether sound follows the time, weather and reverb of a cutscene</summary>
    [FieldOffset(0x146)]
    [Source("DAD1A0 sets it with the cutscene's reverb type, DA9C10 clears both; while set the time and weather sent to Wwise come from the cutscene overrides")]
    public bool IsCutsceneSoundActive;

    /// <summary>Set each frame a cutscene plays</summary>
    [FieldOffset(0x147)]
    [Source("the update sends it as RTPC IsPlayingCutScene and clears it")]
    public bool IsCutscenePlayingRequested;

    /// <summary>Last state sent for the multi-vision event</summary>
    [FieldOffset(0x148)]
    [Source("last value sent as state IsMultiVisionEvent")]
    public bool LastMultiVisionState;

    /// <summary>Whether sound is muted while entering a map</summary>
    [FieldOffset(0x149)]
    [Source("DB1040 sets it, DAF400 clears it")]
    public bool IsMapEnterMuteActive;

    /// <summary>Whether a cutscene has started drawing during the map-entry mute</summary>
    [FieldOffset(0x14A)]
    [Source("DAD4D0 sets it when a cutscene draws during the mute and then compares +154 with +158")]
    public bool HasCutsceneDrawnInMute;

    /// <summary>Whether the player is a guest in someone else's session</summary>
    [FieldOffset(0x14B)]
    [Source("DB1A00 sets it each update to whether SessionState is 6; 42B010 reads it")]
    public bool IsInOthersSession;

    /// <summary>Seconds sound has been muted without a cutscene; the mute ends at 3</summary>
    [FieldOffset(0x150)]
    [Source("DAD4D0 adds the frame time and lifts the mute at 3 s")]
    public float MapEnterMuteTime;

    /// <summary>Seconds since the cutscene started drawing during the map-entry mute</summary>
    [FieldOffset(0x154)]
    [Source("DAD4D0 adds the frame time once the cutscene draws")]
    public float CutsceneDrawTime;

    /// <summary>Seconds of cutscene drawing after which the map-entry mute ends; below 0 = never</summary>
    [FieldOffset(0x158)]
    [Source("SoundCutsceneParam.EnterMapMuteStopTimeOnDrawCutscene")]
    public float CutsceneMuteStopTime;

    /// <summary>Cutscene that plays while entering the map</summary>
    [FieldOffset(0x15C)]
    [Source("passed to DA5B40 for the SoundCutsceneParam row")]
    public int MapEnterCutsceneId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>File with the additional event information of the resident sounds</summary>
    [FieldOffset(0x170)]
    [Source("\"wwise_moaeibnd:/AdditionalEventInfo...\" file cap; +88 == 4 means loaded")]
    public nint AdditionalEventInfoFile;

    /// <summary>Additional event information files, one pointer for each of the 7 voice languages</summary>
    [FieldOffset(0x178)]
    [Source("same request as +170, one for each language 0-6")]
    public nint VoiceEventInfoFiles;

    /// <summary>File with the extra sound event info of the DLC</summary>
    [FieldOffset(0x1B0)]
    [Source("DAA6F0 requests AdditionalEventInfo_dlc02.moaeibnd")]
    public nint DlcEventInfoFile;

    /// <summary>Not named yet. Seen: set to the result of 1F3200; points to an object: reads its +88 (UInt8); passed as rdx to virtual 30 of CS::CSFileImp.</summary>
    [FieldOffset(0x1B8)]
    public ulong Unk_1B8;

    /// <summary>Map of the events that can't play again for a number of frames (allocator, head and count)</summary>
    [FieldOffset(0x1F0)]
    [Source("std::map event -> {limit frames, frames since play} from \"LimitedPlayFrame\"")]
    public nint EventPlayLimits;

    /// <summary>Head node of the event play limit map</summary>
    [FieldOffset(0x1F8)]
    [Source("std::map head of +1F0")]
    public nint EventPlayLimitsHead;

    /// <summary>Number of events with a play limit</summary>
    [FieldOffset(0x200)]
    [Source("std::map count of +1F0")]
    public long EventPlayLimitsCount;

    [FieldOffset(0x208)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;

    /// <summary>Map of the effect sound events that only play within a distance in metres (allocator, head and count)</summary>
    [FieldOffset(0x230)]
    [Source("std::map event -> distance from \"SfxEnableDist\"; read by DAAB40")]
    public nint EventSfxDistances;

    /// <summary>Head node of the event distance map</summary>
    [FieldOffset(0x238)]
    [Source("std::map head of +230")]
    public nint EventSfxDistancesHead;

    /// <summary>Number of events with a play distance</summary>
    [FieldOffset(0x240)]
    [Source("std::map count of +230")]
    public long EventSfxDistancesCount;

    /// <summary>Measures which ground materials surround the player</summary>
    [FieldOffset(0x248)]
    [Source("created at init; sends the \"<Zone>_MatRatio_<Material>\" RTPCs")]
    public SoundMaterialProbe* MaterialProbe;

    /// <summary>Picks the reverb type from the shape of the surroundings</summary>
    [FieldOffset(0x250)]
    [Source("created at init; reads SoundAutoReverbSelectParam")]
    public SoundAutoReverb* AutoReverb;

    /// <summary>Sound object of the environment sound that always plays</summary>
    [FieldOffset(0x258)]
    [Source("created as \"ResidentEnvSound\", plays the event of SoundCommonIngameParam row 1")]
    public MoWwiseSoundObj* ResidentEnvSoundObj;

    /// <summary>Effector at the player's position, used to read the effects that touch it</summary>
    [FieldOffset(0x260)]
    [Source("DAC320 creates an effector with 1C97260 at the main player's position; DB2DA0 updates it; DAD3E0 frees it")]
    public nint EffectorHandle;

    /// <summary>Test of how far the listener is indoors</summary>
    [FieldOffset(0x268)]
    [Source("registered with the render stage as \"SoundListerTester\"")]
    public nint ListenerIndoorProbe;

    /// <summary>Position of the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x280)]
    [Source("DB29F0 writes it and draws the probe shape there")]
    public Vector4 ListenerProbePosition;

    /// <summary>Size of the listener's indoor test</summary>
    [FieldOffset(0x290)]
    [Source("copied from +2A0 into the probe settings")]
    public float ListenerProbeSize;

    /// <summary>Base size of the listener's indoor test</summary>
    [FieldOffset(0x2A0)]
    [Source("set to 1.0 and used for the probe settings")]
    public float ListenerProbeBaseSize;

    /// <summary>How far the listener is indoors: 0 outdoors, 1 indoors</summary>
    [FieldOffset(0x2A4)]
    [Source("sent as RTPC ListenerIndoorRate")]
    public float ListenerIndoorRate;

    /// <summary>Map from a map block to the IDs of the assets that are switched off in Wwise's sound occlusion (allocator, head and count)</summary>
    [FieldOffset(0x2A8)]
    [Source("DAC8A0 adds an ID (flag 0) or removes it (flag 1) in the set of a map block; DAC440 applies the sets again when the block's occlusion data is loaded")]
    public nint DisabledOcclusionIds;

    /// <summary>Head node of the map of switched-off occlusion IDs</summary>
    [FieldOffset(0x2B0)]
    [Source("std::map head of +2A8")]
    public nint DisabledOcclusionIdsHead;

    /// <summary>Number of map blocks with switched-off occlusion IDs</summary>
    [FieldOffset(0x2B8)]
    [Source("std::map count of +2A8")]
    public long DisabledOcclusionIdsCount;

    /// <summary>Position the sound regions and resident sounds measure their range from</summary>
    [FieldOffset(0x2C0)]
    [Source("camera position when +3A7 is set, player position otherwise; read by the sound regions")]
    public Vector4 RegionCheckPosition;

    /// <summary>Whether the range position is valid</summary>
    [FieldOffset(0x2D0)]
    [Source("set with +2C0")]
    public bool HasRegionCheckPosition;

    /// <summary>Map of the hit sounds played recently, to stop repeats (allocator, head and count)</summary>
    [FieldOffset(0x2D8)]
    [Source("std::map of at most 16 entries, limits from SoundCommonIngameParam row 12")]
    public nint RecentHitSounds;

    /// <summary>Head node of the recent hit sound map</summary>
    [FieldOffset(0x2E0)]
    [Source("std::map head of +2D8")]
    public nint RecentHitSoundsHead;

    /// <summary>Number of recent hit sounds</summary>
    [FieldOffset(0x2E8)]
    [Source("std::map count of +2D8")]
    public long RecentHitSoundsCount;

    /// <summary>Environment place type now used for sound; 999 = not set</summary>
    [FieldOffset(0x2F0)]
    [Source("sent as state Set_State_EnvPlaceType")]
    public short EnvPlaceType;

    /// <summary>Common place type now used for sound</summary>
    [FieldOffset(0x2F4)]
    [Source("sent as state CommonPlaceType \"_%02d\"")]
    public int CommonPlaceType;

    /// <summary>Seconds left before the common place type may change again</summary>
    [FieldOffset(0x2F8)]
    [Source("DB14A0 starts it when +2F4 changes (SoundCommonIngameParam row 201, 2 s) and lets +2F4 change again when it has run out")]
    public float CommonPlaceTypeDelay;

    /// <summary>Not named yet. Seen: set to CS::CSSoundImp+300 CutsceneReverbType; compared with CS::CSSoundImp+300 CutsceneReverbType.</summary>
    [FieldOffset(0x2FC)]
    public uint Unk_2FC;

    /// <summary>Reverb type set by a cutscene; -1 = none</summary>
    [FieldOffset(0x300)]
    [Source("SoundCutsceneParam.ReverbType; checked first")]
    public int CutsceneReverbType;

    /// <summary>Reverb type of the last sound region that had one; it stays after the player leaves the region, -1 = none yet</summary>
    [FieldOffset(0x304)]
    [Source("DB2800 writes it only when a sound region with a reverb type is found (WorldSoundMan AE2A90); only the constructor sets -1")]
    public int LastRegionReverbType;

    /// <summary>Reverb type that replaces the map's own; -1 = none</summary>
    [FieldOffset(0x308)]
    [Source("checked after +300 and +304")]
    public int OverrideReverbType;

    /// <summary>Reverb type found by the automatic reverb; -1 = none</summary>
    [FieldOffset(0x30C)]
    [Source("result of the automatic reverb")]
    public int AutoReverbType;

    /// <summary>Reverb type of the map; -1 = automatic</summary>
    [FieldOffset(0x310)]
    [Source("from the map default info; below 0 the automatic reverb is used")]
    public sbyte MapReverbType;

    /// <summary>Whether the automatic reverb decides the reverb type</summary>
    [FieldOffset(0x311)]
    [Source("sent as RTPC UsingAutoReverb")]
    public bool IsAutoReverbUsed;

    /// <summary>Whether the automatic wind sound at cliffs is off</summary>
    [FieldOffset(0x312)]
    [Source("DB1A00 sets it from MapDefaultInfoParam.isDisableAutoCliffWind or the setting of the sound region")]
    public bool IsAutoCliffWindDisabled;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0x314)]
    [Source("DB1A00 sets it from the sound region, a cutscene or the map and sends RTPC OutdoorIndoor")]
    public int OutdoorIndoor;

    /// <summary>Simple occlusion ID last sent to Wwise</summary>
    [FieldOffset(0x318)]
    [Source("DB1A00 compares it before it sends the state EasyOcclusionID")]
    public byte EasyOcclusionId;

    /// <summary>Seconds the player height of the map kind just left is still kept</summary>
    [FieldOffset(0x31C)]
    [Source("DB1A00 starts it at 7 when the kind of map changes, counts it down and sets the other map kind's height RTPC to 0 when it runs out")]
    public float PlayerHeightKeepTime;

    /// <summary>Whether the player is on an open field map: 0 no, 1 yes, 255 no map yet</summary>
    [FieldOffset(0x320)]
    [Source("DB1A00 picks RTPC 1Dh PlayerPosHeight_Open when it is 1 and 1Ch PlayerPosHeight_Legacy when 0")]
    public byte IsOpenFieldMap;

    /// <summary>Chooses and plays the background music</summary>
    [FieldOffset(0x328)]
    [Source("DB65A0 and DB6640 leave the music requests of event scripts in it")]
    public SoundBgmController* BgmController;

    /// <summary>Plays random environment sounds around the player</summary>
    [FieldOffset(0x330)]
    [Source("same use as in NR")]
    public SoundAutoEnvSpawner* AutoEnvSpawner;

    /// <summary>Seconds left of the fade to silence; -1 = no fade</summary>
    [FieldOffset(0x338)]
    [Source("DAAAC0 sets 0.5 s, DAA4D0 asks whether it ran out")]
    public float FadeOutTime;

    /// <summary>Volume 0-1 used to fade sound at a map change</summary>
    [FieldOffset(0x33C)]
    [Source("multiplied into MasterVolume; DACBD0 sets 0 at map end and 1 in game")]
    public float MapFadeVolume;

    /// <summary>Not named yet. Seen: mulss CS::CSSoundImp+33C MapFadeVolume; set to 1f.</summary>
    [FieldOffset(0x340)]
    public float Unk_340;

    /// <summary>Volume that is 0 while sound is muted, 1 otherwise</summary>
    [FieldOffset(0x344)]
    [Source("the update sets 0 or 1 from a static flag; multiplied into MasterVolume")]
    public float MuteVolume;

    /// <summary>Volume that turns to 0 when the game window closes</summary>
    [FieldOffset(0x348)]
    [Source("the window procedure E94690 sets 0 on WM_CLOSE; multiplied into MasterVolume")]
    public float WindowVolume;

    /// <summary>Not named yet. Seen: used in mulss with a calculation with CS::CSSoundImp+340; set to 1f.</summary>
    [FieldOffset(0x34C)]
    public float Unk_34C;

    /// <summary>Seconds left before the fade at a map change starts; -1 = idle</summary>
    [FieldOffset(0x350)]
    [Source("counted down before the fade at map end; DAA5C0 asks whether it ran out")]
    public float FadeOutDelay;

    /// <summary>Seconds a voice bank stays loaded after its last use</summary>
    [FieldOffset(0x354)]
    [Source("param value 0-99, 6 s by default, copied into each bank entry")]
    public float VoiceBankKeepTime;

    /// <summary>Map of the loaded voice banks (allocator, head and count)</summary>
    [FieldOffset(0x358)]
    [Source("std::map of the \"vc%03d\" banks with keep time and reference count")]
    public nint VoiceBanks;

    /// <summary>Head node of the voice bank map</summary>
    [FieldOffset(0x360)]
    [Source("std::map head of +358")]
    public nint VoiceBanksHead;

    /// <summary>Number of loaded voice banks</summary>
    [FieldOffset(0x368)]
    [Source("std::map count of +358")]
    public long VoiceBanksCount;

    /// <summary>Whether voice banks stay loaded for a while after use</summary>
    [FieldOffset(0x370)]
    [Source("when 0 banks are loaded and unloaded at once")]
    public bool IsVoiceBankUnloadDelayed;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x378)]
    public ulong Unk_378;

    /// <summary>Not named yet. Seen: passed as rdx to 4F353F0; set to 0.</summary>
    [FieldOffset(0x388)]
    public ulong Unk_388;

    /// <summary>
    /// Debug: shows the IDs of the sounds that play<br/>
    /// Points to a CS::CSFD4MoWwiseDbgSoundIdViewer<br/>
    /// </summary>
    [FieldOffset(0x390)]
    [Source("same type as in NR")]
    public nint DebugSoundIdViewer;

    /// <summary>Debug: plays sounds picked by hand</summary>
    [FieldOffset(0x398)]
    [Source("same type as in NR")]
    public CSFD4DbgSoundPlayer* DebugSoundPlayer;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x3A0)]
    public byte Unk_3A0;

    /// <summary>Debug: draws the shape that probes whether the listener is indoors</summary>
    [FieldOffset(0x3A2)]
    [Source("DB29F0 draws the shape at +280 with the size at +2A0 when it is set")]
    public bool DrawListenerProbe;

    [FieldOffset(0x3A4)]
    public byte Unk_3A4;

    [FieldOffset(0x3A5)]
    public byte Unk_3A5;

    /// <summary>Debug: play region and asset sounds whatever the distance</summary>
    [FieldOffset(0x3A6)]
    [Source("ADEBE0 and 6989F0 skip the range test when set")]
    public bool ForceSoundsActive;

    /// <summary>Where sound ranges are measured from: 1 the camera (default), 0 the player</summary>
    [FieldOffset(0x3A7)]
    [Source("the constructor sets 1; DAD790 copies the camera position to +2C0 when it isn't 0, else the main player's")]
    public bool UseCameraForRegions;

    /// <summary>Debug: tell Wwise that a movie is playing</summary>
    [FieldOffset(0x3A8)]
    [Source("ORed into RTPC IsPlayingMovie")]
    public bool ForceMoviePlaying;

    /// <summary>Debug: tell Wwise that a multi-vision event is running</summary>
    [FieldOffset(0x3A9)]
    [Source("ORed into state IsMultiVisionEvent")]
    public bool ForceMultiVisionEvent;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x3F8)]
    public ulong Unk_3F8;

    /// <summary>Not named yet. Seen: compared with CS::CSSoundImp+408; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x400)]
    public ulong Unk_400;

    /// <summary>Not named yet. Seen: compared with a calculation with CS::CSSoundImp+400; compared with CS::CSSoundImp+400; set to 0.</summary>
    [FieldOffset(0x408)]
    public ulong Unk_408;

    /// <summary>Debug: whether the environment place type is replaced</summary>
    [FieldOffset(0x435)]
    [Source("when set +436 is used as the place type")]
    public bool IsEnvPlaceTypeForced;

    /// <summary>Debug: environment place type to use</summary>
    [FieldOffset(0x436)]
    [Source("used when +435 is set")]
    public short ForcedEnvPlaceType;

    /// <summary>Debug: simple occlusion ID to use, negative = none</summary>
    [FieldOffset(0x438)]
    [Source("DB1A00 uses it in place of the ID of the map when it is not negative")]
    public short ForcedEasyOcclusionId;
}
