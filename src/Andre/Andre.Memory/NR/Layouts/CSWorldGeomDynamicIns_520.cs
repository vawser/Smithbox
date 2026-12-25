using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x520. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+520")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSWorldGeomDynamicIns_520
{
    /// <summary>Not named yet. Seen: passed as rcx to 704AD0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public FD4TimeTemplate_float FD4TimeTemplate_float;

    [FieldOffset(0x18)]
    public FD4TimeTemplate_float FD4TimeTemplate_float_18;
}
