using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MdlMat. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlMat", Vtable = 0xD715A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct MdlMat
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
