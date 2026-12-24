using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A60. It has no vtable, so the game doesn't tell its name. Handles of the platoons made at run time.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A60", Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct RuntimePlatoonList
{
    /// <summary>Array of 8 byte handles: map ID (-1 for none) and platoon ID.</summary>
    [FieldOffset(0x8)]
    [Source("50B5C0 and 3858B0 walk it")]
    public nint HandlesBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint HandlesEnd;
}
