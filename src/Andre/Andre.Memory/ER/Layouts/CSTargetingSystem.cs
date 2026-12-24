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

    [FieldOffset(0x328)]
    public ulong Unk_328;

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

    [FieldOffset(0x470)]
    public float Unk_470;

    [FieldOffset(0x474)]
    public float Unk_474;
}
