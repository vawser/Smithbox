using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::TCSDebugSfxReloadListenerProxy&lt;CS::WorldAreaResBase&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TCSDebugSfxReloadListenerProxy<CS::WorldAreaResBase>", Vtable = 0x2A7C008)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TCSDebugSfxReloadListenerProxy_WorldAreaResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
