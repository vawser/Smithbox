using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSPhysicsAppendData</summary>
[GameClass("NS_SPRJ::CSPhysicsAppendData", Vtable = 0x2B83818, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSPhysicsAppendData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of BodyValues</summary>
    [FieldOffset(0x8)]
    [Source("constructor 1055080 sets it")]
    public nint BodyValuesAllocator;

    /// <summary>Start of the list of different values of the bodies' entries in the physics world</summary>
    [FieldOffset(0x10)]
    [Source("destructor 1055100 frees it; 1055480 takes the size from it")]
    public nint BodyValuesBegin;

    /// <summary>End of the list of body values</summary>
    [FieldOffset(0x18)]
    [Source("1055480 takes the size from it")]
    public nint BodyValuesEnd;

    /// <summary>End of the memory of the list of body values</summary>
    [FieldOffset(0x20)]
    [Source("destructor 1055100 uses it for the size to free")]
    public nint BodyValuesCapacityEnd;
}
