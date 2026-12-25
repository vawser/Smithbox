using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkAiPathFindingInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkAiPathFindingInfo", Vtable = 0x2B89E40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSHkAiPathFindingInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 29CC20.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>
    /// Input of the Havok path search<br/>
    /// Points to a hkaiPathfindingUtil::FindPathInput<br/>
    /// </summary>
    [FieldOffset(0x38)]
    [Source("BF50A0 creates and fills it")]
    public nint Input;

    /// <summary>Work memory for the open nodes of the search</summary>
    [FieldOffset(0x50)]
    [Source("inferred: 131072 bytes, the size given as open set size in the path search input")]
    public nint OpenSetBuffer;

    /// <summary>Work memory for the state of the search</summary>
    [FieldOffset(0x58)]
    [Source("inferred: 590336 bytes, the size given as search state size in the path search input")]
    public nint SearchStateBuffer;
}
