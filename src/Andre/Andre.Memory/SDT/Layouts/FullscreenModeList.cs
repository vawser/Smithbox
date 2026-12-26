using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::CSWindowImp points to at 0x110. It has no vtable, so the game doesn't tell its name. List of the resolutions offered in fullscreen mode</summary>
[GameClass("NS_SPRJ::CSWindowImp+110")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FullscreenModeList
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First entry; an entry is width and height, two ints</summary>
    [FieldOffset(0x8)]
    [Source("constructor 11B9CF0; freed in 11B31D0")]
    public nint First;

    /// <summary>End of the used entries</summary>
    [FieldOffset(0x10)]
    [Source("constructor 11B9CF0; cleared in 11B31D0")]
    public nint End;

    /// <summary>End of the memory made for entries</summary>
    [FieldOffset(0x18)]
    [Source("constructor 11B9CF0; third pointer of the vector, cleared with the others")]
    public nint Capacity;
}
