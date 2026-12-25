using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MoWwiseManImp</summary>
[GameClass("CS::MoWwiseManImp", Vtable = 0x2BCA5C8, Size = 0xD90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD90)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Function that builds the path of a streamed sound file</summary>
    [FieldOffset(0x98)]
    [Source("function pointer; the function DC5580 builds wem/%c%c/%s paths")]
    public nint BuildWemPath;

    /// <summary>Whether Wwise failed to start</summary>
    [FieldOffset(0x290)]
    [Source("set when the Wwise start-up fails")]
    public bool IsInitFailed;

    [FieldOffset(0x2A0)]
    public MOListenerObject MOListenerObject;

    /// <summary>Position of the listener</summary>
    [FieldOffset(0x2F0)]
    [Source("passed to the listener object 219A70")]
    public Vector4 ListenerPosition;

    /// <summary>Language of the voices: 0 English, 1 French, 2 Italian, 3 German, 4 Spanish, 5 Polish, 6 Russian; 99 = none</summary>
    [FieldOffset(0x320)]
    [Source("index into the table 3B463A8: enus, frfr, itit, dede, eses, plpl, ruru")]
    public int VoiceLanguage;

    /// <summary>Master volume last sent to Wwise</summary>
    [FieldOffset(0x324)]
    [Source("product of the CSSoundImp volumes, clamped to 0-1, sent as MasterVolume")]
    public float MasterVolume;

    /// <summary>Master volume of the sound options, 0-1</summary>
    [FieldOffset(0x328)]
    [Source("DC67C0 stores it from option byte +20 divided by 10")]
    public float InGameMasterVolume;

    /// <summary>Music volume of the sound options, 0-1</summary>
    [FieldOffset(0x32C)]
    [Source("DC6640 stores it from option byte +4 divided by 10")]
    public float BgmVolume;

    /// <summary>Sound effect volume of the sound options, 0-1</summary>
    [FieldOffset(0x330)]
    [Source("DC6AD0 stores it from option byte +5 divided by 10")]
    public float SeVolume;

    /// <summary>Voice volume of the sound options, 0-1</summary>
    [FieldOffset(0x334)]
    [Source("DC75C0 stores it; DC5C00 copies it to the sent values")]
    public float VoiceVolume;

    /// <summary>Not named yet. Seen: copied to CS::MoWwiseManImp+D64; set to 1f.</summary>
    [FieldOffset(0x338)]
    public uint Unk_338;

    /// <summary>Not named yet. Seen: copied to CS::MoWwiseManImp+B0; tested for 0; set to 0.</summary>
    [FieldOffset(0x340)]
    public ulong Unk_340;

    /// <summary>Not named yet. Seen: copied to CS::MoWwiseManImp+B8; tested for 0; set to 0.</summary>
    [FieldOffset(0x348)]
    public ulong Unk_348;

    /// <summary>Whether the reverb buses are set up</summary>
    [FieldOffset(0x350)]
    [Source("set after the aux buses are filled")]
    public bool AreAuxBusesInitialized;

    /// <summary>Reverb type in use, 0-8</summary>
    [FieldOffset(0x354)]
    [Source("sent as RTPC ReverbType")]
    public int ReverbType;

    /// <summary>Reverb type last applied</summary>
    [FieldOffset(0x358)]
    [Source("compared with +354 to see a change")]
    public int AppliedReverbType;

    /// <summary>Number of reverb buses in use</summary>
    [FieldOffset(0x660)]
    [Source("count of the 16-entry arrays at +360, +460 and +560")]
    public int AuxBusCount;

    /// <summary>Reverb type the bus arrays were made for</summary>
    [FieldOffset(0x664)]
    [Source("reverb type the arrays were filled for; sound objects compare it")]
    public int AuxBusReverbType;

    [FieldOffset(0x668)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Last value sent for each of the 34 Wwise parameters</summary>
    [FieldOffset(0xAD8)]
    [Source("last value sent for each entry of the RTPC table at +698")]
    public fixed float RtpcValues[34];

    /// <summary>Player state for sound: 0 default, 1 crouching, 2 riding, 3 resting</summary>
    [FieldOffset(0xB60)]
    [Source("sent as Set_State_PlayerState")]
    public int PlayerState;

    /// <summary>Whether the automatic reverb is in use</summary>
    [FieldOffset(0xB64)]
    [Source("sent as RTPC UsingAutoReverb")]
    public bool IsUsingAutoReverb;

    /// <summary>Wwise state of the environment place type</summary>
    [FieldOffset(0xB68)]
    [Source("state hash sent to Set_State_EnvPlaceType")]
    public uint EnvPlaceTypeState;

    /// <summary>Wwise state of the common place type</summary>
    [FieldOffset(0xB6C)]
    [Source("state hash sent to CommonPlaceType")]
    public uint CommonPlaceTypeState;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0xB70)]
    [Source("sent as RTPC OutdoorIndoor")]
    public int OutdoorIndoor;

    /// <summary>Cutscene the music follows; 0 = none</summary>
    [FieldOffset(0xB74)]
    [Source("sent as state BgmCutsceneId")]
    public int BgmCutsceneId;

    /// <summary>Wwise state of the weather</summary>
    [FieldOffset(0xB78)]
    [Source("state hash sent to StateWeatherType")]
    public uint WeatherTypeState;

    /// <summary>Wwise state of the simple occlusion</summary>
    [FieldOffset(0xB7C)]
    [Source("state hash sent to EasyOcclusionID")]
    public uint EasyOcclusionState;

    /// <summary>Wwise state of the multi-vision event</summary>
    [FieldOffset(0xB80)]
    [Source("state hash sent to IsMultiVisionEvent")]
    public uint MultiVisionEventState;

    /// <summary>Wwise state of the pause</summary>
    [FieldOffset(0xB84)]
    [Source("state hash sent to IsPause")]
    public uint PauseState;

    /// <summary>Wwise state of the retry dialog</summary>
    [FieldOffset(0xB88)]
    [Source("state hash sent to IsVisibleRetryDialog")]
    public uint RetryDialogState;

    /// <summary>Wwise state of the Erdtree: not burning, burning, burning a little</summary>
    [FieldOffset(0xB8C)]
    [Source("state hash sent to TreeBurning; from event flags 302 and 300")]
    public uint TreeBurningState;

    /// <summary>Wwise state of the drained water in m21: before or after</summary>
    [FieldOffset(0xB90)]
    [Source("state hash sent to m21_WaterDischarge; from event flag 124")]
    public uint WaterDischargeState;

    /// <summary>Wwise state of the restored tower: before or after</summary>
    [FieldOffset(0xB94)]
    [Source("state hash sent to RestoreTower; from event flag 330")]
    public uint RestoreTowerState;

    /// <summary>Not named yet. Seen: set to the result of 1F206F0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xB98)]
    public ulong Unk_B98;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xBA0)]
    public ulong Unk_BA0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xBC0)]
    public ulong Unk_BC0;

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0xD68)]
    [Source("used instead of the wanted type when it isn't -1")]
    public int ForcedReverbType;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xD70)]
    public ulong Unk_D70;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0xD78)]
    public ulong Unk_D78;
}
