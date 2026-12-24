using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::EquipGameData points to at 0x338. It has no vtable, so the game doesn't tell its name. Which items are refilled from the storage box, as chosen by the player. The list of up to 2048 item ID and on/off pairs starts at the beginning.</summary>
[GameClass("CS::EquipGameData+338")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x400C)]
public unsafe struct AutoReplenishSettings
{
    /// <summary>Number of items in the list.</summary>
    [FieldOffset(0x4008)]
    [Source("loop limit of every search in the list; saved")]
    public int Count;
}
