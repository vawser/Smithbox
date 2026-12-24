using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSTargetSearchSys. Its size isn't known: the struct ends at the last field found. The lists of targets an AI knows of</summary>
[GameClass("CS::CSTargetSearchSys", Vtable = 0x2A20420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSTargetSearchSys
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 14 lists of known targets; 0 for an empty list</summary>
    [FieldOffset(0x10)]
    [Source("functions 342BE0 and 3442C0 walk 14 list heads from here, entries linked at +10")]
    public nint TargetLists;

    [FieldOffset(0x88)]
    public ulong Unk_88;
}
