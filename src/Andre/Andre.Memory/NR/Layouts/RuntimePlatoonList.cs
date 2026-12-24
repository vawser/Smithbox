using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3930. It has no vtable, so the game doesn't tell its name. Handles of the platoons made at run time.</summary>
[GameClass("CS::CSWorldAiManagerImp+3930")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct RuntimePlatoonList
{
    /// <summary>Array of 8 byte handles: map ID (-1 for none) and platoon ID.</summary>
    [FieldOffset(0x8)]
    [Source("same use as in ER, function 31A380")]
    public nint HandlesBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint HandlesEnd;
}
