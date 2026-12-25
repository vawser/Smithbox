using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MoWwiseManImp</summary>
[GameClass("CS::MoWwiseManImp", Vtable = 0x2CB8F18, Size = 0xBB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xBB0)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Whether Wwise failed to start</summary>
    [FieldOffset(0x10)]
    [Source("set when the Wwise start-up fails")]
    public bool IsInitFailed;

    /// <summary>Position of the listener</summary>
    [FieldOffset(0x70)]
    [Source("passed to the listener object 1B9AB0")]
    public Vector4 ListenerPosition;

    /// <summary>Language of the voices: 0 English, 1 none. The game has no other voice language</summary>
    [FieldOffset(0xA0)]
    [Source("F55315 always sets 0; F0D250 looks up the name in the table at 39B6C08, whose only entry is \"enus\", and skips it for 1")]
    public int VoiceLanguage;

    /// <summary>Master volume last sent to Wwise</summary>
    [FieldOffset(0xA4)]
    [Source("product of the CSSoundImp volumes (EF4C90), clamped to 0-1")]
    public float MasterVolume;

    /// <summary>Master volume of the sound options, 0-1</summary>
    [FieldOffset(0xA8)]
    [Source("F0D1A0 stores it from option byte +20 divided by 10")]
    public float InGameMasterVolume;

    /// <summary>Music volume of the sound options, 0-1</summary>
    [FieldOffset(0xAC)]
    [Source("F0D040 stores it from option byte +4 divided by 10")]
    public float BgmVolume;

    /// <summary>Sound effect volume of the sound options, 0-1</summary>
    [FieldOffset(0xB0)]
    [Source("F0D530 stores it from option byte +5 divided by 10")]
    public float SeVolume;

    /// <summary>Voice volume of the sound options, 0-1</summary>
    [FieldOffset(0xB4)]
    [Source("F0E590 stores it from option byte +6 divided by 10")]
    public float VoiceVolume;

    /// <summary>Not named yet. Seen: copied to CS::MoWwiseManImp+B7C; set to 0.</summary>
    [FieldOffset(0xB8)]
    public uint Unk_B8;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    /// <summary>Whether the reverb buses are set up</summary>
    [FieldOffset(0xD0)]
    [Source("set after the aux buses are filled")]
    public bool AreAuxBusesInitialized;

    /// <summary>Reverb type in use, 0-8</summary>
    [FieldOffset(0xD4)]
    [Source("sent as RTPC ReverbType")]
    public int ReverbType;

    /// <summary>Reverb type the buses were last filled for</summary>
    [FieldOffset(0xD8)]
    [Source("F0E680 compares it with +D4 and fills the bus arrays on a change")]
    public int AppliedReverbType;

    /// <summary>Number of reverb buses in use</summary>
    [FieldOffset(0x3E0)]
    [Source("count of the 16-entry arrays at +E0, +1E0 and +2E0 (F0BE30)")]
    public int AuxBusCount;

    /// <summary>Reverb type the bus arrays were made for</summary>
    [FieldOffset(0x3E4)]
    [Source("reverb type the arrays were filled for; sound objects compare it")]
    public int AuxBusReverbType;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x3E8)]
    public nint DLNonCopyable;

    /// <summary>Last value of each game parameter sent to Wwise: 0 TimeOfDay, 1 WindStrength, 2 ReverbType, 4 ListenerIndoorRate, 5 OutdoorIndoor, 6 WeatherType and so on</summary>
    [FieldOffset(0x8B8)]
    [Source("F0D460 writes entry RTPC number*4; names in the table at 39B63D0")]
    public fixed float RtpcValues[37];

    /// <summary>Player state for sound: 0 default, 1 near death, 2 from death to respawn, 3 invisible from the ultimate art of the Duchess (the sound data calls this hero "Lady")</summary>
    [FieldOffset(0x94C)]
    [Source("F0E1D0 stores it and sends the state LocalPlayerState")]
    public int PlayerState;

    /// <summary>Whether the automatic reverb is in use</summary>
    [FieldOffset(0x950)]
    [Source("sent as RTPC UsingAutoReverb")]
    public bool IsUsingAutoReverb;

    /// <summary>Wwise state of the environment place type</summary>
    [FieldOffset(0x954)]
    [Source("state hash sent to Set_State_EnvPlaceType")]
    public uint EnvPlaceTypeState;

    /// <summary>Wwise state of the common place type</summary>
    [FieldOffset(0x958)]
    [Source("state hash sent to CommonPlaceType")]
    public uint CommonPlaceTypeState;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0x95C)]
    [Source("sent as RTPC OutdoorIndoor")]
    public int OutdoorIndoor;

    /// <summary>Cutscene the music follows; 0 = none</summary>
    [FieldOffset(0x960)]
    [Source("sent as state BgmCutsceneId")]
    public int BgmCutsceneId;

    /// <summary>Wwise state of the weather</summary>
    [FieldOffset(0x964)]
    [Source("state hash sent to StateWeatherType")]
    public uint WeatherTypeState;

    /// <summary>Wwise state of the simple occlusion</summary>
    [FieldOffset(0x968)]
    [Source("state hash sent to EasyOcclusionID")]
    public uint EasyOcclusionState;

    /// <summary>Wwise state of the multi-vision event</summary>
    [FieldOffset(0x96C)]
    [Source("state hash sent to IsMultiVisionEvent")]
    public uint MultiVisionEventState;

    /// <summary>Wwise state of the pause</summary>
    [FieldOffset(0x970)]
    [Source("state hash sent to IsPause")]
    public uint PauseState;

    /// <summary>Wwise state of the retry dialog</summary>
    [FieldOffset(0x974)]
    [Source("state hash sent to IsVisibleRetryDialog")]
    public uint RetryDialogState;

    /// <summary>Wwise state of the expedition's course: matching, day 1 to 3 with their phases and boss fights, tutorial</summary>
    [FieldOffset(0x978)]
    [Source("F0DA60 stores the hash and sends the state GameFlow")]
    public uint GameFlowState;

    /// <summary>Wwise state of the hero, Balance to Attacker</summary>
    [FieldOffset(0x97C)]
    [Source("F0DC20 stores the hash and sends the hero's state")]
    public uint HeroIdState;

    /// <summary>Wwise state of whether the player is inside the circle</summary>
    [FieldOffset(0x980)]
    [Source("F0DF00 stores the hash and sends the state IsInTheCircle")]
    public uint IsInTheCircleState;

    /// <summary>Wwise state of the hot spot</summary>
    [FieldOffset(0x984)]
    [Source("F0DD10 stores the hash and sends the state HotSpot")]
    public uint HotSpotState;

    /// <summary>Wwise state of the crystal curse area</summary>
    [FieldOffset(0x988)]
    [Source("F0D9B0 stores the hash and sends the state CrystalCurseArea")]
    public uint CrystalCurseAreaState;

    /// <summary>Wwise state shared by the boss fights: none or 1 to 5</summary>
    [FieldOffset(0x98C)]
    [Source("F0D7E0 stores the hash and sends the state BossCommonState")]
    public uint BossCommonState;

    /// <summary>Wwise state of the personal story of a hero: none or one of the ten heroes</summary>
    [FieldOffset(0x990)]
    [Source("F0E0D0 stores the hash and sends the state PersonalScenario")]
    public uint PersonalScenarioState;

    /// <summary>Wwise state of the sky in use</summary>
    [FieldOffset(0x994)]
    [Source("F0E410 stores the hash and sends the state Skydome \"_%03d\"")]
    public uint SkydomeState;

    /// <summary>Wwise state of the changed map: Default, Snow, Volcano, Rot, GreatHollow or UgRuins</summary>
    [FieldOffset(0x998)]
    [Source("F0E250 stores the hash and sends the state RareMapCondition")]
    public uint RareMapConditionState;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x9A0)]
    public ulong Unk_9A0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x9A8)]
    public ulong Unk_9A8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x9C8)]
    public ulong Unk_9C8;

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0xB80)]
    [Source("used instead of the wanted type when it isn't -1")]
    public int ForcedReverbType;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB88)]
    public ulong Unk_B88;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xB90)]
    public ulong Unk_B90;
}
