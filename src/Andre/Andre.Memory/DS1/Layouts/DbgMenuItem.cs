using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgMenuItem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::DbgMenuItem", Vtable = 0xD97930)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DbgMenuItem
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
