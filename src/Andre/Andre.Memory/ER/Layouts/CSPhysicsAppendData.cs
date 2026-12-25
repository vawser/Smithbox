using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPhysicsAppendData</summary>
[GameClass("CS::CSPhysicsAppendData", Vtable = 0x2B97C68, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct CSPhysicsAppendData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of BodyValues</summary>
    [FieldOffset(0x8)]
    [Source("C687B0 passes it as the head of the vector at +10")]
    public nint BodyValuesAllocator;

    /// <summary>Start of the list of different values of the bodies' entries in the physics world</summary>
    [FieldOffset(0x10)]
    [Source("C687B0 adds each different value once")]
    public nint BodyValuesBegin;

    /// <summary>End of the list of body values</summary>
    [FieldOffset(0x18)]
    [Source("end of the vector at +10 (C687B0)")]
    public nint BodyValuesEnd;

    /// <summary>End of the memory of the list of body values</summary>
    [FieldOffset(0x20)]
    [Source("C687B0 compares the end with it before it enlarges the list")]
    public nint BodyValuesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: copied to CS::CSPhysicsAppendData+38; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
