using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrNecroBuddyModule. Gives the Revenant access to the family spirits.</summary>
[GameClass("CS::CSChrNecroBuddyModule", Vtable = 0x2C13618, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrNecroBuddyModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Family spirits of this player.</summary>
    [FieldOffset(0x10)]
    [Source("460C40 stores the control that 38A6B0 of the manager returns")]
    public NecroBuddyControl* Control;
}
