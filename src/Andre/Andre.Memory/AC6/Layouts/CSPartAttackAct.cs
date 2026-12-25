using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrPartsActModule points to at 0x1330. It has no vtable, so the game doesn't tell its name. Action of a part for one attack state</summary>
[GameClass("CS::CSChrPartsActModule+1330", Size = 0x12B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x12B0)]
public unsafe struct CSPartAttackAct
{
    /// <summary>Number of the action asked for; below 0 is none.</summary>
    [FieldOffset(0x4)]
    [Source("814570 runs the action with this number when it isn't below 0")]
    public int RequestedActId;

    /// <summary>Number of the part this action belongs to.</summary>
    [FieldOffset(0x15C)]
    [Source("814080 stores its argument, which 803350 takes from PartsSlotIndex of the module")]
    public int PartsSlotIndex;
}
