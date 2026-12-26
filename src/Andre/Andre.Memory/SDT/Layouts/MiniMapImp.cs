using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::MiniMapImp. Draws the mini map of a map block; made of one drawing for each block. Nothing is drawn unless one of two switches at 28 and 29 is on. Nothing was found that turns them on: 28 is only cleared, and 29 is copied for each drawing from a global switch that starts off and that nothing was found to change.</summary>
[GameClass("NS_SPRJ::MiniMapImp", Vtable = 0x2AA3390, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct MiniMapImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of Blocks</summary>
    [FieldOffset(0x10)]
    [Source("C51660 makes a new entry of the list with it")]
    public nint BlockListAllocator;

    /// <summary>Head of the linked list of the mini maps, one for each map block</summary>
    [FieldOffset(0x18)]
    [Source("C51660 adds a new MiniMapBlock to the list; C51520 draws the one with the wanted block ID")]
    public nint Blocks;

    /// <summary>Number of entries in Blocks</summary>
    [FieldOffset(0x20)]
    [Source("C51660 raises it by one for each new entry")]
    public ulong BlockCount;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x28)]
    public ushort Unk_28;

    /// <summary>Map block the game counts as the current one</summary>
    [FieldOffset(0x2C)]
    [Source("C51950 stores its argument, which A768B0 takes from the block at the current index of FieldArea (28), and gives the other values to the entry with that block ID")]
    public int BlockId;

    /// <summary>Where the player is and which way it faces</summary>
    [FieldOffset(0x30)]
    [Source("C51950 stores its argument; C51520 passes it to the drawing C52170")]
    public Matrix4x4 PlayerTransform;
}
