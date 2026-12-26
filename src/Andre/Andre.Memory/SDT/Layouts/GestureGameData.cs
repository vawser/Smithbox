using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GestureGameData</summary>
[GameClass("NS_SPRJ::GestureGameData", Vtable = 0x29CB438, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct GestureGameData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Gestures the player has, -2 for an empty entry: bit 0 is a flag, bits 1 to 15 the gesture ID, the upper half the display position. A leftover: all gestures are unlocked from the start.</summary>
    [FieldOffset(0x10)]
    [Source("7BB970 fills 41 entries with -2; 7BBB00, called for a new player, unlocks gestures 1 to 41; 7BBC90 loads and 7BBD20 saves them; texts of 7BBEB0")]
    public fixed int Gestures[41];
}
