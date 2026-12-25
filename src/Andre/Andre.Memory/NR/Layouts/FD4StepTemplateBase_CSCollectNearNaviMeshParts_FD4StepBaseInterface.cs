using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSCollectNearNaviMeshParts,FD4::FD4StepBaseInterface&gt;. Step machine of the search for nearby navigation mesh parts: a table of steps, the step that runs now and the step asked for next</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSCollectNearNaviMeshParts,FD4::FD4StepBaseInterface>", Vtable = 0x2C9BD68, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FD4StepTemplateBase_CSCollectNearNaviMeshParts_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Index of the step that runs now; -1 when the machine has finished</summary>
    [FieldOffset(0x40)]
    [Source("virtual 50 (D614C0) returns it; virtual 18 (D61760) compares it with -1")]
    public int CurrentStep;

    /// <summary>True to go on to the next step in the same frame instead of the next one</summary>
    [FieldOffset(0x48)]
    [Source("virtual 30 (D61F70) sets it, virtual 28 (D61740) returns it")]
    public bool RunNextStepNow;
}
