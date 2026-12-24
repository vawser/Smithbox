using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRouteManager::CSRouteNavigatorInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRouteManager::CSRouteNavigatorInterfaceImpl", Vtable = 0x2BFA6C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSRouteNavigatorInterfaceImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("CSRouteManager constructor")]
    public nint AiThink;
}
