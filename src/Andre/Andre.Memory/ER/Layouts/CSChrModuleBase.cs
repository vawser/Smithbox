using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrModuleBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrModuleBase", Vtable = 0x2A3AB90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSChrModuleBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character the module belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("returned by 43D2E0, constructor sets it from its argument")]
    public ChrIns* Owner;
}
