using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x508. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+508")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSWorldGeomDynamicIns_508
{
    /// <summary>Not named yet. Seen: passed as rcx to 6C7DC0; add 18h.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
