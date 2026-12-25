using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrActionFlagModule points to at 0x62C. It has no vtable, so the game doesn't tell its name. How the added animation for held weapons is blended</summary>
[GameClass("CS::CSChrActionFlagModule+62C", Size = 0x1C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSWeaponHoldAnimRequest
{
    /// <summary>The animation asks for a blend.</summary>
    [FieldOffset(0x0)]
    [Source("76CDC0 uses the other values only when it is set, else full strength for players and none for others")]
    public bool IsSet;

    /// <summary>Progress of the blend from 0 to 1.</summary>
    [FieldOffset(0x4)]
    [Source("76CDC0 blends from StartWeight to EndWeight with it")]
    public float BlendRate;

    /// <summary>Strength at the start of the blend.</summary>
    [FieldOffset(0x8)]
    [Source("76CDC0 takes it as the strength at the start of the blend")]
    public float StartWeight;

    /// <summary>Strength at the end of the blend.</summary>
    [FieldOffset(0xC)]
    [Source("76CDC0 takes it as the strength at the end of the blend")]
    public float EndWeight;

    /// <summary>Time in seconds the animation takes to fade out.</summary>
    [FieldOffset(0x10)]
    [Source("76CDC0 copies it to the playing animation and fades it out over that time")]
    public float FadeOutTime;

    /// <summary>The blend starts at the current strength.</summary>
    [FieldOffset(0x15)]
    [Source("76CDC0 starts from the strength the animation has instead of StartWeight when it is set")]
    public bool BlendsFromCurrentWeight;
}
