using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrAiModule. AI state other modules ask about</summary>
[GameClass("CS::CSChrAiModule", Vtable = 0x3805408, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSChrAiModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: set to the result of 89D400; compared with the result of 89D400; set to 0.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x11)]
    public byte Unk_11;

    /// <summary>The list of area teams of the AI has changed.</summary>
    [FieldOffset(0x12)]
    [Source("inferred: 823CA0 sets it when the number of area teams of CSAiAreaTeamManager differs from AreaTeamCount")]
    public bool HasAreaTeamCountChanged;

    /// <summary>Not named yet. Seen: is an index into a table; compared with -1; compared with 0.</summary>
    [FieldOffset(0x28)]
    public uint Unk_28;

    /// <summary>Number of area teams at the last check.</summary>
    [FieldOffset(0x2C)]
    [Source("823CA0 compares it with the count of CSAiAreaTeamManager and stores the new one")]
    public int AreaTeamCount;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (addss CS::CSChrAiModule+30); address passed as rcx to 5891A0.</summary>
    [FieldOffset(0x30)]
    public Vector4 Unk_30;
}
