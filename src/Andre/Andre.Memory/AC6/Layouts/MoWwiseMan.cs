using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MoWwiseManImp. Holds the Wwise settings: listener, volumes and the values sent to the mix</summary>
[GameClass("CS::MoWwiseManImp", Vtable = 0x3B1CD60, Size = 0x660)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x660)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Debug: whether the Wwise authoring tool may connect to the game</summary>
    [FieldOffset(0x18B)]
    [Source("debug menu 1659B10, \"AuthoringTool Connection Enable\"; read nowhere else")]
    public bool ConnectAuthoringTool;

    /// <summary>inferred: Whether Wwise failed to start</summary>
    [FieldOffset(0x250)]
    [Source("1656FC0 starts it at 0; 1657860 skips the shutdown of Wwise when it is set; 1784530 and 17814F0 test it too")]
    public bool IsInitFailed;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x251)]
    public byte Unk_251;

    /// <summary>Not named yet. Seen: compared with argument rdx; set through 16582C0 to argument rdx, by 163CDA0; set to argument rdx.</summary>
    [FieldOffset(0x252)]
    public byte Unk_252;

    /// <summary>Debug: whether SpeakerMask is valid</summary>
    [FieldOffset(0x254)]
    [Source("debug menu text \"SpeakerMaskValue(IsValid)\" in 1659B10; only the menu's test run fills it")]
    public bool HasSpeakerMask;

    /// <summary>Debug: bits of the speakers that the sound device has</summary>
    [FieldOffset(0x258)]
    [Source("debug menu text \"SpeakerMaskValue(IsValid)\" in 1659B10; only the menu's test run \"GetSpeakerMaskValue\" fills it")]
    public int SpeakerMask;

    /// <summary>Position of the listener</summary>
    [FieldOffset(0x2B0)]
    [Source("1658850 stores row 3 of the listener matrix; 1639F60 measures the distance to it")]
    public Vector4 ListenerPosition;

    /// <summary>Direction the listener looks in</summary>
    [FieldOffset(0x2C0)]
    [Source("1658850 stores row 2 of the listener matrix")]
    public Vector4 ListenerForward;

    /// <summary>Up direction of the listener</summary>
    [FieldOffset(0x2D0)]
    [Source("1658850 stores row 1 of the listener matrix")]
    public Vector4 ListenerUp;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 66BE6EC.</summary>
    [FieldOffset(0x2E8)]
    public ulong Unk_2E8;

    /// <summary>Master volume last sent to Wwise</summary>
    [FieldOffset(0x320)]
    [Source("1658610 stores the product of the CSSoundImp volumes and the master volume option")]
    public float MasterVolume;

    /// <summary>Volume 0-1 of everything in a mission, faded when a mission starts and ends</summary>
    [FieldOffset(0x324)]
    [Source("first volume name after MasterVolume in the table 4CBD5F0; 163E2C0 sets it, and D4B6B0 and 126E930 fade it")]
    public float InGameMasterVolume;

    /// <summary>Music volume of the sound options, 0-1</summary>
    [FieldOffset(0x328)]
    [Source("163FFA0 sets it from the option, divided by 10")]
    public float BgmVolume;

    /// <summary>Sound effect volume of the sound options, 0-1</summary>
    [FieldOffset(0x32C)]
    [Source("163FFA0 sets it from the option, divided by 10")]
    public float SeVolume;

    /// <summary>Voice volume of the sound options, 0-1</summary>
    [FieldOffset(0x330)]
    [Source("163FFA0 sets it from the option, divided by 10")]
    public float VoiceVolume;

    /// <summary>Volume 0-1 of cutscenes</summary>
    [FieldOffset(0x334)]
    [Source("sixth name of the table 4CBD5F0, \"RemoVolume\" (1658610)")]
    public float RemoVolume;

    /// <summary>Language of the voice banks</summary>
    [FieldOffset(0x338)]
    [Source("1657D40 returns it, 16586C0 sets it; debug menu \"Language\"")]
    public int VoiceLanguage;

    /// <summary>Whether the listener is moved away from its normal place</summary>
    [FieldOffset(0x350)]
    [Source("1278170 adds the vector at +360 only when it is set")]
    public bool UseListenerOffset;

    /// <summary>Offset added to the position of the listener</summary>
    [FieldOffset(0x360)]
    [Source("1278170 adds it to the player's position")]
    public Vector4 ListenerOffset;

    /// <summary>Reverb type in use, 0-15</summary>
    [FieldOffset(0x370)]
    [Source("1658E30 sends it as RTPC ReverbType and as RoomType, below 10h")]
    public int ReverbType;

    /// <summary>Last values sent to Wwise, by number: 0 TimeOfDay, 1 WindStrength, 2 ReverbType, 4 ListenerIndoorRate, 6 WeatherType, 7 PlayerHPRate, 18 BGM_ID, 30 IsPause and so on</summary>
    [FieldOffset(0x374)]
    [Source("16589B0 writes the entry of each value it sends; order of the names in the table built by 1D5E40")]
    public fixed float SentRtpcValues[34];

    /// <summary>Number of the music that replaces the normal one; below 0 = none</summary>
    [FieldOffset(0x408)]
    [Source("163E600 sets it through 1659130; it wins over +40C unless it is below 0")]
    public float OverrideBgmId;

    /// <summary>Number of the music to play</summary>
    [FieldOffset(0x40C)]
    [Source("1658A40 stores it; sent as RTPC BGM_ID")]
    public float BgmId;

    /// <summary>Whether the automatic reverb is in use</summary>
    [FieldOffset(0x410)]
    [Source("state UsingAutoReverb is set to Yes or No when it changes (1658E30)")]
    public bool IsUsingAutoReverb;

    /// <summary>Wwise state of the sound pause, as a hash</summary>
    [FieldOffset(0x414)]
    [Source("1658FD0 stores the hash of True or False for the state IsPause and posts SystemPause or SystemResume")]
    public uint PauseState;

    /// <summary>Where the player is: 0 outdoors, 1 half indoors, 2 indoors</summary>
    [FieldOffset(0x418)]
    [Source("1658ED0 sends it as the states OutdoorIndoor and OutdoorIndoorForEnv")]
    public int OutdoorIndoor;

    /// <summary>Not named yet. Seen: copied to CS::MoWwiseManImp+430; compared with CS::MoWwiseManImp+430; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x428)]
    public ulong Unk_428;

    /// <summary>Not named yet. Seen: compared with CS::MoWwiseManImp+428; sub CS::MoWwiseManImp+428; set to CS::MoWwiseManImp+428.</summary>
    [FieldOffset(0x430)]
    public ulong Unk_430;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x440)]
    public byte Unk_440;

    /// <summary>Debug: values to use instead of the game's, in the order of SentRtpcValues; -1 = none. Without effect in the retail game</summary>
    [FieldOffset(0x450)]
    [Source("debug menu 1659B10 offers each value as one that overwrites at 0.0 or above; nothing else reads it in this version")]
    public fixed float DebugRtpcValues[34];

    /// <summary>Debug: whether information about the playing sounds is collected</summary>
    [FieldOffset(0x4D8)]
    [Source("debug menu text \"IsEnableGetMoDebugInfo\" in 1659B10")]
    public bool IsDebugInfoEnabled;

    /// <summary>Volumes as last sent to Wwise, in the order from MasterVolume to RemoVolume</summary>
    [FieldOffset(0x5D8)]
    [Source("1658610, 16588B0 and 1658930 store the volume here and at +320 after they sent it")]
    public fixed float SentVolumes[6];

    /// <summary>Debug: reverb type to use; -1 = none</summary>
    [FieldOffset(0x5F0)]
    [Source("1658E30 uses it instead of the wanted type when it isn't -1")]
    public int ForcedReverbType;

    /// <summary>Debug: how the listener follows the camera: 0 fully, 1 not at all, 2 without its position. Without effect in the retail game</summary>
    [FieldOffset(0x5FC)]
    [Source("debug menu 1659B10 shows it with a text for 0, 1 and 2; nothing else reads it in this version")]
    public int ListenerUpdateMode;

    /// <summary>Debug: shows the position of the listener</summary>
    [FieldOffset(0x600)]
    [Source("debug menu text \"ListenerPosDebug\" in 1659B10; read nowhere else")]
    public bool DrawListenerPosition;
}
