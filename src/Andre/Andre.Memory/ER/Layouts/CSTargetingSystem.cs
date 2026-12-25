using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetingSystem. Finds and remembers the targets of one AI, and how alert it is.</summary>
[GameClass("CS::CSTargetingSystem", Vtable = 0x2A1FAE8, Size = 0x480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x480)]
public unsafe struct CSTargetingSystem
{
    [FieldOffset(0x0)]
    public CSTargetingSystemBase Base;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x210)]
    public nint TargetAccessorBase;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x270)]
    public nint TargetAccessorBase_270;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x280)]
    public nint TargetAccessorBase_280;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x2C0)]
    public nint TargetAccessorBase_2C0;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (xor CS::CSTargetingSystem+300); bits 1000h tested; bits 10000h tested.</summary>
    [FieldOffset(0x300)]
    public uint Unk_300;

    /// <summary>0 none, 1 remembers a target, 3 low search, 4 high search, 5 caution, 6 battle.</summary>
    [FieldOffset(0x30C)]
    [Source("AI Lua GetCurrTargetState returns it; IsMemoryState, IsSearchLowState, IsSearchHighState, IsCautionState and IsBattleState test it for 1, 3, 4, 5 and 6")]
    public int TargetState;

    /// <summary>TargetState at the update before, with the same values.</summary>
    [FieldOffset(0x310)]
    [Source("AI Lua GetPrevTargetState returns it; 344CD0 copies TargetState here at each update")]
    public int PreviousTargetState;

    /// <summary>Handle of the battle target one update earlier, -1 for none.</summary>
    [FieldOffset(0x320)]
    [Source("33BC70 moves BattleTargetHandle here each update")]
    public long PreviousBattleTargetHandle;

    /// <summary>Handle of the character the AI fights, -1 for none.</summary>
    [FieldOffset(0x328)]
    [Source("33BC70 stores the handle of the target while TargetState is 6, else -1")]
    public long BattleTargetHandle;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x380)]
    public nint TargetAccessorBase_380;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x3E0)]
    public nint TargetAccessorBase_3E0;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x3F0)]
    public nint TargetAccessorBase_3F0;

    /// <summary>vtable of an embedded CS::CSTargetAccessorBase, whose own fields aren't traced</summary>
    [FieldOffset(0x430)]
    public nint TargetAccessorBase_430;

    /// <summary>Seconds the character has been on a ladder.</summary>
    [FieldOffset(0x470)]
    [Source("33C320 counts it up to 30 while 4525D0 says the AI's character is on a ladder, else sets 0")]
    public float LadderTime;

    /// <summary>Seconds the target has been on a ladder near the character's height.</summary>
    [FieldOffset(0x474)]
    [Source("33C320 counts it up to 30 while the LadderState of the target (2C1CE0) is set and it is less than 5 metres higher or lower, else sets 0")]
    public float TargetLadderTime;
}
