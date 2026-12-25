using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x8CA8. It has no vtable, so the game doesn't tell its name. One item named by an event.</summary>
[GameClass("CS::ResultTrackData+8CA8", Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct ResultItem
{
    /// <summary>ID of the item.</summary>
    [FieldOffset(0x0)]
    [Source("BEC1B0")]
    public int ItemId;

    /// <summary>Number shown for a weapon.</summary>
    [FieldOffset(0x48)]
    [Source("inferred: 8B8260 works it out from EquipParamWeapon")]
    public int DisplayPower;
}
