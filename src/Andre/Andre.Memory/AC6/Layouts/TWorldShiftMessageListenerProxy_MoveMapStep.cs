using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::TWorldShiftMessageListenerProxy&lt;CS::MoveMapStep&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TWorldShiftMessageListenerProxy<CS::MoveMapStep>", Vtable = 0x3A5CF38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TWorldShiftMessageListenerProxy_MoveMapStep
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +118 (UInt64); points to an object: reads its +110 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
