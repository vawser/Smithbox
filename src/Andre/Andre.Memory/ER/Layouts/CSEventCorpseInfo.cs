using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventCorpseInfo</summary>
[GameClass("CS::CSEventCorpseInfo", Vtable = 0x2A76B18, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSEventCorpseInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public nint Unk_8;
}
