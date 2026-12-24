using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMenuData. Values the menus share with the game: dialog results and what the player did in the open menus</summary>
[GameClass("CS::CSMenuData", Vtable = 0x2AA15F8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct CSMenuData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public byte Unk_50;

    /// <summary>Result of the quit game dialog; 0 none, 1 confirmed, 2 cancelled</summary>
    [FieldOffset(0x52)]
    [Source("set by SystemInfoDialog, CSLuaEventProxy tests 1")]
    public byte QuitDialogResult;

    /// <summary>Answer to the summon sign question; 1 yes, 2 no or not answered yet</summary>
    [FieldOffset(0x53)]
    [Source("01_020_Sign sets 2 when it opens, then 1 or 2 for the button (7B8EE0); read by the summon sign conditions")]
    public byte SignDialogResult;

    [FieldOffset(0x54)]
    public byte Unk_54;

    /// <summary>Entry chosen in the command selection dialog; -1 for none</summary>
    [FieldOffset(0x58)]
    [Source("set by the command selection dialog jobs, read by 80E6E0")]
    public int CommandSelectResult;

    [FieldOffset(0x5C)]
    public byte Unk_5C;

    [FieldOffset(0x5D)]
    public byte Unk_5D;

    /// <summary>True to keep popup menus and summon messages from showing</summary>
    [FieldOffset(0x5E)]
    [Source("written by the map step (AFBEB0); tested before popup menus and summon messages")]
    public bool ArePopupMenusBlocked;

    [FieldOffset(0x60)]
    public ushort Unk_60;

    [FieldOffset(0x68)]
    public uint Unk_68;

    /// <summary>True when a talk script has allowed the world map to be opened</summary>
    [FieldOffset(0x6D)]
    [Source("ESD SetCanOpenMap ends here (80EF20)")]
    public bool CanOpenMap;

    /// <summary>vtable of an embedded CS::CSMenuGaitemUseState, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint MenuGaitemUseState;

    [FieldOffset(0x78)]
    public byte Unk_78;

    [FieldOffset(0x84)]
    public uint Unk_84;

    /// <summary>True if the player did something in the menu a talk script opened</summary>
    [FieldOffset(0x88)]
    [Source("ESD DidYouDoSomethingInTheMenu(0) returns it; ClearTalkActionState clears it")]
    public bool DidAnythingInMenu;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 1</summary>
    [FieldOffset(0x90)]
    [Source("ESD DidYouDoSomethingInTheMenu(1) returns it; ClearTalkActionState clears it")]
    public bool DidMenuAction1;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 2</summary>
    [FieldOffset(0x91)]
    [Source("ESD DidYouDoSomethingInTheMenu(2) returns it; ClearTalkActionState clears it")]
    public bool DidMenuAction2;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 3</summary>
    [FieldOffset(0x92)]
    [Source("ESD DidYouDoSomethingInTheMenu(3) returns it; ClearTalkActionState clears it")]
    public bool DidMenuAction3;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 4</summary>
    [FieldOffset(0x93)]
    [Source("ESD DidYouDoSomethingInTheMenu(4) returns it; ClearTalkActionState clears it")]
    public bool DidMenuAction4;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
