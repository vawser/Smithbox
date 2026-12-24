using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FfxreslistRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FfxreslistRepositoryImp", Vtable = 0x2CA7268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5C)]
public unsafe struct FfxreslistRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
