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

    [FieldOffset(0x328)]
    public float Unk_328;

    [FieldOffset(0x32C)]
    public float Unk_32C;

    [FieldOffset(0x330)]
    public float Unk_330;

    [FieldOffset(0x334)]
    public float Unk_334;

    [FieldOffset(0x338)]
    public uint Unk_338;

    [FieldOffset(0x340)]
    public ulong Unk_340;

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

    [FieldOffset(0xB98)]
    public ulong Unk_B98;

    [FieldOffset(0xBA0)]
    public ulong Unk_BA0;

    [FieldOffset(0xBC0)]
    public ulong Unk_BC0;

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0xD68)]
    [Source("used instead of the wanted type when it isn't -1")]
    public int ForcedReverbType;

    [FieldOffset(0xD70)]
    public ulong Unk_D70;

    [FieldOffset(0xD78)]
    public ulong Unk_D78;
}
