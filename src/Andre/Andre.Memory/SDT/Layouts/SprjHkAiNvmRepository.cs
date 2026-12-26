using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkAiNvmRepositoryImp. The loaded navmesh files.</summary>
[GameClass("NS_SPRJ::SprjHkAiNvmRepositoryImp", Vtable = 0x2B6D860, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct SprjHkAiNvmRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Page in the debug menu.</summary>
    [FieldOffset(0x98)]
    [Source("constructor FD1F30 makes the page Navimesh, FD2080 removes it")]
    public nint DebugMenu;
}
