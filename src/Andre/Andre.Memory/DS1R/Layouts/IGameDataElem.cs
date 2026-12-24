using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::IGameDataElem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::IGameDataElem", Vtable = 0x13DA108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct IGameDataElem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
