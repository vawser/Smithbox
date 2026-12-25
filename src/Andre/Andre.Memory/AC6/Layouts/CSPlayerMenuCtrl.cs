using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSPlayerMenuCtrl. Its size isn't known: the struct ends at the last field found. Menu that opens when the player uses certain goods, such as a yes/no question or a message window</summary>
[GameClass("CS::CSPlayerMenuCtrl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSPlayerMenuCtrl
{
    /// <summary>Goods whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x8)]
    [Source("item of the request when EquipParamGoods.opmeMenuType is set; -1 for none")]
    public int GoodsId;

    /// <summary>Magic row whose menu is open or asked for; -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("D7AC70 looks the Magic row up by it and reads yesNoDialogMessageId and opmeMenuType; -1 when over")]
    public int MagicId;

    /// <summary>Progress of the menu: 0 none, 1 asked for, 2 open, 3 answered yes for an item, 5 answered yes for a Magic row, 7 to be closed</summary>
    [FieldOffset(0x20)]
    [Source("D7AB10 sets 1; D7AC70 opens the menu at 1 and sets 2, after a yes 3 for an item and 5 for a Magic row, at 7 it closes everything; 0 when it is over")]
    public int State;
}
