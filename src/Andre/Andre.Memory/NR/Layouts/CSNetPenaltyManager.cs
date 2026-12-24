using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNetPenaltyManager. Counts and forgives the network penalty points kept in GameDataMan</summary>
[GameClass("CS::CSNetPenaltyManager", Vtable = 0x2BDA7F8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSNetPenaltyManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Play is running: the step that runs the loaded world exists.</summary>
    [FieldOffset(0x9)]
    [Source("the constructor of MoveMapStep C2FC30 sets it, its destructor C31100 clears it")]
    public bool IsInGame;
}
