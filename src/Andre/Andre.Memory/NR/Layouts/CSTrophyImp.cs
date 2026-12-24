using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSTrophyImp</summary>
[GameClass("CS::CSTrophyImp", Vtable = 0x2CDA0C8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSTrophyPlatformImp* TrophyPlatformImp;

    [FieldOffset(0x10)]
    public ulong Unk_10;
}
