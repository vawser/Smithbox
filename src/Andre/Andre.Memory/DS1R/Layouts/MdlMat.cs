using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MdlMat. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlMat", Vtable = 0x12EB710)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct MdlMat
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
