using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::DbgRemoteStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::DbgRemoteStep>", Vtable = 0x2BD60E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EzChildStep_DbgRemoteStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
