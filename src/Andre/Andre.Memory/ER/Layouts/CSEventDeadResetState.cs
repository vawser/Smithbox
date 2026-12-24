using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventDeadResetState. How far the restart after a death is.</summary>
[GameClass("CS::CSEventDeadResetState", Vtable = 0x2A77938, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSEventDeadResetState
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 none, 2 asked for by the event or network code, 4 set when the restart after a death starts.</summary>
    [FieldOffset(0x8)]
    [Source("setter 600260: 59FB20 writes 4, 5F5340 writes 2, AFBEB0 writes 0; the online step and AFBEB0 test it for 2")]
    public int State;
}
