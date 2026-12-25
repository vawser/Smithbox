using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrOsReinforceModule. OS tuning of the player</summary>
[GameClass("CS::CSChrOsReinforceModule", Vtable = 0x38167D0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrOsReinforceModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>The player's OS tuning levels.</summary>
    [FieldOffset(0x10)]
    [Source("B6FE50 hands the pointer at 1368 of the player's PlayerGameData to the constructor 888FD0, which stores it; 889600 asks it for the level of a kind of tuning with 48AA10")]
    public OsTuning* OsTuningData;
}
