using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTrophyPlatformImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::CSTrophyPlatformImp", Vtable = 0x2BCB550)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSTrophyPlatformImp
{
    [FieldOffset(0x0)]
    public DLRunnable Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
