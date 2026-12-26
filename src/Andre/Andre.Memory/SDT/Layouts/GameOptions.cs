using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::GameDataMan points to at 0x50. It has no vtable, so the game doesn't tell its name. Options set in the menu.</summary>
[GameClass("NS_SPRJ::GameDataMan+50", Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GameOptions
{
    /// <summary>Camera speed, 0 to 10.</summary>
    [FieldOffset(0x0)]
    [Source("\"Camera Speed\" in the debug menu 7BC950; 734790 divides it by 10 for the follow and aim cameras; default 5")]
    public byte CameraSpeed;

    /// <summary>Strength of the controller vibration, 0 to 10.</summary>
    [FieldOffset(0x1)]
    [Source("\"Pad Vibration\" in the debug menu 7BC950; 83B150 divides it by 10; default 10")]
    public byte PadVibration;

    /// <summary>Brightness of the picture without HDR, 0 to 10; 5 is normal.</summary>
    [FieldOffset(0x2)]
    [Source("\"SDR Brightness\" in the debug menu 7BC950; 7BD6F0 makes -1 to 1 of it, 5 is neutral, and 838B50 sets it while HDR is off")]
    public byte Brightness;

    /// <summary>Kind of loudspeakers: 0 stereo, 1 surround mixed into stereo, 2 surround.</summary>
    [FieldOffset(0x3)]
    [Source("\"Sound Type\" in the debug menu 7BC950; 92F330 makes the speaker mode of the sound manager from it")]
    public byte SoundType;

    /// <summary>Volume of the music, 0 to 10.</summary>
    [FieldOffset(0x4)]
    [Source("\"BGM Volume\" in the debug menu 7BC950; 92F330 divides it by 10; default 7")]
    public byte MusicVolume;

    /// <summary>Volume of the sound effects, 0 to 10.</summary>
    [FieldOffset(0x5)]
    [Source("\"SE Volume\" in the debug menu 7BC950; 92F330 divides it by 10; default 7")]
    public byte EffectVolume;

    /// <summary>Volume of the voices, 0 to 10.</summary>
    [FieldOffset(0x6)]
    [Source("\"Voice Volume\" in the debug menu 7BC950; 92F330 divides it by 10; default 7")]
    public byte VoiceVolume;

    /// <summary>Amount of blood shown: 0 none, 1 normal, 2 mild.</summary>
    [FieldOffset(0x7)]
    [Source("\"Blood Lv\" in the debug menu 7BC950; F0C7D0 makes no blood decal at 0 and takes another DecalParam row at 2; 11129C0 hands it to the effects; default 1")]
    public byte BloodLevel;

    /// <summary>Subtitles are shown.</summary>
    [FieldOffset(0x8)]
    [Source("\"Caption Visible\" in the debug menu 7BC950; the subtitle window D5FDE0 hides itself when it is off (DD0850)")]
    public bool AreSubtitlesVisible;

    /// <summary>How the HUD is shown: 0 hidden, 1 always, 2 and 3 parts appear only when needed.</summary>
    [FieldOffset(0x9)]
    [Source("\"FE Visible\" in the debug menu 7BC950; E36510 hides the HUD at 0, always shows it at 1 and shows its parts for a while at 2 and 3 (D40930); default 3")]
    public byte HudMode;

    /// <summary>Sideways camera axis: true for normal, false for inverted.</summary>
    [FieldOffset(0xA)]
    [Source("\"Camera Axis Side\" in the debug menu 7BC950; 9668F0 turns the sideways stick axis around when it is 0; default 1")]
    public bool IsCameraXNormal;

    /// <summary>Up and down camera axis: true for normal, false for inverted.</summary>
    [FieldOffset(0xB)]
    [Source("\"Camera Axis Inverse\" in the debug menu 7BC950; 966960 turns the up and down stick axis around when it is 0; 7BCE60 sets it to 1 when User.Action.YAxisInversion is 0")]
    public bool IsCameraYNormal;

    /// <summary>The lock-on moves to the next enemy when the target is lost.</summary>
    [FieldOffset(0xC)]
    [Source("\"LockOn Auto Switch\" in the debug menu 7BC950; 734790 copies it to LockTgtMan RelockOnLoss")]
    public bool IsLockOnAutoSwitchOn;

    /// <summary>The camera avoids walls by itself.</summary>
    [FieldOffset(0xD)]
    [Source("\"Auto avoidance wall\" in the debug menu 7BC950; 734790 copies it to the switch UseEscapeWall of the camera 73C260")]
    public bool IsAutoWallAvoidanceOn;

    /// <summary>Meant for the old rankings. Not used in this game.</summary>
    [FieldOffset(0xE)]
    [Source("\"Enable Rank Register\" in the debug menu 7BC950, the only code found that touches it after the constructor")]
    public bool IsRankRegistrationOn;

    /// <summary>Button for the jump of the old controls: the left stick button when on, the dash button when off.</summary>
    [FieldOffset(0xF)]
    [Source("\"Jump Button L3\" in the debug menu 7BC950; 960650 takes input 13 hex for the jump when it is on and 14 hex when it is off, 7F1B70 asks for the action with it; the key text kgJump (C79250) shows the matching button; default on")]
    public bool IsJumpOnLeftStick;

    /// <summary>The camera reset also sets the up and down angle.</summary>
    [FieldOffset(0x10)]
    [Source("\"Camera Reset UpDown\" in the debug menu 7BC950; 734790 copies it to ChrExFollowCam IsPitchResetEnabled")]
    public bool IsCameraResetUpDownOn;

    /// <summary>The camera turns by itself at places with a direction camera that follows this option.</summary>
    [FieldOffset(0x11)]
    [Source("\"Camera Direction\" in the debug menu 7BC950; 925060 leaves out the direction camera when it is off and DirectionCameraParam.isUseOption is set")]
    public bool IsCameraDirectionOn;

    /// <summary>Meant for the old rankings. Not used in this game.</summary>
    [FieldOffset(0x12)]
    [Source("\"Rank Register Profile Idx\" in the debug menu 7BC950, the only code found that touches it after the constructor")]
    public sbyte RankProfileIndex;

    /// <summary>Meant for matching with players from other regions. Not used in this game.</summary>
    [FieldOffset(0x13)]
    [Source("\"Allow Global Matching\" in the debug menu 7BC950; besides it only the option menu copies it (7BC600, 7BD400)")]
    public bool IsGlobalMatchingAllowed;

    /// <summary>Voice chat.</summary>
    [FieldOffset(0x14)]
    [Source("\"Voice Chat\" in the debug menu 7BC950; 7C2FF0 returns it for the local player")]
    public bool IsVoiceChatOn;

    /// <summary>Name shown for other players: 0 the character name, else the online user name.</summary>
    [FieldOffset(0x15)]
    [Source("\"Other Player Name Notation\" in the debug menu 7BC950; 7BD320 tests it for 0, C79D80 and 8C6E10 then show the character name")]
    public byte PlayerNameDisplay;

    /// <summary>Attacks can be aimed with the stick while locked on, when not 0.</summary>
    [FieldOffset(0x16)]
    [Source("\"Is Enable LockOn Attack DirCtrl\" in the debug menu 7BC950; the pad code 7F0A70 only tests it for 0")]
    public byte LockOnAttackDirection;

    /// <summary>The player's melee attacks and projectiles pick a target by themselves while nothing is locked on, when not 0.</summary>
    [FieldOffset(0x17)]
    [Source("\"Auto Lock\" in the debug menu 7BC950; B2E090 looks for the melee target point and B30920 for the target of the player's bullets only when it is not 0; default 1")]
    public byte AutoTarget;

    /// <summary>How the title screen starts: 0 goes online, other values start offline.</summary>
    [FieldOffset(0x18)]
    [Source("\"Title BootMode\" in the debug menu 7BC950; 7BD6C0 tests it for 0 together with Menu.IsEnableOnlineMode; DFF280 clears FrpgNetMan IsNetworkWanted otherwise")]
    public byte TitleBootMode;

    /// <summary>Old option for summon signs. Not used in this game.</summary>
    [FieldOffset(0x19)]
    [Source("\"Is Hide White Sign In Sign Enemy World\" in the debug menu 7BC950; the option menu copies it and 7BD280 sets it for older option files; nothing was found that tests it")]
    public bool AreSignsHiddenInOtherWorlds;

    /// <summary>HDR output is used when the display can do it.</summary>
    [FieldOffset(0x1A)]
    [Source("838B50 hands it to the display with 130080, which works only for a display marked for HDR")]
    public bool UseHdr;

    /// <summary>Brightness of the picture with HDR, 0 to 10; 5 is normal.</summary>
    [FieldOffset(0x1B)]
    [Source("7BD6F0 takes it in place of Brightness while HDR is on, 5 is neutral; default 5")]
    public byte HdrBrightness;

    /// <summary>Highest HDR brightness, 0 for 500 and 100 more per step.</summary>
    [FieldOffset(0x1C)]
    [Source("7BD750 turns it into 500 plus 100 per step and 838B50 sets it as the largest brightness")]
    public byte HdrPeakBrightness;

    /// <summary>HDR colour strength, 5 is normal.</summary>
    [FieldOffset(0x1D)]
    [Source("inferred: 7BD7A0 and 7BD770 make two factors around 1 from it, 5 is neutral; 838B50 sets them with the HDR values")]
    public byte HdrSaturation;

    /// <summary>Language of the texts.</summary>
    [FieldOffset(0x24)]
    [Source("7BD280 sets the system property Localize.TextLang with it, 11523D0")]
    public int TextLanguage;

    /// <summary>Language of the voices.</summary>
    [FieldOffset(0x28)]
    [Source("7BD280 sets the system property Localize.VoiceLang with it, 1152490")]
    public int VoiceLanguage;

    /// <summary>Password for the old password matching, 8 letters and an end mark.</summary>
    [FieldOffset(0x2C)]
    [Source("\"Matching Keyword\" in 7BD870; 7BD7D0 sets it with at most 8 letters")]
    public fixed ushort MatchingPassword[9];
}
