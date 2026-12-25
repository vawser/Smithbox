using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::TWorldShiftMessageListenerProxy&lt;CS::GameMan&gt;. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::TWorldShiftMessageListenerProxy<CS::GameMan>", Vtable = 0x2C325C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct TWorldShiftMessageListenerProxy_GameMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that is told when the world is moved.</summary>
    [FieldOffset(0x8)]
    [Source("6E24C00 adds the world shift to the position kept at A50 of it")]
    public GameMan* Target;
}
