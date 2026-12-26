using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ObjIns points to at 0x10. It has no vtable, so the game doesn't tell its name. Entry of an object in the update list of its map block</summary>
[GameClass("NS_SPRJ::ObjIns+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ObjUpdateSlot
{
    /// <summary>The update list the entry belongs to.</summary>
    [FieldOffset(0x0)]
    [Source("881E20 writes the list's address into each entry")]
    public nint UpdateList;

    /// <summary>The object of this entry.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 872B40 of the object writes itself here")]
    public ObjIns* Object;

    /// <summary>Number of the entry in the list.</summary>
    [FieldOffset(0x10)]
    [Source("881E20 numbers the entries")]
    public ushort Index;

    /// <summary>What to update next: 1 general, 2 material changes, 10h pose of the model, 20h physics, 40h animation, 80h fire. The next 12 bits hold what the running update was asked for; bit 1000000h says that the entry is queued already.</summary>
    [FieldOffset(0x14)]
    [Source("882500 queues the entry the first time bits are asked for; 882330 moves the lower 12 bits up by 12 before it runs the update")]
    public uint UpdateFlags;
}
