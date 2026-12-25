using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGoalScript. A goal whose functions are written in Lua.</summary>
[GameClass("CS::CSGoalScript", Vtable = 0x2A1D928, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct CSGoalScript
{
    [FieldOffset(0x0)]
    public CSGoalBase Base;

    /// <summary>The goal whose function names and ID are used.</summary>
    [FieldOffset(0x128)]
    [Source("constructor 324BE0 stores the goal itself")]
    public CSGoalBase* Goal;

    /// <summary>
    /// Bit 0: IsTableGoal. The goal's functions lie in a Lua table instead of having names of their own (324F50 sets it when the script function SetupScriptGoalInfo answers with SetTableGoal; 324C80 then calls ActivateTableGoal)<br/>
    /// Bit 1: HasUpdate. The script has an update function for the goal (324F50 sets it when the function of UpdateName exists; 325110 does nothing without it)<br/>
    /// Bit 2: HasTerminate. The script has a function that ends the goal (324F50 sets it when the function of TerminateName exists)<br/>
    /// Bit 3: HasInterrupt. The script has a function that answers interrupts (324F50 sets it when the function of InterruptName exists; 324E20 calls InterruptTableGoal or that function only when it is set)<br/>
    /// Bit 4: HasInitialize. The Lua table has an initialize function, called when the goal starts, before the activate function (324F50 takes it from the last argument of SetTableGoal, 324C80 tests it before it calls the Lua function InitializeTableGoal)<br/>
    /// </summary>
    [FieldOffset(0x130)]
    public byte Flags_130;
    public readonly bool IsTableGoal => (Flags_130 >> 0 & 1) != 0;
    public readonly bool HasUpdate => (Flags_130 >> 1 & 1) != 0;
    public readonly bool HasTerminate => (Flags_130 >> 2 & 1) != 0;
    public readonly bool HasInterrupt => (Flags_130 >> 3 & 1) != 0;
    public readonly bool HasInitialize => (Flags_130 >> 4 & 1) != 0;

    /// <summary>The bits before it have been filled in.</summary>
    [FieldOffset(0x138)]
    [Source("324C80 calls 324F50 the first time the goal starts, then sets it")]
    public bool IsSetUp;
}
