using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHeroData</summary>
[GameClass("CS::CSHeroData", Vtable = 0x2BE41F8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSHeroData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
