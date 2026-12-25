using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSWindowImp points to at 0x148. It has no vtable, so the game doesn't tell its name. List of the resolutions offered in fullscreen mode</summary>
[GameClass("CS::CSWindowImp+148")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FullscreenModeList
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>First entry; an entry is width, height, refresh rate numerator and denominator, four ints</summary>
    [FieldOffset(0x8)]
    [Source("177DEC0 fills the list with entries of 16 bytes (177E16F) and goes through it from here to End; 1778290 frees it")]
    public nint First;

    /// <summary>End of the used entries</summary>
    [FieldOffset(0x10)]
    [Source("177DEC0 raises it by 16 for each entry it adds and stops there when it goes through the list")]
    public nint End;

    /// <summary>End of the memory made for entries</summary>
    [FieldOffset(0x18)]
    [Source("third pointer of the vector, cleared with the others")]
    public nint Capacity;
}
