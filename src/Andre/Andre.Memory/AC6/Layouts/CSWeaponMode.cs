using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrWeaponModule+10 points to at 0x40. It has no vtable, so the game doesn't tell its name. One mode of a weapon, with its own ammunition and heat</summary>
[GameClass("CS::CSChrWeaponModule+10+40", Size = 0x110)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x110)]
public unsafe struct CSWeaponMode
{
    /// <summary>Rounds in the magazine. A weapon without a magazine keeps all its rounds here; -1 is endless.</summary>
    [FieldOffset(0x58)]
    [Source("907750 fills it up to the magazine size (90A6C0); 903B30 adds ReserveAmmo to it for the HUD")]
    public int LoadedAmmo;

    /// <summary>Rounds outside the magazine; -1 is endless.</summary>
    [FieldOffset(0x5C)]
    [Source("90BD60 takes the rounds for the magazine from it; 907750 stores -1 for a weapon without a limit and 0 for one without a magazine")]
    public int ReserveAmmo;

    /// <summary>Rounds put aside while the magazine is being filled; 0 otherwise.</summary>
    [FieldOffset(0x60)]
    [Source("9058A0 and 908B60 move LoadedAmmo into it, 90BD60 adds it back to the new rounds and clears it")]
    public int AmmoBeforeReload;

    /// <summary>Shots the weapon fires before its reload time starts.</summary>
    [FieldOffset(0x64)]
    [Source("909700 works it out; 907020 starts RemainBurstShots with it, less one")]
    public int ShotsPerBurst;

    /// <summary>Shots left until the reload time starts.</summary>
    [FieldOffset(0x68)]
    [Source("907020 takes 1 off for each shot and starts the reload time at 0")]
    public int RemainBurstShots;

    /// <summary>Seconds until the weapon can shoot again after a shot or burst. The reload of a magazine has its own time, ReloadElapsed.</summary>
    [FieldOffset(0x78)]
    [Source("907020 adds BehaviorParam.reloadTimeSecond after the last shot of a burst, 907DB0 counts it down; the debug text 909EA0 prints it as the reload time")]
    public float ReloadTimer;

    /// <summary>Time in seconds until the next shot of the burst.</summary>
    [FieldOffset(0x88)]
    [Source("907020 adds BehaviorParam.shootInterval between the shots of a burst, 907DB0 counts it down")]
    public float ShotIntervalTimer;

    /// <summary>How the magazine is filled: 0 all at once, 1 round by round over time; -1 is neither.</summary>
    [FieldOffset(0xA0)]
    [Source("908D20 stores the answer of 158E1E0 and picks the update by it: 908940 for 0, 908B60 for 1")]
    public int ReloadKind;

    /// <summary>The magazine is being reloaded (ReloadKind 0).</summary>
    [FieldOffset(0xA4)]
    [Source("908940 sets it for an empty magazine or a request, clears it when the time is over and fills the magazine")]
    public bool IsReloading;

    /// <summary>Length of the magazine reload in seconds.</summary>
    [FieldOffset(0xA8)]
    [Source("908940 works it out from the weapon and the character's rates and ends the reload when ReloadElapsed reaches it")]
    public float ReloadTime;

    /// <summary>Seconds since the magazine reload started.</summary>
    [FieldOffset(0xB0)]
    [Source("908940 adds the frame time while IsReloading is set and clears it at the end")]
    public float ReloadElapsed;

    /// <summary>Progress of the magazine reload, 0 to 1.</summary>
    [FieldOffset(0xB4)]
    [Source("908940 stores ReloadElapsed divided by ReloadTime")]
    public float ReloadProgress;

    /// <summary>Time gathered for the next round (ReloadKind 1), in seconds; below 0 the refill still waits.</summary>
    [FieldOffset(0xBC)]
    [Source("908B60 adds the frame time and gives rounds for each full interval; when a refill has to wait it starts below 0, with a wait of its own for an empty magazine")]
    public float RefillTimer;

    /// <summary>Heat of the weapon; at 1000 it overheats.</summary>
    [FieldOffset(0xD0)]
    [Source("9005D0 adds to it and caps it at 1000; 908810 lowers it, never below 0")]
    public float Heat;

    /// <summary>Time in seconds until the weapon starts to cool.</summary>
    [FieldOffset(0xD4)]
    [Source("9005D0 sets it to EquipParamWeapon.heat_ShootDelay, or heat_OverHeatShootDelay when the weapon overheats; 908810 counts it down before it lowers Heat")]
    public float CoolingDelayTimer;

    /// <summary>The weapon has overheated and hasn't cooled down enough yet.</summary>
    [FieldOffset(0xD8)]
    [Source("9005D0 sets it when Heat reaches 1000, 908810 clears it when Heat has fallen to EquipParamWeapon.heat_OverHeatEndPoint")]
    public bool IsOverheated;

    /// <summary>Muzzle of the last shot, counted from BehaviorParam.shootDmyPolyId.</summary>
    [FieldOffset(0xE0)]
    [Source("907020 copies NextMuzzleOffset into it before it moves on")]
    public int LastMuzzleOffset;

    /// <summary>Muzzle of the next shot, counted from BehaviorParam.shootDmyPolyId.</summary>
    [FieldOffset(0xE4)]
    [Source("907020 moves it on by one step towards BehaviorParam.shootEndDmyPolyId (902710)")]
    public int NextMuzzleOffset;
}
