using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPostureControlModule</summary>
[GameClass("CS::CSChrPostureControlModule", Vtable = 0x2C13BB0, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrPostureControlModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Priority of each value in PostureRates; the smaller number wins.</summary>
    [FieldOffset(0x10)]
    [Source("function 47E450 takes a rate only when its priority isn't above the stored one; update 47E470 resets all four to the highest number")]
    public fixed int RatePriorities[4];

    /// <summary>Shares given by the animation: the first scales the posture of the equipment, the others go to the behavior graph as they are.</summary>
    [FieldOffset(0x20)]
    [Source("time act event 10150 eases them from its start to its end value and stores them through 47E450; 47E7C0 multiplies the PostureControlParam values with the first, 47E470 hands the others to the behavior graph; cleared each update")]
    public fixed float PostureRates[4];

    /// <summary>Moves each of the 14 posture values gently to its new target.</summary>
    [FieldOffset(0x30)]
    [Source("14 CSEasingValue of 40 bytes, made by the constructor; 47E470 starts one when its target changes and gives the result to a variable of the behavior graph")]
    public fixed byte EasedAngles[560];

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); tested for 0; set to 0.</summary>
    [FieldOffset(0x268)]
    public ulong Unk_268;
}
