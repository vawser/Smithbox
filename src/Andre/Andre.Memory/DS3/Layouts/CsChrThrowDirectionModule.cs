using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CsChrThrowDirectionModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CsChrThrowDirectionModule", Vtable = 0x289F308)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CsChrThrowDirectionModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x50)]
    public PhysHitModel PhysHitModel;
}
