using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TWorldShiftMessageListenerProxy&lt;CS::MoveMapStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TWorldShiftMessageListenerProxy<CS::MoveMapStep>", Vtable = 0x2C886D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TWorldShiftMessageListenerProxy_MoveMapStep
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: add 158h.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
