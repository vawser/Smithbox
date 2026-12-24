using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FfxreslistRepositoryImp</summary>
[GameClass("CS::FfxreslistRepositoryImp", Vtable = 0x2BA9488, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct FfxreslistRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;
}
