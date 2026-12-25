using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CCallbackImpl&lt;1&gt;</summary>
[GameClass("CCallbackImpl<1>", Vtable = 0x2CDC7E0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CCallbackImpl_1
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: bits 1 tested.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;
}
