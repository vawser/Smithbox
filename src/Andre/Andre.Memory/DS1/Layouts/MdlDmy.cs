using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MdlDmy. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlDmy", Vtable = 0xD715C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x14)]
public unsafe struct MdlDmy
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;
}
