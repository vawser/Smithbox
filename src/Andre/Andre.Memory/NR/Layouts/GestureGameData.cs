using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GestureGameData. Gestures of one player.</summary>
[GameClass("CS::GestureGameData", Vtable = 0x2BE6D18, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Gestures the player has, -4 for an empty entry. Each value is the gesture ID times 4; the lowest two bits are flags.</summary>
    [FieldOffset(0x8)]
    [Source("206940 fills 64 with -4; 206D20 compares the value shifted right by 2 with the gesture ID")]
    public fixed int Gestures[64];
}
