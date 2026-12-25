using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrActSyncModule points to at 0x18. It has no vtable, so the game doesn't tell its name. Lists of actions for the online session</summary>
[GameClass("CS::CSChrActSyncModule+18", Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSActSyncLists
{
    /// <summary>First action of the whole body, 8 bytes each: number and a decimal value.</summary>
    [FieldOffset(0x8)]
    [Source("7F1120 stores an action of the whole body there")]
    public nint BodyActsBegin;

    /// <summary>End of the list of body actions.</summary>
    [FieldOffset(0x10)]
    [Source("7F1120 and 7F1ED0 compare it with BodyActsBegin")]
    public nint BodyActsEnd;

    /// <summary>First action of a behaviour slot, 4 bytes each: number and slot.</summary>
    [FieldOffset(0x28)]
    [Source("7F1120 replaces the entry of the same behaviour slot, or adds one")]
    public nint SlotActsBegin;

    /// <summary>End of the list of slot actions.</summary>
    [FieldOffset(0x30)]
    [Source("7F1120 stops there")]
    public nint SlotActsEnd;

    /// <summary>First action of a whole part, 4 bytes each: number and part.</summary>
    [FieldOffset(0x48)]
    [Source("7F1120 replaces the entry of the same part, or adds one; 815C70 sends the actions")]
    public nint PartActsBegin;

    /// <summary>End of the list of part actions.</summary>
    [FieldOffset(0x50)]
    [Source("7F1120 stops there")]
    public nint PartActsEnd;

    /// <summary>First attack action of a part, 4 bytes each: number, part and attack state.</summary>
    [FieldOffset(0x68)]
    [Source("7F1120 replaces the entry of the same part and attack state, or adds one; 814570 sends the actions")]
    public nint PartAttackActsBegin;

    /// <summary>End of the list of part attack actions.</summary>
    [FieldOffset(0x70)]
    [Source("7F1120 stops there")]
    public nint PartAttackActsEnd;
}
