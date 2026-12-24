using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBirdMoveModule. Moves a character along a bird route.</summary>
[GameClass("CS::CSChrBirdMoveModule", Vtable = 0x2C10740, Size = 0x270)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x270)]
public unsafe struct CSChrBirdMoveModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>ID of the route the character follows.</summary>
    [FieldOffset(0x10)]
    [Source("B86AE0 looks the route up with it in CSBirdMovePointManImpl")]
    public int RouteId;

    /// <summary>Number of the point of the route the character is at.</summary>
    [FieldOffset(0x14)]
    [Source("41C550 takes the position of this point of the route while it is not the last one")]
    public int RoutePointIndex;
}
