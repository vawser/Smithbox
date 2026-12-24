using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSItemGetMenuManImpl. Its size isn't known: the struct ends at the last field found. Keeps the items the player just picked up until the HUD has shown them</summary>
[GameClass("CS::CSItemGetMenuManImpl", Vtable = 0x2C3B8E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSItemGetMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First item pickup waiting to be shown</summary>
    [FieldOffset(0x8)]
    [Source("head of the list; new pickups are added to it (7E03E0), 7E06B0 empties it")]
    public nint FirstEntry;

    /// <summary>First unused entry of the entry pool</summary>
    [FieldOffset(0x10)]
    [Source("new entries are taken from here (7E03E0), used ones are put back (7E06B0)")]
    public nint FreeEntries;
}
