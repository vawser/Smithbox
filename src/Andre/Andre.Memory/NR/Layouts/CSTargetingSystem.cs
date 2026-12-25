using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetingSystem. Finds and remembers the targets of one AI, and how alert it is.</summary>
[GameClass("CS::CSTargetingSystem", Vtable = 0x2C04D30, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct CSTargetingSystem
{
    [FieldOffset(0x0)]
    public CSTargetingSystemBase Base;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (xor CS::CSTargetingSystem+380); bits 1000h tested; bits 10000h tested.</summary>
    [FieldOffset(0x380)]
    public uint Unk_380;

    /// <summary>0 none, 1 remembers a target, 2 aware, 3 search, 4 second search, 5 caution, 6 looks for a hidden target, 7 battle.</summary>
    [FieldOffset(0x38C)]
    [Source("2F1A80 stores it through 2FE4A0; the state names are in a table at 3989970 that the debug text uses")]
    public int TargetState;

    /// <summary>The state before the last change, same values as TargetState.</summary>
    [FieldOffset(0x390)]
    [Source("2FE4A0 copies TargetState here before it stores a new one")]
    public int PreviousTargetState;

    /// <summary>Handle of the battle target one update earlier, -1 for none.</summary>
    [FieldOffset(0x3A0)]
    [Source("2F1A80 moves BattleTargetHandle here each update")]
    public long PreviousBattleTargetHandle;

    /// <summary>Handle of the character the AI fights, -1 while it is not in battle.</summary>
    [FieldOffset(0x3A8)]
    [Source("2F1A80 stores the handle of the target while the state is 7, else -1")]
    public long BattleTargetHandle;

    /// <summary>Seconds the character has been on a ladder.</summary>
    [FieldOffset(0x530)]
    [Source("2F1A80 counts it up to 30 while the owner's virtual B8 says the character is on a ladder, else sets 0")]
    public float LadderTime;

    /// <summary>Seconds the target has been on a ladder near the character's height.</summary>
    [FieldOffset(0x534)]
    [Source("2F1A80 counts it up to 30 while the target's ladder state (271330) is set and it is less than 5 metres higher or lower, else sets 0")]
    public float TargetLadderTime;
}
