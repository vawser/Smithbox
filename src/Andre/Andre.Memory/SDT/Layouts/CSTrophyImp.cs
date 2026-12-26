using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSTrophyImp. Gives trophies (Steam achievements) to the player.</summary>
[GameClass("NS_SPRJ::CSTrophyImp", Vtable = 0x2BCB300, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSTrophyImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Part that talks to Steam.</summary>
    [FieldOffset(0x8)]
    [Source("constructor creates it")]
    public CSTrophyPlatformImp_forSteam* PlatformImp;

    /// <summary>Debug menu page of the trophies.</summary>
    [FieldOffset(0x10)]
    [Source("page \"TROPHY\" of the debug menu")]
    public nint DebugMenu;

    /// <summary>Test switch of the debug menu that has no effect: nothing reads it.</summary>
    [FieldOffset(0x18)]
    [Source("debug menu entry of the same name in 119BBB0; nothing else touches it")]
    public bool DebugDisableIsReadyFlag;
}
