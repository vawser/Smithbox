using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::OnavRepositoryImp. Holds the loaded .onav files</summary>
[GameClass("NS_SPRJ::OnavRepositoryImp", Vtable = 0x2B969C8, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct OnavRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Debug menu of the repository.</summary>
    [FieldOffset(0x90)]
    [Source("constructor 10B00A0 makes it, 10B0650 removes it")]
    public nint DebugMenu;
}
