using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase&gt;. Step machine of the navmesh generation test, which is also a task.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::ModuleNaviMeshGenerateTestStep,FD4::FD4TaskBase>", Vtable = 0x3767ED8, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FD4StepTemplateBase_ModuleNaviMeshGenerateTestStep_FD4TaskBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the step that runs now; -1 when the machine has finished.</summary>
    [FieldOffset(0x48)]
    [Source("the finished test 4DE070 compares it with -1")]
    public int CurrentStep;

    /// <summary>How many times each step has run, one uint per step; null until the debug information is made.</summary>
    [FieldOffset(0x60)]
    [Source("destructor 4DCDB0 frees it when debug information was made")]
    public nint StepRunCounts;

    /// <summary>True if this machine may keep debug information.</summary>
    [FieldOffset(0x68)]
    [Source("4DCDB0 tests it")]
    public bool IsDebugInfoAllowed;

    /// <summary>True while the step counts are in use.</summary>
    [FieldOffset(0x69)]
    [Source("4DCDB0 tests it beside IsDebugInfoAllowed")]
    public bool IsDebugInfoActive;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;
}
