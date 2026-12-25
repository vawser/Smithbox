using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTargetSearchSys. Its size isn't known: the struct ends at the last field found. The lists of targets an AI knows of</summary>
[GameClass("CS::CSTargetSearchSys", Vtable = 0x2C04F98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSTargetSearchSys
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for, the same as Owner of the targeting system<br/>
    /// Points to a CS::CSTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 2F9340 stores the argument that 2F3B70 also stores as the Owner of the targeting system")]
    public nint Owner;

    /// <summary>First of 15 lists of known targets; 0 for an empty list</summary>
    [FieldOffset(0x10)]
    [Source("function 2FC040 walks 15 lists from here, following +10 of each entry")]
    public nint TargetLists;
}
