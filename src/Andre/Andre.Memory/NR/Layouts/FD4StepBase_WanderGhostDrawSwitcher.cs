using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>FD4::FD4StepBase&lt;CS::WanderGhostDrawSwitcher&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4StepBase<CS::WanderGhostDrawSwitcher>", Vtable = 0x2C35918)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct FD4StepBase_WanderGhostDrawSwitcher
{
    [FieldOffset(0x0)]
    public FD4StepTemplateBase_WanderGhostDrawSwitcher_FD4StepBaseInterface Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; tested for 0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;
}
