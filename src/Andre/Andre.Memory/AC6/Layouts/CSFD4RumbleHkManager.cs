using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSFD4RumbleHkManager. Plays camera shakes and the controller vibrations that go with them.</summary>
[GameClass("CS::CSFD4RumbleHkManager", Vtable = 0x386E780, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSFD4RumbleHkManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Number of shakes and vibrations that can be handled at once.</summary>
    [FieldOffset(0x10)]
    [Source("A5C390, A5BC30 and A5C250 accept only a slot number below it")]
    public int SlotCount;

    /// <summary>Holds the shakes and vibrations.</summary>
    [FieldOffset(0x18)]
    [Source("A5CC70 asks it for the vibration of a slot number")]
    public nint SlotPool;

    /// <summary>Number of shakes and vibrations that are playing.</summary>
    [FieldOffset(0x20)]
    [Source("A5C4B0 walks that many and adds them up to a matrix for the camera; A5C100 lowers it when it stops one")]
    public uint PlayingCount;

    [FieldOffset(0x24)]
    public float Unk_24;

    /// <summary>Slot numbers, the playing ones first.</summary>
    [FieldOffset(0x28)]
    [Source("list of ushort; A5C100 moves a stopped slot behind the playing ones")]
    public nint SlotIndices;

    /// <summary>File with the shakes and vibrations.</summary>
    [FieldOffset(0x38)]
    [Source("constructor A563A0 asks the rumble repository for \"RumbleHk\"; 685180 looks an ID up in it")]
    public FD4HkRumblebndResCap* RumbleBank;

    /// <summary>Sound file for controllers that vibrate by audio.</summary>
    [FieldOffset(0x40)]
    [Source("constructor A563A0 asks the sound file repository for \"rumble\"")]
    public nint RumbleSoundBank;
}
