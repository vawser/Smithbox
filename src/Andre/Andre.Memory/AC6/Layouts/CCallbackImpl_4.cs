using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CCallbackImpl&lt;4&gt;. Its size isn't known: the struct ends at the last field found. Receiver of a Steam message</summary>
[GameClass("CCallbackImpl<4>", Vtable = 0x3B34B00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9)]
public unsafe struct CCallbackImpl_4
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bit 0: IsRegistered. True while the receiver is registered with Steam (tested before one Steam call takes the receiver off again)</summary>
    [FieldOffset(0x8)]
    public byte Flags_8;
    public readonly bool IsRegistered => (Flags_8 >> 0 & 1) != 0;
}
