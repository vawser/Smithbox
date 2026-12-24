using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrSwordArtsModule. FP cost and display state of the weapon skill</summary>
[GameClass("CS::CSChrSwordArtsModule", Vtable = 0x2A40218, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrSwordArtsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>FP the current skill will spend.</summary>
    [FieldOffset(0x10)]
    [Source("function 480150 works out the cost, 47FC80 spends it on the time act event")]
    public int ReservedArtsPoint;

    /// <summary>How the HUD shows the skill's FP cost.</summary>
    [FieldOffset(0x18)]
    [Source("behaviour script act 2017 SetArtsPointFEDisplayState")]
    public int ArtsPointDisplayState;
}
