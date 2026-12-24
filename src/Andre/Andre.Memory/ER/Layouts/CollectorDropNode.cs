using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x60. It has no vtable, so the game doesn't tell its name. An item offered on a sleeping character.</summary>
[GameClass("CS::MapItemManImpl+60")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct CollectorDropNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public CollectorDropNode* Next;

    [FieldOffset(0x8)]
    [Source("used when an item is taken out of the list")]
    public CollectorDropNode* Previous;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextCollectorDropNumber; compared on lookup")]
    public int ItemHandle;

    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Handle of the character the item belongs to.</summary>
    [FieldOffset(0x30)]
    [Source("compared with the character's handle on lookup")]
    public long OwnerHandle;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
