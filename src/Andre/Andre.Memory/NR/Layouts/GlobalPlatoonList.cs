using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x3928. It has no vtable, so the game doesn't tell its name. Platoons that belong to no map and to no player.</summary>
[GameClass("CS::CSWorldAiManagerImp+3928")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct GlobalPlatoonList
{
    /// <summary>Array of pointers to CSAiPlatoon.</summary>
    [FieldOffset(0x8)]
    [Source("319150 searches it by platoon ID, called by 332530 with the list that 332660 picks")]
    public nint PlatoonsBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint PlatoonsEnd;
}
