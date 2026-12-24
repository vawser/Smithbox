using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSFD4LocationBodyScaleModifier</summary>
[GameClass("CS::CSFD4LocationBodyScaleModifier", Vtable = 0x2B713B8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct CSFD4LocationBodyScaleModifier
{
    [FieldOffset(0x0)]
    public CSFD4LocationModifier Base;

    [FieldOffset(0x80)]
    public ulong Unk_80;
}
