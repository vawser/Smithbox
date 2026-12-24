using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSDbgMenuStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSDbgMenuStep>", Vtable = 0x2BD6048)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EzChildStep_CSDbgMenuStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
