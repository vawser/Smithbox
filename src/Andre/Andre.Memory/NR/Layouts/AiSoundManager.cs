using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3518. It has no vtable, so the game doesn't tell its name. The sounds that AIs can hear.</summary>
[GameClass("CS::CSWorldAiManagerImp+3518")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct AiSoundManager
{
    [FieldOffset(0x0)]
    [Source("vector allocator, 302F10 frees with it")]
    public nint SoundsAllocator;

    /// <summary>Array of sounds of 0x90 bytes each.</summary>
    [FieldOffset(0x8)]
    [Source("302F60 adds sounds of AiSoundParam")]
    public nint SoundsBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint SoundsEnd;

    [FieldOffset(0x18)]
    [Source("vector end of storage")]
    public nint SoundsCapacityEnd;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLNonCopyable;
}
