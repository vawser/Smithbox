using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSStepLocal&lt;CS::CSEventCutsceneWarpCtrl&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSEventCutsceneWarpCtrl>", Vtable = 0x2A772D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSEventCutsceneWarpCtrl
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSEventCutsceneWarpCtrl Base;
}
