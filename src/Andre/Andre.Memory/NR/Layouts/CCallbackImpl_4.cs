using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CCallbackImpl&lt;4&gt;. Receiver of a Steam message</summary>
[GameClass("CCallbackImpl<4>", Vtable = 0x2CC43A8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CCallbackImpl_4
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bit 0: IsRegistered. True while the receiver is registered with Steam (destructor F4C250 tests it (mask 01) before it takes the receiver off again)</summary>
    [FieldOffset(0x8)]
    public byte Flags_8;
    public readonly bool IsRegistered => (Flags_8 >> 0 & 1) != 0;
}
