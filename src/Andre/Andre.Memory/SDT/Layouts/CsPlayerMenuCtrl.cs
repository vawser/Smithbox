using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found. Menu that opens when the player uses certain goods or spells, such as a yes/no question</summary>
[GameClass("NS_SPRJ::CsPlayerMenuCtrl", Vtable = 0x2B19648)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CsPlayerMenuCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Goods whose menu is open or asked for, with the item category in the high bits; -1 for none</summary>
    [FieldOffset(0x8)]
    [Source("E0D610 stores the item when EquipParamGoods.opmeMenuType is set; E0D130 sets -1")]
    public int GoodsId;

    /// <summary>vtable of an embedded NS_SPRJ::SprjMagicId, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint MagicId_10;

    /// <summary>Spell whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("E0D690 stores the spell when Magic.opmeMenuType is set; E0D140 sets -1")]
    public int MagicId;

    /// <summary>Progress of the menu: 0 none, 1 asked for, 2 open, 3 confirmed for an item, 4 item animation, 5 confirmed for a spell</summary>
    [FieldOffset(0x20)]
    [Source("debug menu E0D0A0 with the names None, WaitOpenMenu, OpenMenu, WaitUse, PlayItemAnim; 5 is a confirmed spell (E0D230)")]
    public int State;

    /// <summary>Not named yet. Seen: returned by E0D150 virtual NS_SPRJ::CsPlayerMenuCtrl[A8]; set to 0.</summary>
    [FieldOffset(0x24)]
    public uint Unk_24;

    /// <summary>vtable of an embedded NS_SPRJ::CsChrMenuFlags, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint CsChrMenuFlags;

    /// <summary>Not named yet. Seen: or a calculation with a calculation with argument rdx; or a calculation with argument rdx; shr 3.</summary>
    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public MenuHandle MenuHandle;
}
