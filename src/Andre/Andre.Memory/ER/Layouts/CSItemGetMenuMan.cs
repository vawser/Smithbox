using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSItemGetMenuManImpl. Keeps the items the player just picked up until the HUD has shown them</summary>
[GameClass("CS::CSItemGetMenuManImpl", Vtable = 0x2AA3378, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSItemGetMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First item pickup waiting to be shown</summary>
    [FieldOffset(0x8)]
    [Source("head of the list; the HUD reads it (7730A0)")]
    public nint FirstEntry;

    /// <summary>First unused entry of the entry pool</summary>
    [FieldOffset(0x10)]
    [Source("all entries are linked here at start and taken from here (77AEB0)")]
    public nint FreeEntries;

    /// <summary>Memory of all entries</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor from the MENUMAN heap, freed in the destructor")]
    public nint EntryPool;

    /// <summary>True to show every picked up item in the pickup window</summary>
    [FieldOffset(0x20)]
    [Source("77AEB0 adds an entry when this is set even if the item isn't one to announce")]
    public bool AreAllItemsShown;
}
