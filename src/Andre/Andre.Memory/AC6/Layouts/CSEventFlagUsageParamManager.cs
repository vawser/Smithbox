using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventFlagUsageParamManagerImp. Its size isn't known: the struct ends at the last field found. Knows from the loaded EventFlagUsageParam files which event flags are written to the play log</summary>
[GameClass("CS::CSEventFlagUsageParamManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSEventFlagUsageParamManager
{
    /// <summary>Allocator of the lists</summary>
    [FieldOffset(0x0)]
    [Source("1587A80 frees the old memory of the list through it")]
    public nint Allocator;

    /// <summary>The loaded EventFlagUsageParam files, 16 bytes each: the param, then the lowest and highest flag ID in it</summary>
    [FieldOffset(0x8)]
    [Source("1586320 adds a loaded param, EFID_common always at the front; 15865E0 takes it out when the param is freed")]
    public nint Params;

    /// <summary>End of the used entries in Params</summary>
    [FieldOffset(0x10)]
    [Source("1586320 raises it by 16 for each param")]
    public nint ParamsEnd;

    /// <summary>End of the memory of Params</summary>
    [FieldOffset(0x18)]
    [Source("1586320 makes more room when ParamsEnd has reached it")]
    public nint ParamsCapacityEnd;
}
