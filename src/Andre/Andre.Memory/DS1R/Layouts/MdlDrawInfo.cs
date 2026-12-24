using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::MdlDrawInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::MdlDrawInfo", Vtable = 0x12EB750)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MdlDrawInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
