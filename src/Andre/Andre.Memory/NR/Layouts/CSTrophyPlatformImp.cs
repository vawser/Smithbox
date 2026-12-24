using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTrophyPlatformImp</summary>
[GameClass("CS::CSTrophyPlatformImp", Vtable = 0x2CDA1A8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
