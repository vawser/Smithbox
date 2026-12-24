using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrThrowCounterModule. Counters an enemy's grab</summary>
[GameClass("CS::CSChrThrowCounterModule", Vtable = 0x2C147E0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrThrowCounterModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>What the counter did: 0 none, 1 and 2 the two kinds of success, each with its own animation in ThrowCounterParam.</summary>
    [FieldOffset(0x10)]
    [Source("env 378 IsThrowCounterSuccess is true when it isn't 0; 48FF40 sets 1, 48FF50 sets 2")]
    public int CounterState;

    /// <summary>ThrowCounterParam row of the counter; -1 is none.</summary>
    [FieldOffset(0x14)]
    [Source("env 379 looks ThrowCounterParam up with it (48FEA0)")]
    public int ThrowCounterParamId;
}
