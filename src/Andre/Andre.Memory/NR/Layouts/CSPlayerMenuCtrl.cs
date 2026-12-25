using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found. Menu that opens when the player uses certain goods or spells, such as a yes/no question or a message window</summary>
[GameClass("CS::CSPlayerMenuCtrl", Vtable = 0x2C3EBE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct CSPlayerMenuCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Goods whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x8)]
    [Source("item of the request when EquipParamGoods.opmeMenuType is set; -1 for none")]
    public int GoodsId;

    /// <summary>Not named yet. Seen: returned by 8228A0 virtual CS::CSPlayerMenuCtrl[A0]; set to argument r8.</summary>
    [FieldOffset(0xC)]
    public uint Unk_C;

    /// <summary>Spell whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x10)]
    [Source("spell of the request when Magic.opmeMenuType is set; -1 for none")]
    public int MagicId;

    /// <summary>Progress of the menu; 1 asked for, 2 open, 3 answered for an item, 4 answered for a spell, 5 ended</summary>
    [FieldOffset(0x14)]
    [Source("1 when asked for (822C50, 822CE0), 3 or 4 when answered (822E90), 5 when closed or cancelled (822830)")]
    public int State;

    /// <summary>Not named yet. Seen: returned by 822880 virtual CS::CSPlayerMenuCtrl[A8].</summary>
    [FieldOffset(0x18)]
    public uint Unk_18;

    /// <summary>vtable of an embedded CS::CSChrMenuFlags, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint ChrMenuFlags;

    /// <summary>Not named yet. Seen: bits 10h tested; bits 1 tested; bits 6 tested.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Not named yet. Seen: returned by 822870 virtual CS::CSPlayerMenuCtrl[50]; set to argument r8; set to -1.</summary>
    [FieldOffset(0x40)]
    public uint Unk_40;
}
