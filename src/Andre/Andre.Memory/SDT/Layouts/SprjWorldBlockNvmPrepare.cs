using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjWorldBlockNvmPrepare. Step machine that gets the navigation mesh of one map block ready</summary>
[GameClass("NS_SPRJ::SprjWorldBlockNvmPrepare", Vtable = 0x2B7D740, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct SprjWorldBlockNvmPrepare
{
    [FieldOffset(0x0)]
    public FD4StepBase_SprjWorldBlockNvmPrepare Base;
}
