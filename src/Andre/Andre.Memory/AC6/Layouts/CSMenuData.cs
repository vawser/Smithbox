using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMenuData. Its size isn't known: the struct ends at the last field found. Values the menus share with the game: dialog results and what the player did in the open menus</summary>
[GameClass("CS::CSMenuData")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A2)]
public unsafe struct CSMenuData
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x170)]
    public byte Unk_170;

    /// <summary>Not named yet. Seen: compared with 0; returned by EDA880; returned by DDE97E.</summary>
    [FieldOffset(0x172)]
    public byte Unk_172;

    /// <summary>Not named yet. Seen: set to 0; set to 1.</summary>
    [FieldOffset(0x173)]
    public byte Unk_173;

    /// <summary>True to keep popup menus and summon messages from showing</summary>
    [FieldOffset(0x174)]
    [Source("written by the map step (1271A30); tested before popup menus and summon messages")]
    public bool ArePopupMenusBlocked;

    /// <summary>Enemy chosen for the AC test</summary>
    [FieldOffset(0x178)]
    [Source("ESD function 334 GetACTestEnemySetting returns it (1799FE0)")]
    public int AcTestEnemySetting;

    /// <summary>How the enemy of the AC test behaves</summary>
    [FieldOffset(0x17C)]
    [Source("ESD function 335 GetACTestAISetting returns it (1799FE0)")]
    public byte AcTestAiSetting;

    /// <summary>Not named yet. Seen: compared with 2; compared with 0; set to 1.</summary>
    [FieldOffset(0x188)]
    public byte Unk_188;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 11</summary>
    [FieldOffset(0x198)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction11;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 12</summary>
    [FieldOffset(0x199)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction12;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 2</summary>
    [FieldOffset(0x19A)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction2;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 3</summary>
    [FieldOffset(0x19B)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction3;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 4</summary>
    [FieldOffset(0x19C)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction4;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 25</summary>
    [FieldOffset(0x19E)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction25;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 23</summary>
    [FieldOffset(0x19F)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction23;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 30</summary>
    [FieldOffset(0x1A0)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction30;

    /// <summary>True if the player did the action that ESD DidYouDoSomethingInTheMenu tests with 31</summary>
    [FieldOffset(0x1A1)]
    [Source("jump table of 1798C50")]
    public bool DidMenuAction31;
}
