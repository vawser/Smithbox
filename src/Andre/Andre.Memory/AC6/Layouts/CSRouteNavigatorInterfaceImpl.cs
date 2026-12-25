using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSRouteManager::CSRouteNavigatorInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRouteManager::CSRouteNavigatorInterfaceImpl", Vtable = 0x3789658)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSRouteNavigatorInterfaceImpl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("CSRouteManager constructor 5797E0")]
    public CSAiThink* AiThink;
}
