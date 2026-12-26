using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjHkbScriptRepositoryImp</summary>
[GameClass("NS_SPRJ::SprjHkbScriptRepositoryImp", Vtable = 0x2B76B38, Size = 0x98)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct SprjHkbScriptRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Page of the debug menu that lists the scripts</summary>
    [FieldOffset(0x90)]
    [Source("100F2C0 makes the page \"HkbScript\"; 10100C0 adds each script to it")]
    public nint DebugMenu;
}
