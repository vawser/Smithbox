using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase>", Vtable = 0x29FAE58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_ModuleNaviMeshGenerateTestStep_FD4TaskBase
{
    [FieldOffset(0x0)] public FD4StepTemplateInterface_FD4TaskBase Base;
    [FieldOffset(0xA8)] public byte Unk_A8;
    [FieldOffset(0xAC)] public uint Unk_AC;
}
