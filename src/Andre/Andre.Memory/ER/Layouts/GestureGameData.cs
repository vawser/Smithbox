using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GestureGameData</summary>
[GameClass("CS::GestureGameData", Vtable = 0x29EABB8, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Gestures the player has, -2 for an empty entry. Each value is the gesture ID times 2; the lowest bit is a flag set by the unlock and cleared separately.</summary>
    [FieldOffset(0x8)]
    [Source("saved as one block, filled with -2; the unlock code writes the gesture ID times 2 plus 1")]
    public fixed int Gestures[64];
}
