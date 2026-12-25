using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSWorldGeomDynamicIns points to at 0x518. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSWorldGeomDynamicIns+518")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSWorldGeomDynamicIns_518
{
    /// <summary>Not named yet. Seen: passed as rcx to 7026F0; add 18h.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
