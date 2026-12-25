using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMenuData. Values the menus share with the game: dialog results and what the player did in the open menus</summary>
[GameClass("CS::CSMenuData", Vtable = 0x2C3B1E8, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct CSMenuData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x58)]
    public byte Unk_58;

    /// <summary>Answer to the last message box; 0 none yet, 1 yes, 2 no</summary>
    [FieldOffset(0x5A)]
    [Source("ESD GetGenericDialogButtonResult returns it (866920); 0 when 01_010_MessageBox opens, 1 or 2 when it ends (A00480)")]
    public byte GenericDialogResult;

    /// <summary>Number chosen in the number selection dialog; -1 when none</summary>
    [FieldOffset(0x5C)]
    [Source("ESD GetValueFromNumberSelectDialog returns it; FD32A0 sets -1, FD4780 stores the chosen number")]
    public int NumberSelectResult;

    /// <summary>Result of the quit game dialog; 0 none, 1 confirmed, 2 cancelled</summary>
    [FieldOffset(0x60)]
    [Source("SystemInfoDialog sets 0 when made (AA23B0), 2 for one button (AA2470) and 1 for the other (AA24D0)")]
    public byte QuitDialogResult;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x62)]
    public byte Unk_62;

    /// <summary>Not named yet. Seen: tested for 0; set to 0; set to 1.</summary>
    [FieldOffset(0x63)]
    public byte Unk_63;

    /// <summary>True to keep popup menus from showing</summary>
    [FieldOffset(0x64)]
    [Source("written by the map step (C37850); tested by 8507D0 beside IsInGameHudActive and LoadingScreenJob before a popup menu opens")]
    public bool ArePopupMenusBlocked;

    /// <summary>Not named yet. Seen: returned by 866900; set to 2; set to 0.</summary>
    [FieldOffset(0x72)]
    public byte Unk_72;

    /// <summary>True when a talk script has allowed the world map to be opened</summary>
    [FieldOffset(0x73)]
    [Source("ESD SetCanOpenMap (command 140) ends here (868A00, 868A0C)")]
    public bool CanOpenMap;

    /// <summary>vtable of an embedded CS::CSMenuGaitemUseState, whose own fields aren't traced</summary>
    [FieldOffset(0x78)]
    public nint MenuGaitemUseState;

    /// <summary>Not named yet. Seen: compared with 2; compared with 0; tested for 0.</summary>
    [FieldOffset(0x80)]
    public byte Unk_80;

    /// <summary>Not named yet. Seen: used in cmovns with the result of 1F2610; tested for 0.</summary>
    [FieldOffset(0x88)]
    public uint Unk_88;

    /// <summary>Not named yet. Seen: copied to another object; set to 0.</summary>
    [FieldOffset(0x8C)]
    public uint Unk_8C;

    /// <summary>True if the player did something in the menu a talk script opened</summary>
    [FieldOffset(0x90)]
    [Source("ESD DidYouDoSomethingInTheMenu(0) returns it; ClearTalkActionState clears it")]
    public bool DidAnythingInMenu;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 5</summary>
    [FieldOffset(0x91)]
    [Source("ESD DidYouDoSomethingInTheMenu(5) returns it (FD8C90)")]
    public bool DidMenuAction5;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 1</summary>
    [FieldOffset(0x94)]
    [Source("ESD DidYouDoSomethingInTheMenu(1) returns it (FD8C90)")]
    public bool DidMenuAction1;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 2</summary>
    [FieldOffset(0x95)]
    [Source("ESD DidYouDoSomethingInTheMenu(2) returns it (FD8C90)")]
    public bool DidMenuAction2;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 3</summary>
    [FieldOffset(0x96)]
    [Source("ESD DidYouDoSomethingInTheMenu(3) returns it (FD8C90)")]
    public bool DidMenuAction3;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 4</summary>
    [FieldOffset(0x97)]
    [Source("ESD DidYouDoSomethingInTheMenu(4) returns it (FD8C90)")]
    public bool DidMenuAction4;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 6</summary>
    [FieldOffset(0x98)]
    [Source("ESD DidYouDoSomethingInTheMenu(6) returns it (FD8C90)")]
    public bool DidMenuAction6;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 7</summary>
    [FieldOffset(0x99)]
    [Source("ESD DidYouDoSomethingInTheMenu(7) returns it (FD8C90)")]
    public bool DidMenuAction7;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 8</summary>
    [FieldOffset(0x9A)]
    [Source("ESD DidYouDoSomethingInTheMenu(8) returns it (FD8C90)")]
    public bool DidMenuAction8;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 9</summary>
    [FieldOffset(0x9B)]
    [Source("ESD DidYouDoSomethingInTheMenu(9) returns it (FD8C90)")]
    public bool DidMenuAction9;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 10</summary>
    [FieldOffset(0x9C)]
    [Source("ESD DidYouDoSomethingInTheMenu(10) returns it (FD8C90)")]
    public bool DidMenuAction10;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 11</summary>
    [FieldOffset(0x9D)]
    [Source("ESD DidYouDoSomethingInTheMenu(11) returns it (FD8C90)")]
    public bool DidMenuAction11;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 12</summary>
    [FieldOffset(0x9E)]
    [Source("ESD DidYouDoSomethingInTheMenu(12) returns it (FD8C90)")]
    public bool DidMenuAction12;

    /// <summary>Not named yet. Seen: returned by 866940; add.</summary>
    [FieldOffset(0xA4)]
    public uint Unk_A4;

    [FieldOffset(0xC0)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1_C0;
}
