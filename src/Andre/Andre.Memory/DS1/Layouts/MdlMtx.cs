using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::MdlMtx. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlMtx", Vtable = 0xD711A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MdlMtx
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;

    [FieldOffset(0xC)]
    public uint Unk_C;
}
