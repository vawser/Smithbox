using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CCallbackImpl&lt;4&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CCallbackImpl<4>", Vtable = 0x2CC43A8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct CCallbackImpl_4
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
}
