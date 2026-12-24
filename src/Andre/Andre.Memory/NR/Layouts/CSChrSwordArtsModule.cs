using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrSwordArtsModule</summary>
[GameClass("CS::CSChrSwordArtsModule", Vtable = 0x2C14710, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSChrSwordArtsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>FP the current skill will spend.</summary>
    [FieldOffset(0x10)]
    [Source("behaviour script act 2016 works out the cost (48FA90); time act event 330 spends it (48F5C0)")]
    public int ReservedArtsPoint;

    /// <summary>The character hasn't enough FP for the skill.</summary>
    [FieldOffset(0x14)]
    [Source("48FA90 sets it when half the cost is more than the FP left or no FP is left; 48F5C0 then spends nothing")]
    public bool IsFpShort;
}
