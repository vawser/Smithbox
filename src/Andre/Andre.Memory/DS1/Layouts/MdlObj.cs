using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MdlObj. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlObj", Vtable = 0xD715B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MdlObj
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
