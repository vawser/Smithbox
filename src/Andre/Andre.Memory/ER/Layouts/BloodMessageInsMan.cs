using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::BloodMessageInsMan</summary>
[GameClass("CS::BloodMessageInsMan", Vtable = 0x29CDE68, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct BloodMessageInsMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Points to a CS::CSDisplayGhost</summary>
    [FieldOffset(0x28)]
    public nint DisplayGhost;
}
