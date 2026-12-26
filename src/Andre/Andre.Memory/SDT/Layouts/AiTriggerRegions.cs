using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldAiManagerImp points to at 0x2A00. It has no vtable, so the game doesn't tell its name. Regions around characters that AI scripts registered to be told who enters and leaves them.</summary>
[GameClass("NS_SPRJ::SprjWorldAiManagerImp+2A00", Size = 0x48210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48210)]
public unsafe struct AiTriggerRegions
{
    /// <summary>First of the 16 categories.</summary>
    [FieldOffset(0x0)]
    [Source("constructor 642680 builds 16 entries of 0x4820 bytes from here")]
    public AiTriggerRegionCategory FirstCategory;

    /// <summary>Categories in use, at most 16.</summary>
    [FieldOffset(0x48200)]
    [Source("6427F0 adds a category when it is new")]
    public int CategoryCount;
}
