using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventDeadResetState. How far the restart after a death is.</summary>
[GameClass("CS::CSEventDeadResetState", Vtable = 0x3895B88, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventDeadResetState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 none, 2 asked for by the event or network code, 4 set when the restart after a death starts.</summary>
    [FieldOffset(0x8)]
    [Source("B0B270 writes it; 2 comes from B009F0, 4 from AA9FD0, 0 from the map load step 1271A30")]
    public int State;
}
