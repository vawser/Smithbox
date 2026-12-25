using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x9C68. It has no vtable, so the game doesn't tell its name. Name of the player a weapon came from.</summary>
[GameClass("CS::ResultTrackData+9C68", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ResultOwnedItem
{
    /// <summary>Unique ID of the item.</summary>
    [FieldOffset(0x0)]
    [Source("BEA930 copies it from the item")]
    public long ItemUniqueId;

    /// <summary>Name of the player who left the item, up to 16 letters and an end mark.</summary>
    [FieldOffset(0x8)]
    [Source("BEA930 copies 17 letters from the data of the box")]
    public fixed ushort OwnerName[17];
}
