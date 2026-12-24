using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSDisplayGhost,FD4::FD4StepBaseInterface&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSDisplayGhost,FD4::FD4StepBaseInterface>", Vtable = 0x2C193D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct FD4StepTemplateBase_CSDisplayGhost_FD4StepBaseInterface
{
    [FieldOffset(0x0)] public FD4StepTemplateInterface_FD4StepBaseInterface Base;
}
