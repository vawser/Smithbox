using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSItemGetMenuManImpl. Keeps the items the player just picked up until the HUD has shown them</summary>
[GameClass("CS::CSItemGetMenuManImpl", Vtable = 0x38FDA00, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSItemGetMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First item pickup waiting to be shown</summary>
    [FieldOffset(0x8)]
    [Source("head of the list; the HUD reads it (CFB2C0)")]
    public nint FirstEntry;

    /// <summary>First unused entry of the entry pool</summary>
    [FieldOffset(0x10)]
    [Source("all entries are linked here at start and taken from here (D163F0)")]
    public nint FreeEntries;

    /// <summary>Memory of all entries</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor from the MENUMAN heap, freed in the destructor")]
    public nint EntryPool;
}
