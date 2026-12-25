using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPhysicsAppendData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPhysicsAppendData", Vtable = 0x2C9EC58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct CSPhysicsAppendData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of BodyValues</summary>
    [FieldOffset(0x8)]
    [Source("destructor DA2060 frees the list through it")]
    public nint BodyValuesAllocator;

    /// <summary>Start of the list of different values of the bodies' entries in the physics world</summary>
    [FieldOffset(0x10)]
    [Source("destructor DA2060 frees it through the allocator at 8")]
    public nint BodyValuesBegin;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rdx to DA2124; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
