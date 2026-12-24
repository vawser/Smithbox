using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSStepLocal&lt;CS::CSEventControlEzState&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSStepLocal<CS::CSEventControlEzState>", Vtable = 0x2CDEA28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSStepLocal_CSEventControlEzState
{
    [FieldOffset(0x0)]
    public FD4StepBase_CSEventControlEzState Base;
}
