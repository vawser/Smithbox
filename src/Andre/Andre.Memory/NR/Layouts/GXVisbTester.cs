using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSG::GXVisbTester. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXVisbTester")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA9)]
public unsafe struct GXVisbTester
{
    /// <summary>The system that made the tester.</summary>
    [FieldOffset(0x98)]
    [Source("1BD4390 passes it on as the test system")]
    public GXVisbTestSystem* VisibilityTestSystem;

    [FieldOffset(0xA8)]
    [Source("update 53BE1A4 resets the results when it is 0 and leaves at 1BD5525")]
    public bool IsEnabled;
}
