using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBoneMoveModule. Bones moved by code instead of the animation</summary>
[GameClass("CS::CSChrBoneMoveModule", Vtable = 0x2A39858, Size = 0x1F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1F0)]
public unsafe struct CSChrBoneMoveModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Riding module of the same character.</summary>
    [FieldOffset(0x1D0)]
    [Source("constructor")]
    public CSChrRideModule* RideModule;

    /// <summary>One bit for each of the four bone moves that is active.</summary>
    [FieldOffset(0x1D8)]
    [Source("function 4328A0 clears the bit of an entry it stops")]
    public uint ActiveEntryMask;

    /// <summary>Bone move in use, 0 to 3.</summary>
    [FieldOffset(0x1E0)]
    [Source("the constructor and 4328A0 copy two values of that entry")]
    public int CurrentEntryIndex;
}
