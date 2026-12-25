using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrModelParamModifierModule. Changes material values of the model</summary>
[GameClass("CS::CSChrModelParamModifierModule", Vtable = 0x38078D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSChrModelParamModifierModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the list of changes.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 8340C0 sets the list up with 1343330")]
    public nint ModifiersAllocator;

    /// <summary>First of the changes to material values, E0 bytes each.</summary>
    [FieldOffset(0x18)]
    [Source("1343910 multiplies a number with E0 and adds it")]
    public nint ModifiersBegin;

    /// <summary>End of the list of changes.</summary>
    [FieldOffset(0x20)]
    [Source("1343820 divides the distance to ModifiersBegin by E0 for the number of changes")]
    public nint ModifiersEnd;

    /// <summary>End of the memory of the list of changes.</summary>
    [FieldOffset(0x28)]
    [Source("inferred: 1343330 clears it as the last pointer of the list")]
    public nint ModifiersCapacity;
}
