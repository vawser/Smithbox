using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name. The hit SFX of one owner's bullets that come from an item with EquipParamGoods.isEstablishment, kept in a ring of 16</summary>
[GameClass("CS::CSBulletManagerImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct BulletHitSfxSet
{
    /// <summary>Handle of the character whose bullets left the SFX</summary>
    [FieldOffset(0x0)]
    [Source("-1 when empty; 347B10 frees the set when the owner is gone")]
    public ulong OwnerHandle;

    /// <summary>Pointers to the SFX the bullets left at their hits, used as a ring</summary>
    [FieldOffset(0x8)]
    [Source("functions 3479C0 and 347940 write and release 16 pointers here")]
    public fixed ulong Sfx[16];

    /// <summary>Twice the index in Sfx that is replaced next; bit 0 marks a set that is freed on its own, and nothing found sets it</summary>
    [FieldOffset(0x88)]
    [Source("function 3479C0 shifts it right by one for the index of the next SFX, destructor 3595B0 frees only a set with bit 0 on, but 3478D0 starts at 0 and nothing found sets that bit")]
    public uint NextIndexAndFlags;

    /// <summary>Next set in the list</summary>
    [FieldOffset(0x90)]
    [Source("functions 35CDA0 and 35B9A0 follow it")]
    public BulletHitSfxSet* Next;
}
