using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::ModuleNaviMeshGenerateTestStep</summary>
[GameClass("CS::ModuleNaviMeshGenerateTestStep", Vtable = 0x37680A0, Size = 0x3D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3D0)]
public unsafe struct ModuleNaviMeshGenerateTestStep
{
    [FieldOffset(0x0)]
    public CSStepTask_ModuleNaviMeshGenerateTestStep Base;

    [FieldOffset(0xC0)]
    public WorldInfoOwner* WorldInfoOwner;

    /// <summary>Not named yet. Seen: passed as rcx to 1E031B0; tested for 0; set to 0.</summary>
    [FieldOffset(0x3B0)]
    public ulong Unk_3B0;
}
