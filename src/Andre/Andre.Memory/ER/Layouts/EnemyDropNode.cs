using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MapItemManImpl points to at 0x40. It has no vtable, so the game doesn't tell its name. An item left by a defeated character.</summary>
[GameClass("CS::MapItemManImpl+40")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x558)]
public unsafe struct EnemyDropNode
{
    [FieldOffset(0x0)]
    [Source("followed by every walk over the list")]
    public EnemyDropNode* Next;

    [FieldOffset(0x8)]
    [Source("used when an item is taken out of the list")]
    public EnemyDropNode* Previous;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Handle of this world item.</summary>
    [FieldOffset(0x20)]
    [Source("given from NextEnemyDropNumber when the item is created")]
    public int ItemHandle;

    /// <summary>Handle of the character that left the item.</summary>
    [FieldOffset(0x30)]
    [Source("compared with the character's handle on lookup")]
    public long OwnerHandle;

    [FieldOffset(0x121)]
    public byte Unk_121;

    [FieldOffset(0x550)]
    public ulong Unk_550;
}
