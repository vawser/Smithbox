using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ModuleNaviMeshGenerateTestStep</summary>
[GameClass("CS::ModuleNaviMeshGenerateTestStep", Vtable = 0x29FB038, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct ModuleNaviMeshGenerateTestStep
{
    [FieldOffset(0x0)]
    public CSStepTask_ModuleNaviMeshGenerateTestStep Base;

    [FieldOffset(0xC0)]
    public WorldInfoOwner* WorldInfoOwner;

    /// <summary>vtable of an embedded CS::CSDebugCam, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)]
    public nint DebugCam;
}
