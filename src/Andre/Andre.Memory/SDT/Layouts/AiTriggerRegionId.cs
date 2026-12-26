using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjAiThink points to at 0x74F4. It has no vtable, so the game doesn't tell its name. Names one trigger region.</summary>
[GameClass("NS_SPRJ::SprjAiThink+74F4", Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct AiTriggerRegionId
{
    /// <summary>Category of the region.</summary>
    [FieldOffset(0x0)]
    [Source("5B45F0 and 5B4640 store their first argument")]
    public int Category;

    /// <summary>Number of the region in its category.</summary>
    [FieldOffset(0x4)]
    [Source("5B45F0 and 5B4640 store their second argument")]
    public int UnitId;
}
