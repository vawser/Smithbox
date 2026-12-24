using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgMenuLabelNode</summary>
[GameClass("NS_FRPG::DbgMenuLabelNode", Vtable = 0xD97804, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct DbgMenuLabelNode
{
    [FieldOffset(0x0)]
    public DbgMenuItemNode Base;

    [FieldOffset(0x3C)]
    public uint Unk_3C;
}
