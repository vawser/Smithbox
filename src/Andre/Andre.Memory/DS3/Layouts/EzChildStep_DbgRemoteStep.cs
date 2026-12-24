using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::EzChildStep&lt;NS_SPRJ::DbgRemoteStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::EzChildStep<NS_SPRJ::DbgRemoteStep>", Vtable = 0x29B0810)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_DbgRemoteStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
