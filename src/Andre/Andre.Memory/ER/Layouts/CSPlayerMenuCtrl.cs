using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found. Menu that opens when the player uses certain goods or spells, such as a yes/no question or a message window</summary>
[GameClass("CS::CSPlayerMenuCtrl", Vtable = 0x2AB27F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x45)]
public unsafe struct CSPlayerMenuCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Goods whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x8)]
    [Source("item of the request when EquipParamGoods.opmeMenuType is set; -1 for none")]
    public int GoodsId;

    /// <summary>Spell whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0xC)]
    [Source("spell of the request when Magic.opmeMenuType is set; -1 for none")]
    public int MagicId;

    /// <summary>Progress of the menu; 1 asked for, 2 open, 3 answered for an item, 4 answered for a spell, 5 ended</summary>
    [FieldOffset(0x10)]
    [Source("1 when asked for, 2 when the menu is open, 3 or 4 when answered (7C3100, 7C37C0), 5 when closed or cancelled")]
    public int State;

    /// <summary>Not named yet. Seen: returned by 7C28E0 virtual CS::CSPlayerMenuCtrl[A0].</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: returned by 7C28F0 virtual CS::CSPlayerMenuCtrl[C8]; set to 0.</summary>
    [FieldOffset(0x3C)]
    public byte Unk_3C;

    /// <summary>Not named yet. Seen: returned by 7C28C0 virtual CS::CSPlayerMenuCtrl[D0]; set to 0; set to 1.</summary>
    [FieldOffset(0x3D)]
    public byte Unk_3D;

    /// <summary>Not named yet. Seen: returned by 7C29A0 virtual CS::CSPlayerMenuCtrl[D8]; set to 0.</summary>
    [FieldOffset(0x44)]
    public byte Unk_44;
}
