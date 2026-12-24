using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventDropItemInfo. The item that the player dropped in this frame, for the event condition that tests it.</summary>
[GameClass("CS::CSEventDropItemInfo", Vtable = 0x2A77978, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSEventDropItemInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the character that dropped it.</summary>
    [FieldOffset(0x10)]
    [Source("561E90 passes the handle of the main player")]
    public long DropperHandle;

    [FieldOffset(0x20)]
    [Source("EcTestEventRegionDrop tests it against the region")]
    public Vector4 DropPosition;

    [FieldOffset(0x30)]
    [Source("compared with the item type of the condition")]
    public int ItemType;

    [FieldOffset(0x34)]
    [Source("compared with the item ID of the condition")]
    public int ItemId;

    /// <summary>Which item on the ground it became.</summary>
    [FieldOffset(0x38)]
    [Source("6004E0 (EMEVD 2003[33]) passes it to _SetTakamusumeFlag of the map item manager")]
    public int MapItemId;

    [FieldOffset(0x3C)]
    [Source("set by 600540, cleared each frame by 6002E0")]
    public bool HasDroppedItem;
}
