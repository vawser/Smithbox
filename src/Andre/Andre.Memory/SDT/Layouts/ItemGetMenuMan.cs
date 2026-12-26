using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ItemGetMenuManImpl. Keeps the items the player just picked up until the HUD has shown them</summary>
[GameClass("NS_SPRJ::ItemGetMenuManImpl", Vtable = 0x29F06D8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ItemGetMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First item pickup waiting to be shown; the entries are linked</summary>
    [FieldOffset(0x8)]
    [Source("8B93D0 puts a new pickup in front; E34AB0 shows it on the HUD")]
    public ItemPickupEntry* FirstEntry;

    /// <summary>First unused entry of the entry pool</summary>
    [FieldOffset(0x10)]
    [Source("the constructor 8B91E0 links all entries here; the destructor 8B9290 puts the used ones back")]
    public ItemPickupEntry* FreeEntries;

    /// <summary>Memory of all entries</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor 8B91E0, freed in the destructor 8B9290")]
    public nint EntryPool;
}
