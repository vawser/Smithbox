using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldObjActManImpl. Holds the object acts (doors, levers, chests) of every loaded map block</summary>
[GameClass("NS_SPRJ::SprjWorldObjActManImpl", Vtable = 0x298D9D8, Size = 0x26E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26E0)]
public unsafe struct WorldObjActMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The loaded maps' area and block information.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 6BD230 stores its argument")]
    public WorldRes* WorldRes;

    /// <summary>Number of map areas.</summary>
    [FieldOffset(0x18)]
    [Source("6BD230 counts the array after it")]
    public int AreaCount;

    /// <summary>Array of map areas.</summary>
    [FieldOffset(0x20)]
    [Source("6BD230 makes entries of 80h bytes")]
    public nint Areas;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x28)]
    [Source("6BD230 counts the array after it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x30)]
    [Source("6BD230 makes entries of E0h bytes")]
    public nint Blocks;

    /// <summary>Linked list of object act states from the host that are applied after a delay.</summary>
    [FieldOffset(0x26A0)]
    [Source("6BDD60 adds entries, 6BEAC0 counts their time down, applies the state and takes them out with 6BE0A0; the debug menu lists WldID, MyListIdx, HostState and KickRemainTime")]
    public nint PendingSyncList;

    /// <summary>Seconds between two times that object act messages from other players are read; 0 for every update.</summary>
    [FieldOffset(0x26B0)]
    [Source("6BD230 sets 0; 6BE740 sets NetSyncTimeLeft to it, and works in every update when it is 0; debug menu 6BD860 can change it")]
    public float NetSyncInterval;

    /// <summary>Seconds until messages are read again; not used while NetSyncInterval is 0.</summary>
    [FieldOffset(0x26C0)]
    [Source("6BE740 counts it down and reads the messages with 8D8750, 8D92C0 and 8D8540 when it is over")]
    public float NetSyncTimeLeft;

    /// <summary>Debug switch: the states are not sent to other players.</summary>
    [FieldOffset(0x26C8)]
    [Source("6BC1B0 does not send while it is set; debug menu 6BD860")]
    public bool IsNetSendDisabled;

    /// <summary>The debug menu exists.</summary>
    [FieldOffset(0x26C9)]
    [Source("6BD860 sets it after it has made the menu")]
    public bool IsDebugMenuMade;

    /// <summary>Debug request to treat the test act as received from another player.</summary>
    [FieldOffset(0x26CA)]
    [Source("debug menu 6BD860; 6BEBB0 then makes up a message from the test block, object act and character as if it had been received, and clears it")]
    public bool IsNetSyncTestRequested;

    /// <summary>Number of the map block for the test; -1 for the one the player is in.</summary>
    [FieldOffset(0x26CB)]
    [Source("debug menu 6BD860; 6BEBB0 takes the block of the player at -1")]
    public sbyte TestBlockIndex;

    /// <summary>Number of the object act for the test.</summary>
    [FieldOffset(0x26CC)]
    [Source("debug menu 6BD860 text MyIdx; read by 6BEBB0 and 6BE2D0")]
    public int TestObjActIndex;

    /// <summary>Number of the character that does the test act; -1 for none.</summary>
    [FieldOffset(0x26D0)]
    [Source("debug menu 6BD860; 6BE390 looks it up among the player slots first, then among the characters of a block")]
    public int TestCharacterIndex;

    /// <summary>Debug input: object act state to send to other players.</summary>
    [FieldOffset(0x26D4)]
    [Source("debug menu 6BD860; 6BE2D0 sends it for the test object act of the player's block with 8DA640 (menu entry Send Host State)")]
    public byte TestHostState;
}
