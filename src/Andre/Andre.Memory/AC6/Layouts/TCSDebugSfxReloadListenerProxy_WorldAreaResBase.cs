using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::TCSDebugSfxReloadListenerProxy&lt;CS::WorldAreaResBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TCSDebugSfxReloadListenerProxy<CS::WorldAreaResBase>", Vtable = 0x389B1B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TCSDebugSfxReloadListenerProxy_WorldAreaResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: passed as rcx to B1E920.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
