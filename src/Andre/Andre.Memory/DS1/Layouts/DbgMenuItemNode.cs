using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgMenuItemNode</summary>
[GameClass("NS_FRPG::DbgMenuItemNode", Vtable = 0xD972CC, Size = 0x34)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x34)]
public unsafe struct DbgMenuItemNode
{
    [FieldOffset(0x0)]
    public DbgMenuNode Base;
}
