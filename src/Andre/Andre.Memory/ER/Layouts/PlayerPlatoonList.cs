using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldAiManagerImp points to at 0x7A50. It has no vtable, so the game doesn't tell its name. Platoons of the players.</summary>
[GameClass("CS::CSWorldAiManagerImp+7A50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct PlayerPlatoonList
{
    /// <summary>Array of pointers to CSAiPlatoon.</summary>
    [FieldOffset(0x8)]
    [Source("37C3A0 searches it by platoon ID")]
    public nint PlatoonsBegin;

    [FieldOffset(0x10)]
    [Source("end of the same vector")]
    public nint PlatoonsEnd;

    [FieldOffset(0x18)]
    [Source("vector end of storage")]
    public nint PlatoonsCapacityEnd;
}
