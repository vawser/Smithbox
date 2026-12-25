using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EzChildStep&lt;CS::CSDbgIdNameStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EzChildStep<CS::CSDbgIdNameStep>", Vtable = 0x2BD6118)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct EzChildStep_CSDbgIdNameStep
{
    [FieldOffset(0x0)]
    public EzChildStepBase Base;
}
