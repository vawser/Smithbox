using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCollisionFilter. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSCollisionFilter", Vtable = 0x2B96EE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSCollisionFilter
{
    [FieldOffset(0x0)]
    public hknpCollisionFilter Base;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (bts 0); address passed as rcx to 2520290; bts 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;
}
