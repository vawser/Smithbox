using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetSearchSys. Its size isn't known: the struct ends at the last field found. The lists of targets an AI knows of</summary>
[GameClass("CS::CSTargetSearchSys", Vtable = 0x2A20420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSTargetSearchSys
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// What the targets are searched for, the same as Owner of the targeting system<br/>
    /// Points to a CS::CSTargetingSystemOwner<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("constructor 340B50 stores the argument that 33CF40 also stores as the Owner of the targeting system")]
    public nint Owner;

    /// <summary>First of 14 lists of known targets; 0 for an empty list</summary>
    [FieldOffset(0x10)]
    [Source("functions 342BE0 and 3442C0 walk 14 list heads from here, entries linked at +10")]
    public nint TargetLists;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x88)]
    public ulong Unk_88;
}
