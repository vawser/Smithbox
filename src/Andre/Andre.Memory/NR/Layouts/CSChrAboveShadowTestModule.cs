using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAboveShadowTestModule. Tests on the GPU whether something above shadows the character</summary>
[GameClass("CS::CSChrAboveShadowTestModule", Vtable = 0x2C0C600, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrAboveShadowTestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: set to the result of 1BB7D10; compared with 0; passed as rcx to 1BB66A0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Position the shadow test is made for.</summary>
    [FieldOffset(0x30)]
    [Source("update 3E6F80 stores the character's position here before it hands the block to the test")]
    public Vector4 TestPosition;

    /// <summary>Size of the tested area in metres.</summary>
    [FieldOffset(0x40)]
    [Source("update 3E6F80 copies TestRadius into it")]
    public float TestSizeX;

    /// <summary>Size of the tested area in metres, second value.</summary>
    [FieldOffset(0x44)]
    [Source("update 3E6F80 copies TestRadius into it")]
    public float TestSizeY;

    /// <summary>Size in metres used for each test.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 3E69F0 sets 1; update 3E6F80 copies it into both sizes")]
    public float TestRadius;

    /// <summary>Result of the shadow test; 0.1 and more counts as a hit.</summary>
    [FieldOffset(0x54)]
    [Source("update 3E6C20 stores the test's answer; 3E6C00 compares it with 0.1")]
    public float TestResult;

    /// <summary>Fixed TestResult; -1 is none.</summary>
    [FieldOffset(0x58)]
    [Source("update 3E6C20 uses it unless it is negative")]
    public float TestResultOverride;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5C)]
    public byte Unk_5C;
}
