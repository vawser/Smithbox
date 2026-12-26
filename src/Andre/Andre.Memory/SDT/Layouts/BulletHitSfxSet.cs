using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x48. It has no vtable, so the game doesn't tell its name. The hit SFX of one owner's bullets that come from an item with EquipParamGoods.isEstablishment, kept in a ring of 16</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4420)]
public unsafe struct BulletHitSfxSet
{
    /// <summary>Handle of the character whose bullets left the SFX; -1 when the set is free</summary>
    [FieldOffset(0x0)]
    [Source("B1B230 looks the owner's set up with it; B0D8B0 stores -1 when the set is freed")]
    public uint OwnerHandle;

    /// <summary>First of 16 SFX objects of the bullets' hits, used as a ring; they are stored here, this is not a pointer</summary>
    [FieldOffset(0x10)]
    [Source("constructor B0D710 builds 16 FXHGSfxCtrl of 440 from here")]
    public nint Sfx;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Place in Sfx that is replaced next, times two; bit 0 marks a set outside the pool</summary>
    [FieldOffset(0x4410)]
    [Source("constructor B0D710 clears it, B19D20 tests bit 0 to know whether to free the memory")]
    public uint NextIndexAndFlags;

    /// <summary>Next set in the list</summary>
    [FieldOffset(0x4418)]
    [Source("B1B230 follows it")]
    public BulletHitSfxSet* Next;
}
