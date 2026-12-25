using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name. The hit SFX of one owner's bullets that come from an item with EquipParamGoods.isEstablishment, kept in a ring of 16</summary>
[GameClass("CS::CSBulletManagerImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4220)]
public unsafe struct BulletHitSfxSet
{
    /// <summary>Handle of the character whose bullets left the SFX</summary>
    [FieldOffset(0x0)]
    [Source("-1 when empty; 393520 frees the set when the owner is gone")]
    public ulong OwnerHandle;

    /// <summary>First of 16 SFX objects of the bullets' hits, used as a ring</summary>
    [FieldOffset(0x10)]
    [Source("3931F0 builds 16 SFX objects of 420h bytes here and 3934C0 stops them")]
    public nint Sfx;

    /// <summary>Place in Sfx that is replaced next, times two; bit 0 marks a set outside the pool</summary>
    [FieldOffset(0x4210)]
    [Source("3931F0 clears it, 3934C0 keeps only bit 0, destructor 3A1E10 tests bit 0 to free a set on its own")]
    public uint NextIndexAndFlags;

    /// <summary>Next set in the list</summary>
    [FieldOffset(0x4218)]
    [Source("list link used by the manager")]
    public BulletHitSfxSet* Next;
}
