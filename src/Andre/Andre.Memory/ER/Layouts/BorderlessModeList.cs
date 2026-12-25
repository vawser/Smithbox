using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWindowImp points to at 0x150. It has no vtable, so the game doesn't tell its name. List of the resolutions offered in borderless mode</summary>
[GameClass("CS::CSWindowImp+150")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct BorderlessModeList
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First entry; an entry is width, height, refresh rate numerator and denominator, four ints</summary>
    [FieldOffset(0x8)]
    [Source("start of the 16 byte entries (E9B270, E9B310)")]
    public nint First;

    /// <summary>End of the used entries</summary>
    [FieldOffset(0x10)]
    [Source("entry count is End minus First over 16 (E9B270)")]
    public nint End;

    /// <summary>End of the memory made for entries</summary>
    [FieldOffset(0x18)]
    [Source("third pointer of the vector, cleared with the others")]
    public nint Capacity;
}
