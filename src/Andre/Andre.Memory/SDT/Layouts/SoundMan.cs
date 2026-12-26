using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>global3D6CE08. Its size isn't known: the struct ends at the last field found. Volumes, reverb, environment sound and output settings that the game gives FMOD (game class NS_SPRJ::SoundMan)</summary>
[GameClass("global3D6CE08")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct SoundMan
{
    /// <summary>Not named yet. Seen: passed as rcx to 1C7CC10; passed as rcx to 1C7CD70; passed as rcx to 1C7CC30.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>vtable of an embedded DLKR::DLAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint DLAllocator;

    /// <summary>Language of the voices</summary>
    [FieldOffset(0x144)]
    [Source("11521D0 returns it; shown as Current Voice Language in the debug menu")]
    public int VoiceLanguage;

    /// <summary>Overall volume now, 0 to 1</summary>
    [FieldOffset(0x148)]
    [Source("92F330 moves it toward +14C and gives 0.7 times it to FMOD")]
    public float MasterVolume;

    /// <summary>Overall volume it moves to</summary>
    [FieldOffset(0x14C)]
    [Source("92EA30 sets it with the time in +150")]
    public float MasterVolumeTarget;

    /// <summary>Seconds until the overall volume is reached</summary>
    [FieldOffset(0x150)]
    [Source("92EA30 sets it; 92F330 counts it down")]
    public float MasterVolumeTimeLeft;

    /// <summary>Volume for short interruptions of all sound, 0 to 1</summary>
    [FieldOffset(0x154)]
    [Source("92F330 multiplies it into the volume of each sound category")]
    public float InterruptVolume;

    /// <summary>Volume for interruptions it moves to</summary>
    [FieldOffset(0x158)]
    [Source("92F330 raises it to 1 within 0.3 seconds, or lowers it to 0 as fast while +1E4 is set; +1E7 sets it to 0")]
    public float InterruptVolumeTarget;

    /// <summary>Seconds until that volume is reached. Always 0 in this game.</summary>
    [FieldOffset(0x15C)]
    [Source("92F330 always sets it to 0, so that +154 follows +158 at once")]
    public float InterruptVolumeTimeLeft;

    /// <summary>Music volume now, 0 to 1</summary>
    [FieldOffset(0x160)]
    [Source("92F330 takes the target from the game options; 92DFA0 returns it for the volume of movies")]
    public float MusicVolume;

    /// <summary>Music volume it moves to</summary>
    [FieldOffset(0x164)]
    [Source("music volume of the game options divided by 10 (92F330)")]
    public float MusicVolumeTarget;

    /// <summary>Seconds until the music volume is reached</summary>
    [FieldOffset(0x168)]
    [Source("92F330 counts it down")]
    public float MusicVolumeTimeLeft;

    /// <summary>Sound effect volume now, 0 to 1</summary>
    [FieldOffset(0x16C)]
    [Source("92F330, category SE")]
    public float SeVolume;

    /// <summary>Sound effect volume it moves to</summary>
    [FieldOffset(0x170)]
    [Source("effect volume of the game options divided by 10 (92F330)")]
    public float SeVolumeTarget;

    /// <summary>Seconds until the effect volume is reached</summary>
    [FieldOffset(0x174)]
    [Source("92F330 counts it down")]
    public float SeVolumeTimeLeft;

    /// <summary>Voice volume now, 0 to 1</summary>
    [FieldOffset(0x178)]
    [Source("92F330, category Voice")]
    public float VoiceVolume;

    /// <summary>Voice volume it moves to</summary>
    [FieldOffset(0x17C)]
    [Source("voice volume of the game options divided by 10 (92F330)")]
    public float VoiceVolumeTarget;

    /// <summary>Seconds until the voice volume is reached</summary>
    [FieldOffset(0x180)]
    [Source("92F330 counts it down")]
    public float VoiceVolumeTimeLeft;

    /// <summary>Volume of the menu sounds now, 0 to 1. The effect volume of the options is multiplied with it.</summary>
    [FieldOffset(0x184)]
    [Source("92F330, category Menu")]
    public float MenuCategoryVolume;

    /// <summary>Volume of the menu sounds it moves to</summary>
    [FieldOffset(0x188)]
    [Source("92F330 copies it from +1EC each frame")]
    public float MenuCategoryVolumeTarget;

    /// <summary>Seconds until that volume is reached</summary>
    [FieldOffset(0x18C)]
    [Source("92F330 counts it down")]
    public float MenuCategoryVolumeTimeLeft;

    /// <summary>Volume of all other sounds now, 0 to 1. The volumes of the options are multiplied with it.</summary>
    [FieldOffset(0x190)]
    [Source("92F330 uses it for every category but Menu")]
    public float GameCategoryVolume;

    /// <summary>Volume of all other sounds it moves to</summary>
    [FieldOffset(0x194)]
    [Source("92F330 takes it from +1F0 when a menu is opened and sets 1 when it is closed")]
    public float GameCategoryVolumeTarget;

    /// <summary>Seconds until that volume is reached</summary>
    [FieldOffset(0x198)]
    [Source("92F330 sets 0 when a menu is opened, 0.25 when it is closed, and counts it down")]
    public float GameCategoryVolumeTimeLeft;

    /// <summary>FMOD ID of the category Default, FFFF = none</summary>
    [FieldOffset(0x19C)]
    [Source("constructor 92CEC0 asks FMOD for the category Default; 92F330 sets its volume")]
    public ushort DefaultCategoryId;

    /// <summary>Volume FMOD was given last for the category Default</summary>
    [FieldOffset(0x1A4)]
    [Source("92F330 tells FMOD only when the new volume differs from it")]
    public float LastDefaultCategoryVolume;

    /// <summary>FMOD ID of the category Menu, FFFF = none</summary>
    [FieldOffset(0x1A8)]
    [Source("constructor 92CEC0 asks FMOD for the category Menu; 92F330 sets its volume")]
    public ushort MenuCategoryId;

    /// <summary>Volume FMOD was given last for the category Menu</summary>
    [FieldOffset(0x1B0)]
    [Source("92F330 tells FMOD only when the new volume differs from it")]
    public float LastMenuCategoryVolume;

    /// <summary>FMOD ID of the sound effect category, FFFF = none</summary>
    [FieldOffset(0x1B4)]
    [Source("constructor 92CEC0 asks FMOD for the category SE; 92F330 sets its volume")]
    public ushort SeCategoryId;

    /// <summary>Volume FMOD was given last for the sound effect category</summary>
    [FieldOffset(0x1BC)]
    [Source("92F330 tells FMOD only when the new volume differs from it")]
    public float LastSeCategoryVolume;

    /// <summary>FMOD ID of the music category, FFFF = none</summary>
    [FieldOffset(0x1C0)]
    [Source("constructor 92CEC0 asks FMOD for the category Music; 92F330 sets its volume")]
    public ushort MusicCategoryId;

    /// <summary>Volume FMOD was given last for the music category</summary>
    [FieldOffset(0x1C8)]
    [Source("92F330 tells FMOD only when the new volume differs from it")]
    public float LastMusicCategoryVolume;

    /// <summary>FMOD ID of the voice category, FFFF = none</summary>
    [FieldOffset(0x1CC)]
    [Source("constructor 92CEC0 asks FMOD for the category Voice; 92F330 sets its volume")]
    public ushort VoiceCategoryId;

    /// <summary>Volume FMOD was given last for the voice category</summary>
    [FieldOffset(0x1D4)]
    [Source("92F330 tells FMOD only when the new volume differs from it")]
    public float LastVoiceCategoryVolume;

    /// <summary>Overall volume FMOD was given last: 0.7 times MasterVolume, 0 while muted</summary>
    [FieldOffset(0x1D8)]
    [Source("92F330 compares the new overall volume with it and tells FMOD only when it changed")]
    public float LastMasterVolume;

    /// <summary>Speaker mode in use, same values as WantedSpeakerMode</summary>
    [FieldOffset(0x1DC)]
    [Source("92F330 stores the mode after it set FMOD's output")]
    public int AppliedSpeakerMode;

    /// <summary>Speaker mode asked for in the options: 0 stereo, 1 surround mixed into stereo, 2 5.1 surround</summary>
    [FieldOffset(0x1E0)]
    [Source("92F330 takes it from byte +3 of the game options; 1C8E120 turns it into FMOD's mode")]
    public int WantedSpeakerMode;

    /// <summary>Whether all sound is to fade out within 0.3 seconds. Not used in this game.</summary>
    [FieldOffset(0x1E4)]
    [Source("92F330 lowers +158 in the frames it is set and clears it; nothing in this game sets it")]
    public bool IsFadeOutRequested;

    /// <summary>Whether sound is to be paused in this frame</summary>
    [FieldOffset(0x1E5)]
    [Source("92EA70 sets it, called through 1126260 by the cutscene manager (EC8570); 92F330 clears it each frame")]
    public bool IsPauseRequested;

    /// <summary>Whether music, effects and voices are to be silent in this frame</summary>
    [FieldOffset(0x1E6)]
    [Source("92EA70 stores its argument; 92F330 then sets the targets of music, effects and voices to 0, pauses sound too, and clears it")]
    public bool IsSilenceRequested;

    /// <summary>Whether all sound is to be cut off for a moment</summary>
    [FieldOffset(0x1E7)]
    [Source("92EBE0 sets it when a map ends (A6D490); 92F330 then sets +158 to 0, which rises again within 0.3 seconds")]
    public bool IsInterruptRequested;

    /// <summary>Whether the game is silent</summary>
    [FieldOffset(0x1E8)]
    [Source("92EBF0 sets it for the game window (11B4370); 92F330 then uses overall volume 0")]
    public bool IsMuted;

    /// <summary>Whether all sound is paused</summary>
    [FieldOffset(0x1E9)]
    [Source("92F330 stores it after it paused or resumed FMOD")]
    public bool IsPaused;

    /// <summary>Whether a menu was shown in the last frame</summary>
    [FieldOffset(0x1EA)]
    [Source("92F330 compares it with 8C5A40 to see the change")]
    public bool WasMenuShown;

    /// <summary>Volume of the menu sounds, also while no menu is shown</summary>
    [FieldOffset(0x1EC)]
    [Source("1 from constructor 92CEC0; 92F330 uses it as the target of the menu sounds")]
    public float MenuVolumeInMenu;

    /// <summary>Volume of all other sounds while a menu is shown</summary>
    [FieldOffset(0x1F0)]
    [Source("0.5 from constructor 92CEC0; 92F330 uses it as the target of all other sounds")]
    public float GameVolumeInMenu;

    /// <summary>Reverb type in use, -1 = none</summary>
    [FieldOffset(0x1F4)]
    [Source("92EB30 picks it from the player's floor, sound region or diving; 92FC30 blends toward it")]
    public sbyte ReverbSpaceType;

    /// <summary>Reverb value now, between two types while it changes</summary>
    [FieldOffset(0x1F8)]
    [Source("92FC30 moves it toward the type and sets the FMOD parameter sd_reverb_size with it")]
    public float ReverbSpaceValue;

    /// <summary>Seconds until the reverb type is reached</summary>
    [FieldOffset(0x1FC)]
    [Source("92EB30 sets it from +200; 92FC30 counts it down")]
    public float ReverbBlendTimeLeft;

    /// <summary>Seconds a change of the reverb takes</summary>
    [FieldOffset(0x200)]
    [Source("2.6 from constructor 92CEC0; 92EB30 uses it")]
    public float ReverbBlendTime;

    /// <summary>Environment sound type in use, -1 = none; 1 or more means indoors</summary>
    [FieldOffset(0x204)]
    [Source("92EA90 picks it from the player's floor or sound region; 92FC30 blends toward it")]
    public sbyte EnvSoundSpaceType;

    /// <summary>Environment sound value now, between two types while it changes</summary>
    [FieldOffset(0x208)]
    [Source("92FC30 moves it toward the type and sets the FMOD parameter room with it")]
    public float EnvSoundSpaceValue;

    /// <summary>Seconds until the environment sound type is reached</summary>
    [FieldOffset(0x20C)]
    [Source("92EA90 sets it from +210; 92FC30 counts it down")]
    public float EnvSoundBlendTimeLeft;

    /// <summary>Seconds a change of the environment sound takes</summary>
    [FieldOffset(0x210)]
    [Source("2.6 from constructor 92CEC0; 92EA90 uses it")]
    public float EnvSoundBlendTime;

    /// <summary>Whether FMOD mixes the sounds by HDR loudness, where loud sounds push quiet ones back. Off in this game.</summary>
    [FieldOffset(0x214)]
    [Source("constructor 92CEC0 first writes 1, then takes the setting UseHDR of the sound library (1C79760), false in the setting text 2A02510 that the constructor itself passes; 92F330 gives it to 1C8E8D0")]
    public bool UseHdrAudio;

    /// <summary>Whether the output goes through a limiter</summary>
    [FieldOffset(0x215)]
    [Source("constructor 92CEC0 takes the setting UseITLimiter of the sound library (1C79790), true in the setting text 2A02510; 92F330 gives it to 1C8E930")]
    public bool UseLimiter;

    /// <summary>Level under which HDR leaves a sound out, as a factor (the library turns it into decibels). Only matters with UseHdrAudio.</summary>
    [FieldOffset(0x218)]
    [Source("constructor 92CEC0 takes the setting HDRCullingMark of the sound library (1C79210), 0.010 in the setting text 2A02510; 92F330 gives it to 1C8E760")]
    public float HdrCullingLevel;

    /// <summary>Lowest top of the HDR window, as a factor (the library turns it into decibels). Only matters with UseHdrAudio.</summary>
    [FieldOffset(0x21C)]
    [Source("constructor 92CEC0 takes the setting HDRMinTop of the sound library (1C797C0), 0.460 in the setting text 2A02510; 92F330 gives it to 1C8E9E0")]
    public float HdrMinTop;

    /// <summary>How fast the HDR window moves up. Only matters with UseHdrAudio.</summary>
    [FieldOffset(0x220)]
    [Source("constructor 92CEC0 first writes 0.06, then takes the setting AttackValue of the sound library (1C79060), 0.60 in the setting text 2A02510; 92F330 gives it to 1C8E000")]
    public float HdrAttack;

    /// <summary>How fast the HDR window moves down. Only matters with UseHdrAudio.</summary>
    [FieldOffset(0x224)]
    [Source("constructor 92CEC0 takes the setting ReleaseValue of the sound library (1C79090), 0.02 in the setting text 2A02510; 92F330 gives it to 1C8E060")]
    public float HdrRelease;

    /// <summary>List of single sounds that fade in or out</summary>
    [FieldOffset(0x228)]
    [Source("92BD60 adds a fade in, 92BE80 a fade out or pause; 92BFC0 moves them on each frame")]
    public nint SoundFades;

    /// <summary>Whether an environment stream is asked for</summary>
    [FieldOffset(0x230)]
    [Source("92E860 sets it; 92FD40 starts the stream")]
    public bool IsEnvStreamRequested;

    /// <summary>Map area of the environment stream asked for</summary>
    [FieldOffset(0x231)]
    [Source("92FD40 builds the sound ID from it")]
    public byte RequestedEnvArea;

    /// <summary>Map block of the environment stream asked for. Always 0 in this game.</summary>
    [FieldOffset(0x232)]
    [Source("92E860 always sets 0; 92FD40 builds the sound ID from it")]
    public byte RequestedEnvBlock;

    /// <summary>Whether the muffled variant of the stream is asked for</summary>
    [FieldOffset(0x233)]
    [Source("copied from +250; 92FD40 adds 10000 to the sound ID when it is set")]
    public bool RequestedEnvUnderwater;

    /// <summary>Variant of the environment stream asked for</summary>
    [FieldOffset(0x234)]
    [Source("copied from +24C; 92FD40 adds it to the sound ID")]
    public ushort RequestedEnvVariant;

    /// <summary>Whether an environment stream was started</summary>
    [FieldOffset(0x236)]
    [Source("92FD40 sets it when it starts the stream")]
    public bool IsEnvStreamPlaying;

    /// <summary>Map area of the stream that plays</summary>
    [FieldOffset(0x237)]
    [Source("92FD40 compares it with +231 to see a change")]
    public byte PlayingEnvArea;

    /// <summary>Map block of the stream that plays</summary>
    [FieldOffset(0x238)]
    [Source("92FD40 compares it with +232 to see a change")]
    public byte PlayingEnvBlock;

    /// <summary>Whether the muffled variant plays</summary>
    [FieldOffset(0x239)]
    [Source("92FD40 compares it with +233 to see a change")]
    public bool PlayingEnvUnderwater;

    /// <summary>Whether the player was indoors when the stream was started. Stored but not used in this game.</summary>
    [FieldOffset(0x23A)]
    [Source("92FD40 stores whether +204 is 1 or more; nothing reads it")]
    public bool PlayingEnvIndoor;

    /// <summary>Variant of the stream that plays</summary>
    [FieldOffset(0x23C)]
    [Source("92FD40 compares it with +234 to see a change")]
    public ushort PlayingEnvVariant;

    /// <summary>Sound of the environment stream</summary>
    [FieldOffset(0x240)]
    [Source("counted reference to the sound that 92FD40 starts, type y (multichannel stream)")]
    public nint EnvStreamSound;

    /// <summary>Seconds an environment stream takes to fade in or out</summary>
    [FieldOffset(0x248)]
    [Source("3 from constructor 92CEC0; 92FD40 fades the old stream out and the new one in with it")]
    public float EnvStreamFadeTime;

    /// <summary>Environment stream variant that event scripts set with doors, 0 = normal</summary>
    [FieldOffset(0x24C)]
    [Source("92E850 stores the value of EMEVD 2010[05]; 92FD40 adds it to the ID of the environment stream")]
    public int DoorDampeningState;

    /// <summary>Whether the sound of diving is used</summary>
    [FieldOffset(0x250)]
    [Source("92E930 stores the player's IsUnderwater flag of SprjChrDataModule, which the behavior scripts set (HKS act 3011); it forces reverb type 8 and the +10000 environment streams")]
    public bool IsUnderwater;

    /// <summary>Fades the other sounds down during a deathblow</summary>
    [FieldOffset(0x258)]
    [Source("92CEC0 creates an NS_SPRJ::CSNinsatsuMixer (ED7570) with the FMOD parameters ntc_ninsatsu1, 2 and 3")]
    public nint DeathblowMixer;

    /// <summary>Music that a cutscene plays</summary>
    [FieldOffset(0x260)]
    [Source("9310C0 stores the sound a cutscene started; 92F2D0 releases it (CSRemoBgmPlayStopAct)")]
    public nint CutsceneBgm;

    /// <summary>Debug: menu of this manager</summary>
    [FieldOffset(0x268)]
    [Source("930870, called by constructor 92CEC0, creates it; 9307F0 frees it")]
    public nint DebugMenu;

    /// <summary>Debug: sound ID of the environment stream asked for</summary>
    [FieldOffset(0x274)]
    [Source("92FD40 stores the ID it built, 0 when none is asked for; shown by the debug menu")]
    public int RequestedEnvStreamId;

    /// <summary>Debug: reverb type to use, -1 = none</summary>
    [FieldOffset(0x278)]
    [Source("92EB30 uses it instead of the player's place when it is 0 or more")]
    public int ForcedReverbSpaceType;

    /// <summary>Debug: environment sound type to use, -1 = none</summary>
    [FieldOffset(0x27C)]
    [Source("92EA90 uses it instead of the player's place when it is 0 or more")]
    public int ForcedEnvSoundSpaceType;
}
