using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSNetPenaltyManager. What is left of the penalty for leaving sessions early</summary>
[GameClass("NS_SPRJ::CSNetPenaltyManager", Vtable = 0x29B5068, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSNetPenaltyManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The game is moving to another map.</summary>
    [FieldOffset(0x9)]
    [Source("MoveMapStep sets it when created (A6F060) and clears it when destroyed (A6F8A0)")]
    public bool IsMapMoving;
}
