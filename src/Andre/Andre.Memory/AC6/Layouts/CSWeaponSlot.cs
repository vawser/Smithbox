using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrWeaponModule points to at 0x10. It has no vtable, so the game doesn't tell its name. One of the 32 weapon slots</summary>
[GameClass("CS::CSChrWeaponModule+10", Size = 0x480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x480)]
public unsafe struct CSWeaponSlot
{
    /// <summary>Number of this weapon slot.</summary>
    [FieldOffset(0x28)]
    [Source("the functions of a slot pick the slot of the other side with it (906C30, 907A80)")]
    public byte SlotIndex;

    /// <summary>First of the two weapon modes of 110 bytes, with what tells them their character and slot.</summary>
    [FieldOffset(0x40)]
    [Source("906450 stores the address of 30; the functions reach it as 40 + magazine * 110")]
    public nint Magazine0Interface;

    /// <summary>Number of weapon modes in use, up to two.</summary>
    [FieldOffset(0x260)]
    [Source("904700, 903B30 and 904AF0 refuse a mode that isn't below it")]
    public int WeaponModeCount;

    /// <summary>Weapon mode in use.</summary>
    [FieldOffset(0x264)]
    [Source("9057C0 returns the mode it names; update 908030 changes it")]
    public int WeaponModeIndex;

    /// <summary>How long the weapon's current animation has been playing, in seconds.</summary>
    [FieldOffset(0x300)]
    [Source("the debug text 9099D0 prints it as the playback time of the animation; 905230 adds the frame time")]
    public float WeaponAnimTime;
}
