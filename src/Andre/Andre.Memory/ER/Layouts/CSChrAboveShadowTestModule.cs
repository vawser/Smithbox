using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrAboveShadowTestModule. Tests on the GPU whether something above shadows the character</summary>
[GameClass("CS::CSChrAboveShadowTestModule", Vtable = 0x2A34268, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrAboveShadowTestModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: set to the result of 1A162F0; compared with 0; passed as rdx to 5B08F16.</summary>
    [FieldOffset(0x10)]
    public nint Unk_10;

    /// <summary>Position the shadow test is made for.</summary>
    [FieldOffset(0x30)]
    [Source("update 405B30 stores the character's position here before it hands the block to the test")]
    public Vector4 TestPosition;

    /// <summary>Size of the tested area in metres.</summary>
    [FieldOffset(0x40)]
    [Source("update 405B30 copies TestRadius into it")]
    public float TestSizeX;

    /// <summary>Size of the tested area in metres, second value.</summary>
    [FieldOffset(0x44)]
    [Source("update 405B30 copies TestRadius into it")]
    public float TestSizeY;

    /// <summary>Size in metres used for each test.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 405410 sets 1; update 405B30 copies it into both sizes")]
    public float TestRadius;

    /// <summary>Result of the shadow test; 0.1 and more counts as a hit.</summary>
    [FieldOffset(0x54)]
    [Source("update 405690 stores the test's answer; 405670 compares it with 0.1")]
    public float TestResult;

    /// <summary>Fixed TestResult; -1 is none.</summary>
    [FieldOffset(0x58)]
    [Source("update 405690 uses it unless it is negative")]
    public float TestResultOverride;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x5C)]
    public byte Unk_5C;
}
