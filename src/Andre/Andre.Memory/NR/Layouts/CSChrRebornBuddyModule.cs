using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrRebornBuddyModule. Gives a player access to the enemies raised from the dead.</summary>
[GameClass("CS::CSChrRebornBuddyModule", Vtable = 0x2C13D58, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrRebornBuddyModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Raised enemies of this player.</summary>
    [FieldOffset(0x10)]
    [Source("47F9B0 stores the control that 3937F0 of the manager returns")]
    public RebornBuddyControl* Control;
}
