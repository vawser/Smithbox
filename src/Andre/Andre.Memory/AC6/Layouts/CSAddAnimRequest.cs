using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrActionFlagModule points to at 0x65C. It has no vtable, so the game doesn't tell its name. Request for an animation laid over the current one</summary>
[GameClass("CS::CSChrActionFlagModule+65C", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSAddAnimRequest
{
    /// <summary>Number of the added animation; -1 is none.</summary>
    [FieldOffset(0x0)]
    [Source("75F880 stores it, 75EF30 returns it to 76A990")]
    public int AnimId;

    /// <summary>How strongly the animation shows.</summary>
    [FieldOffset(0x4)]
    [Source("75F880 stores it, 75EFB0 returns it to 76A990, which plays nothing at 0")]
    public float Weight;
}
