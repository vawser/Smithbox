using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjEventDropItemInfo. The item that the player dropped in this frame, for the event condition that tests it.</summary>
[GameClass("NS_SPRJ::SprjEventDropItemInfo", Vtable = 0x2991D88, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjEventDropItemInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the character that dropped it.</summary>
    [FieldOffset(0x10)]
    [Source("6D9C80 stores its argument")]
    public int DropperHandle;

    [FieldOffset(0x20)]
    [Source("6D9B00 tests it against the region")]
    public Vector4 DropPosition;

    [FieldOffset(0x30)]
    [Source("6D9B00 compares it with the item type of the condition")]
    public int ItemType;

    [FieldOffset(0x34)]
    [Source("6D9B00 compares it with the item ID of the condition")]
    public int ItemId;

    /// <summary>Which item on the ground it became.</summary>
    [FieldOffset(0x38)]
    [Source("6D9C80 stores it, 6D9C60 hands it to MapItemManImpl")]
    public int MapItemId;

    [FieldOffset(0x3C)]
    [Source("6D9C80 sets it, 6D9AC0 clears it each frame")]
    public bool HasDroppedItem;
}
