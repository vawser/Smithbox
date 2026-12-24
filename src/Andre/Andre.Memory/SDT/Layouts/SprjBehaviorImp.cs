using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjBehaviorImp</summary>
[GameClass("NS_SPRJ::SprjBehaviorImp", Vtable = 0x2B808B0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct SprjBehaviorImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSBehCommonScript* BehCommonScript;

    [FieldOffset(0x10)]
    public CSHkBehCharaCreaterThread* HkBehCharaCreaterThread;
}
