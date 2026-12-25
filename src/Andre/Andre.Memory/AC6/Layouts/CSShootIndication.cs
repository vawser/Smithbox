using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrShootIndicationModule points to at 0x18. It has no vtable, so the game doesn't tell its name. A shooter that is announced to the main player</summary>
[GameClass("CS::CSChrShootIndicationModule+18", Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSShootIndication
{
    /// <summary>Handle of the character that shoots.</summary>
    [FieldOffset(0x8)]
    [Source("862210 stores the handle of the shooter; 862330 looks the character up with it")]
    public ulong ShooterHandle;

    /// <summary>Time in seconds a timed warning stays.</summary>
    [FieldOffset(0x14)]
    [Source("862210 sets it to 0.1; 862330 counts it down for entries with IsTimed and clears IsRefreshed below 0")]
    public float RemainTime;

    /// <summary>The warning stays for this update.</summary>
    [FieldOffset(0x18)]
    [Source("862210 sets it for each shot; 862330 removes the warning when it isn't set, and clears it for entries without IsTimed")]
    public bool IsRefreshed;

    /// <summary>The warning stays for RemainTime instead of one update.</summary>
    [FieldOffset(0x19)]
    [Source("862210 stores its argument; 862330 lets RemainTime decide for these entries")]
    public bool IsTimed;
}
