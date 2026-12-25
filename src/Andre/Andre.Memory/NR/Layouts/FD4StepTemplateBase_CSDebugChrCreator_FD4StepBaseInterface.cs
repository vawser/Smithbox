using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepTemplateBase&lt;CS::CSDebugChrCreator,FD4::FD4StepBaseInterface&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepTemplateBase<CS::CSDebugChrCreator,FD4::FD4StepBaseInterface>", Vtable = 0x2C1CA50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x49)]
public unsafe struct FD4StepTemplateBase_CSDebugChrCreator_FD4StepBaseInterface
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x40)]
    public uint Unk_40;

    /// <summary>Not named yet. Seen: returned by 541350 virtual FD4::FD4StepTemplateBase&lt;CS::CSDebugChrCreator,FD4::FD4StepBaseInterface&gt;[28]; set to 0; set to 1.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;
}
