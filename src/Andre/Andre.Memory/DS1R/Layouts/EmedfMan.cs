using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::EmedfMan</summary>
[GameClass("NS_FRPG::EmedfMan", Vtable = 0x13F9F18, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct EmedfMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;
}
