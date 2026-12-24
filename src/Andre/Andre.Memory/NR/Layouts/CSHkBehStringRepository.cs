using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehStringRepositoryImp. Its size isn't known: the struct ends at the last field found. Global names of behavior events, variables and states</summary>
[GameClass("CS::CSHkBehStringRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSHkBehStringRepository
{
    /// <summary>Table of event names and IDs</summary>
    [FieldOffset(0x0)]
    [Source("inferred: the three tables are released together in D5FD20 and the other two hold variables and states; D7EAB0 registers the names of this one")]
    public nint EventNames;

    /// <summary>Table of variable names and IDs</summary>
    [FieldOffset(0x8)]
    [Source("file read from action:/variableNameId.txt")]
    public nint VariableNames;

    /// <summary>Table of state names and IDs</summary>
    [FieldOffset(0x10)]
    [Source("file read from action:/stateNameId.txt, asked for a character's state IDs")]
    public nint StateNames;
}
