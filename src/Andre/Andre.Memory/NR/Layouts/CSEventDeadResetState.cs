using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventDeadResetState. How far the restart after a death is.</summary>
[GameClass("CS::CSEventDeadResetState", Vtable = 0x2C2BB90, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventDeadResetState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 none, 2 asked for by the event or network code, 4 set when the restart after a death starts.</summary>
    [FieldOffset(0x8)]
    [Source("setter 611450: 5C2770 writes 4, 607AB0 writes 2, C37850 writes 0; the online step and C37850 test it for 2")]
    public int State;
}
