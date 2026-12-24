using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgMenuNode. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::DbgMenuNode", Vtable = 0xD9730C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DbgMenuNode
{
    [FieldOffset(0x0)]
    public DbgMenuItem Base;
}
