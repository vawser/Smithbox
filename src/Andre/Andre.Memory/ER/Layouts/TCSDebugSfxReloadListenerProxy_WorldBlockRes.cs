using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::TCSDebugSfxReloadListenerProxy&lt;CS::WorldBlockRes&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TCSDebugSfxReloadListenerProxy<CS::WorldBlockRes>", Vtable = 0x2A827F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TCSDebugSfxReloadListenerProxy_WorldBlockRes
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
