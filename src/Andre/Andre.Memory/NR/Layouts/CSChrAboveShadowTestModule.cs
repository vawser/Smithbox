using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAboveShadowTestModule. Tests on the GPU whether something above shadows the character</summary>
[GameClass("CS::CSChrAboveShadowTestModule", Vtable = 0x2C0C600, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrAboveShadowTestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x50)]
    public float Unk_50;

    /// <summary>Result of the shadow test; 0.1 and more counts as a hit.</summary>
    [FieldOffset(0x54)]
    [Source("update 3E6C20 stores the test's answer; 3E6C00 compares it with 0.1")]
    public float TestResult;

    /// <summary>Fixed TestResult; -1 is none.</summary>
    [FieldOffset(0x58)]
    [Source("update 3E6C20 uses it unless it is negative")]
    public float TestResultOverride;

    [FieldOffset(0x5C)]
    public byte Unk_5C;
}
