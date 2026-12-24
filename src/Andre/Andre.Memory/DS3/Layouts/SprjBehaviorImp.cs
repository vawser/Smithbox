using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjBehaviorImp</summary>
[GameClass("NS_SPRJ::SprjBehaviorImp", Vtable = 0x29701C0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjBehaviorImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSBehCommonScript* BehCommonScript;
}
