using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0xA8. It has no vtable, so the game doesn't tell its name. The options from the settings menu.</summary>
[GameClass("CS::GameDataMan+A8", Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct GameOptions
{
    /// <summary>How fast the camera turns, 0 to 10.</summary>
    [FieldOffset(0x8)]
    [Source("4893F0 fills it from the setting Game.Option.Control.RotSpeed and keeps it at 0 to 10; the camera 6BFF30 uses a tenth of it")]
    public byte CameraSpeed;

    /// <summary>Strength of the controller vibration, 0 to 10.</summary>
    [FieldOffset(0x9)]
    [Source("4893F0, setting Game.Option.Control.Rumble, kept at 0 to 10")]
    public byte Rumble;

    /// <summary>Brightness, 0 to 10.</summary>
    [FieldOffset(0xA)]
    [Source("4893F0, setting Game.Option.Disp.Brightness, larger values are cut to 10")]
    public byte Brightness;

    /// <summary>Kind of sound output, 0 to 2.</summary>
    [FieldOffset(0xB)]
    [Source("4893F0, setting Game.Option.Sound.SoundType, kept at 0 to 2")]
    public byte SoundType;

    /// <summary>Volume of everything, 0 to 10.</summary>
    [FieldOffset(0xC)]
    [Source("4893F0, setting Game.Option.Sound.MasterVol")]
    public byte MasterVolume;

    /// <summary>Volume of the music, 0 to 10.</summary>
    [FieldOffset(0xD)]
    [Source("4893F0, setting Game.Option.Sound.MusicVol")]
    public byte MusicVolume;

    /// <summary>Volume of the sound effects, 0 to 10.</summary>
    [FieldOffset(0xE)]
    [Source("4893F0, setting Game.Option.Sound.SeVol")]
    public byte EffectVolume;

    /// <summary>Volume of the voices, 0 to 10.</summary>
    [FieldOffset(0xF)]
    [Source("inferred: 4893F0 fills it after the other volumes in the same way")]
    public byte VoiceVolume;

    /// <summary>Blood setting of older games, 0 to 2.</summary>
    [FieldOffset(0x10)]
    [Source("4893F0, setting Game.Option.Disp.Blood, kept at 0 to 2")]
    public byte Blood;

    /// <summary>Shows subtitles.</summary>
    [FieldOffset(0x11)]
    [Source("4893F0, setting Game.Option.Disp.Subtitle")]
    public bool IsSubtitleEnabled;

    /// <summary>How the HUD is shown.</summary>
    [FieldOffset(0x12)]
    [Source("4893F0, setting Game.Option.Disp.HUD")]
    public byte HudDisplay;

    /// <summary>Setting for turning the camera left and right.</summary>
    [FieldOffset(0x13)]
    [Source("4893F0, setting Game.Option.Control.RotLR")]
    public bool IsCameraXInverted;

    /// <summary>Setting for turning the camera up and down.</summary>
    [FieldOffset(0x14)]
    [Source("4893F0, setting Game.Option.Control.RotUD and the system setting User.Action.YAxisInversion")]
    public bool IsCameraYInverted;

    /// <summary>Uses the left stick button for jumping.</summary>
    [FieldOffset(0x18)]
    [Source("4893F0, setting Game.Option.Control.JumpButtonL3")]
    public bool IsJumpButtonL3;

    /// <summary>The camera reset also levels the view up and down.</summary>
    [FieldOffset(0x19)]
    [Source("4893F0, setting Game.Option.Control.CameraResetUD")]
    public bool IsCameraResetUpDown;

    /// <summary>Setting for the direction of the camera.</summary>
    [FieldOffset(0x1A)]
    [Source("4893F0, setting Game.Option.Control.CameraDirection")]
    public byte CameraDirection;

    /// <summary>Voice chat is turned on.</summary>
    [FieldOffset(0x1D)]
    [Source("48F380 returns it for the local player; the voice chat code 150829C stops when it is off")]
    public bool IsVoiceChatEnabled;

    /// <summary>The picture is shown in HDR, when the display supports it.</summary>
    [FieldOffset(0x1E)]
    [Source("inferred: 4893F0 starts it with the answer of D38DF0 about the display; B976E0 switches the output of the display with it (22DC4F0)")]
    public bool IsHdrEnabled;

    /// <summary>Choice between picture quality and frame rate on consoles.</summary>
    [FieldOffset(0x22)]
    [Source("4893F0, setting Game.Option.Disp.PerformanceMode")]
    public byte PerformanceMode;

    /// <summary>How the camera of the map menu moves, 0 or 1 in the lowest two bits.</summary>
    [FieldOffset(0x42)]
    [Source("4893F0 keeps the setting Game.Option.Control.GetOption_MenuMapCamMoveMode in the lowest two bits")]
    public byte MapCameraMode;

    /// <summary>How boosting is controlled, 0 to 3.</summary>
    [FieldOffset(0x43)]
    [Source("4893F0, setting Game.Option.Control.BoostControl, 3 at first; 792810 tells the values 0 to 3 apart")]
    public byte BoostControl;

    /// <summary>Drops empty weapons without asking.</summary>
    [FieldOffset(0x4B)]
    [Source("inferred: 4893F0 fills it next to LimiterReleaseControl; the only setting text left over is Game.Option.Control.AutoPurge; 7D1F4B only asks whether it is 0")]
    public bool IsAutoPurgeEnabled;

    /// <summary>How the limiter release is triggered: 1 holds two buttons, 0 is the other way.</summary>
    [FieldOffset(0x4C)]
    [Source("4893F0, setting Game.Option.Control.LimitterReleaseControl; 7235B1 waits for held buttons only when it is 1")]
    public byte LimiterReleaseControl;
}
