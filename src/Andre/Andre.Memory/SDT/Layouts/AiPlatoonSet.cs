using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldBlockAi points to at 0xB0. It has no vtable, so the game doesn't tell its name. The groups of enemies of a map block that move together</summary>
[GameClass("NS_SPRJ::SprjWorldBlockAi+B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct AiPlatoonSet
{
    /// <summary>Allocator of PlatoonsBegin</summary>
    [FieldOffset(0x0)]
    [Source("63AE50 makes the list larger through it")]
    public nint Allocator;

    /// <summary>Pointers to the platoons (SprjAiPlatoon), 8 bytes each</summary>
    [FieldOffset(0x8)]
    [Source("63A6C0 fills it from the platoon events of the MSB file; 63ABF0 updates each")]
    public nint PlatoonsBegin;

    /// <summary>End of the entries in PlatoonsBegin</summary>
    [FieldOffset(0x10)]
    [Source("63A6C0 raises it for each platoon; 63A9B0 destroys the platoons up to it")]
    public nint PlatoonsEnd;

    /// <summary>End of the memory of PlatoonsBegin</summary>
    [FieldOffset(0x18)]
    [Source("63AE50 sets it when it makes the list larger")]
    public nint PlatoonsCapacityEnd;
}
