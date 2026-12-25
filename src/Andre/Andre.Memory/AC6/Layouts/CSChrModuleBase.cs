using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrModuleBase</summary>
[GameClass("CS::CSChrModuleBase", Vtable = 0x3807B50, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSChrModuleBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The character the module belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("returned by 835A20, constructor 8356E0 stores its argument here")]
    public ChrIns* Owner;
}
