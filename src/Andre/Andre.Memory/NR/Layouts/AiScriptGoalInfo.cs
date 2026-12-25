using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AiScriptGoalInfo. Its size isn't known: the struct ends at the last field found. Answer of the AI scripts to the question which functions a goal has.</summary>
[GameClass("CS::AiScriptGoalInfo", Vtable = 0x2C027B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD)]
public unsafe struct AiScriptGoalInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("the Lua method SetTableGoal, 2D2EA0, sets it")]
    public bool IsTableGoal;

    [FieldOffset(0x9)]
    [Source("first argument of SetTableGoal, 2D2EA0; 2DA9B0 copies it to CSGoalScript.HasUpdate")]
    public bool HasUpdate;

    [FieldOffset(0xA)]
    [Source("second argument of SetTableGoal, 2D2EA0; 2DA9B0 copies it to CSGoalScript.HasTerminate")]
    public bool HasTerminate;

    [FieldOffset(0xB)]
    [Source("third argument of SetTableGoal, 2D2EA0; 2DA9B0 copies it to CSGoalScript.HasInterrupt")]
    public bool HasInterrupt;

    /// <summary>The Lua table has an initialize function, called when the goal starts, before the activate function.</summary>
    [FieldOffset(0xC)]
    [Source("fourth argument of SetTableGoal, 2D2EA0; 2DA9B0 copies it to CSGoalScript.HasInitialize")]
    public bool HasInitialize;
}
