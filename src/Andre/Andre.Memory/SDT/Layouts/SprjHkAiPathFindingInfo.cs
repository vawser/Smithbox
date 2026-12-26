using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiPathFindingInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjHkAiPathFindingInfo", Vtable = 0x2B6E5E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct SprjHkAiPathFindingInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 5BD470.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>
    /// Input of the Havok path search<br/>
    /// Points to a hkaiPathfindingUtil::FindPathInput<br/>
    /// </summary>
    [FieldOffset(0x40)]
    [Source("FD46A0 creates and fills it")]
    public nint Input;

    /// <summary>Work memory for the open nodes of the search</summary>
    [FieldOffset(0x58)]
    [Source("FD46A0 allocates 131072 bytes and gives the same size to the path search as the open set's")]
    public nint OpenSetBuffer;

    /// <summary>Work memory for the state of the search</summary>
    [FieldOffset(0x60)]
    [Source("FD46A0 allocates 590336 bytes and gives the same size to the path search as the search state's")]
    public nint SearchStateBuffer;
}
