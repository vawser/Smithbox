using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name. The hit SFX of one owner's bullets that come from an item with EquipParamGoods.isEstablishment, kept in a ring</summary>
[GameClass("CS::CSBulletManagerImp+48", Size = 0x2F20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F20)]
public unsafe struct BulletHitSfxSet
{
    /// <summary>Handle of the character whose bullets left the SFX</summary>
    [FieldOffset(0x0)]
    [Source("-1 when empty; 6805A0 frees the set when the owner is gone")]
    public ulong OwnerHandle;

    /// <summary>First of 16 SFX of the bullets' hits, used as a ring</summary>
    [FieldOffset(0x10)]
    [Source("vtable of an embedded FX4HG::FXHGSfxCtrl, whose own fields aren't traced")]
    public nint Sfx;

    /// <summary>Place in Sfx that is replaced next, times two; bit 0 would mark a set outside the pool</summary>
    [FieldOffset(0x2F10)]
    [Source("680400 replaces the SFX at half of it and moves it on, back to 0 after 15; 6ADB80 frees a set with bit 0 instead of keeping it for later, but nothing found sets the bit")]
    public uint NextIndexAndFlags;

    /// <summary>Next set in the list</summary>
    [FieldOffset(0x2F18)]
    [Source("list link, 6A4EB0 and 6A7B50")]
    public BulletHitSfxSet* Next;
}
