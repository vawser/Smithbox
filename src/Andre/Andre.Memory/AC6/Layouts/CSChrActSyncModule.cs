using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrActSyncModule. Keeps the actions of a character the same for all players of an online session</summary>
[GameClass("CS::CSChrActSyncModule", Vtable = 0x37FF820, Size = 0x240)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x240)]
public unsafe struct CSChrActSyncModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Time in seconds during which actions from the network are ignored.</summary>
    [FieldOffset(0x10)]
    [Source("7F1FB0 counts it down; 7F1490 and 7F17B0 don't use what they are given while it is above 0")]
    public float ReceiveBlockTimer;

    /// <summary>Time in seconds during which a further body action of the limited kind is not sent.</summary>
    [FieldOffset(0x14)]
    [Source("7F1120 leaves out a body action of the limited kind while it is above 0 and sets it to 1.5 for each of them; other body actions set it to 0; 7F1FB0 counts it down")]
    public float RepeatBlockTimer;

    /// <summary>The character's own actions since they were last collected.</summary>
    [FieldOffset(0x18)]
    [Source("7F1120 adds the main player's own actions while there are players in the session; 7F1ED0 asks whether there are any")]
    public CSActSyncLists NewActs;

    /// <summary>Copy of the character's latest own actions.</summary>
    [FieldOffset(0xB8)]
    [Source("7F1120 copies a list of NewActs here after each change")]
    public CSActSyncLists LatestActs;

    /// <summary>Allocator of the list of part actions from the network.</summary>
    [FieldOffset(0x158)]
    [Source("7F1490 and 7F17B0 give the address to 5BB0E5E, which adds an entry to the list")]
    public nint ReceivedPartActsAllocator;

    /// <summary>First action of whole parts that arrived over the network, 4 bytes each.</summary>
    [FieldOffset(0x160)]
    [Source("7F1490 fills the list; 803AC0 takes the actions for a part from it")]
    public nint ReceivedPartActsBegin;

    /// <summary>End of the list of part actions from the network.</summary>
    [FieldOffset(0x168)]
    [Source("7F1490 sets it back to the start before it fills the list; 7F1CE0 stops there")]
    public nint ReceivedPartActsEnd;

    /// <summary>First attack action of parts that arrived over the network, 4 bytes each.</summary>
    [FieldOffset(0x180)]
    [Source("7F1CE0 removes the entries of a part from the list; 803AC0 takes the actions for a part from it")]
    public nint ReceivedPartAttackActsBegin;

    /// <summary>End of the list of part attack actions from the network.</summary>
    [FieldOffset(0x188)]
    [Source("7F1CE0 stops there and moves it back")]
    public nint ReceivedPartAttackActsEnd;

    /// <summary>The last actions that arrived over the network.</summary>
    [FieldOffset(0x198)]
    [Source("7F1490 and 7F17B0 copy what they were given here; 7F17B0 leaves out what is already in it")]
    public CSActSyncLists LastReceivedActs;

    /// <summary>States of the behaviour graph are kept the same.</summary>
    [FieldOffset(0x238)]
    [Source("constructor 7F0660 fills it from the game property ChrSync.EnableBehaviorState")]
    public bool IsBehaviorStateSynced;

    /// <summary>Variables of the behaviour graph are kept the same.</summary>
    [FieldOffset(0x239)]
    [Source("constructor 7F0660 fills it from the game property ChrSync.EnableBehaviorVariable")]
    public bool IsBehaviorVariableSynced;
}
