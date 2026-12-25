using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventDropItemInfo. The item that the player dropped in this frame, for the event condition that tests it.</summary>
[GameClass("CS::CSEventDropItemInfo", Vtable = 0x3895BC0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSEventDropItemInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Where the item was dropped.</summary>
    [FieldOffset(0x20)]
    [Source("B0B410 tests it against the region of the condition")]
    public Vector4 DropPosition;

    /// <summary>Category of the dropped item, 15 for none.</summary>
    [FieldOffset(0x30)]
    [Source("B0B410 compares it with the item category of the condition; reset to 15 by B0B310")]
    public byte ItemType;

    /// <summary>ID of the dropped item, -1 for none.</summary>
    [FieldOffset(0x34)]
    [Source("B0B410 compares it with the item ID of the condition; reset to -1 by B0B310")]
    public int ItemId;

    /// <summary>Which item on the ground it became.</summary>
    [FieldOffset(0x38)]
    [Source("B0B620 passes it on to the map item manager")]
    public int MapItemId;

    /// <summary>An item was dropped in this frame.</summary>
    [FieldOffset(0x3C)]
    [Source("B0B410 needs it, B0B310 clears it each frame")]
    public bool HasDroppedItem;
}
