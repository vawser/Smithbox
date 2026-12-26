using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FD4::FD4FilePathBase&lt;FD4::tag_FD4_FILEPATH_BASE_DLSTRING&gt;. File path</summary>
[GameClass("FD4::FD4FilePathBase<FD4::tag_FD4_FILEPATH_BASE_DLSTRING>", Vtable = 0x2999740, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct FD4FilePathBase_tag_FD4_FILEPATH_BASE_DLSTRING
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the path</summary>
    [FieldOffset(0x8)]
    [Source("4E7410 constructs it empty, 4E7470 frees it")]
    public nint PathAllocator;

    /// <summary>The path, if PathCapacity is 7; else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x10)]
    [Source("4E7410 constructs it empty, 4E7470 frees it")]
    public fixed byte PathCharacters[16];

    /// <summary>Number of letters in the path</summary>
    [FieldOffset(0x20)]
    [Source("4E7410 constructs it empty, 4E7470 frees it")]
    public ulong PathLength;

    /// <summary>Most letters the buffer of the path can hold; 7 while it is kept inside</summary>
    [FieldOffset(0x28)]
    [Source("4E7410 constructs it empty, 4E7470 frees it")]
    public ulong PathCapacity;
}
