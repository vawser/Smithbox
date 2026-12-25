using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkAiPathFindingInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPathFindingInfo", Vtable = 0x2C99AF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSHkAiPathFindingInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Input of the Havok path search<br/>
    /// Points to a hkaiPathfindingUtil::FindPathInput<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("D34BA0 creates it (14EB840), D34A20 frees it")]
    public nint Input;

    /// <summary>Work memory for the open nodes of the search</summary>
    [FieldOffset(0x50)]
    [Source("inferred: D34BA0 makes a buffer of the size of ER's buffer of the open set; D34A20 frees it")]
    public nint OpenSetBuffer;

    /// <summary>Work memory for the state of the search</summary>
    [FieldOffset(0x58)]
    [Source("inferred: D34BA0 makes a buffer of the size of ER's buffer of the search state; D34A20 frees it")]
    public nint SearchStateBuffer;
}
