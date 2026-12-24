using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPhysWorld. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPhysWorld", Vtable = 0x2C9EF58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct CSPhysWorld
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>
    /// Havok's physics world<br/>
    /// Points to a hknpWorld<br/>
    /// </summary>
    [FieldOffset(0x8)]
    [Source("created by 1A38FE0 in the constructor")]
    public nint World;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x38)]
    public nint DLNonCopyable;

    [FieldOffset(0x68)]
    public ulong Unk_68;
}
