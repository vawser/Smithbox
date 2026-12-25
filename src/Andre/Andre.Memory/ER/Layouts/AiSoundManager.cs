using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7628. It has no vtable, so the game doesn't tell its name. The sounds that AIs can hear.</summary>
[GameClass("CS::CSWorldAiManagerImp+7628", Size = 0x158)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x158)]
public unsafe struct AiSoundManager
{
    [FieldOffset(0x0)]
    [Source("vector allocator, 34A0C0 frees and 34A790 takes memory with it")]
    public nint SoundsAllocator;

    /// <summary>Array of sounds of 0x90 bytes each.</summary>
    [FieldOffset(0x8)]
    [Source("34A1B0 adds sounds of AiSoundParam")]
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
