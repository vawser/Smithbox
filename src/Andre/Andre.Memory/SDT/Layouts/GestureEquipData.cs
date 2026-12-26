using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::GestureEquipData. Gestures put into the gesture slots of one player, a leftover.</summary>
[GameClass("NS_SPRJ::GestureEquipData", Vtable = 0x29CAF30, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GestureEquipData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Gesture in each slot: bit 0 is a flag, bits 1 to 15 the gesture ID, the upper half the display position.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 7BACB0 fills them with gestures 1 to 8; texts of 7BB560 for the ID and the display position")]
    public fixed int GestureSlots[8];

    /// <summary>Gesture slot that is selected.</summary>
    [FieldOffset(0x30)]
    [Source("debug text \"Selected Idx\"")]
    public int SelectedSlot;
}
