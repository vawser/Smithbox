using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventFlagUsageParamManagerImp. Its size isn't known: the struct ends at the last field found. Knows from the loaded EventFlagUsageParam files which event flags are written to the play log</summary>
[GameClass("CS::CSEventFlagUsageParamManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct CSEventFlagUsageParamManager
{
    /// <summary>Allocator of the lists</summary>
    [FieldOffset(0x0)]
    [Source("D21B50 allocates the lists with it, D20930 frees them")]
    public nint Allocator;

    /// <summary>The loaded EventFlagUsageParam files, 16 bytes each: the param, then the lowest and highest flag ID in it</summary>
    [FieldOffset(0x8)]
    [Source("D217C0 adds a loaded param, EFID_common always at the front; D219C0 takes it out when the param is freed")]
    public nint Params;

    /// <summary>End of the used entries in Params</summary>
    [FieldOffset(0x10)]
    [Source("D217C0 raises it by 16 for each param")]
    public nint ParamsEnd;

    /// <summary>End of the memory of Params</summary>
    [FieldOffset(0x18)]
    [Source("D217C0 makes more room when ParamsEnd has reached it")]
    public nint ParamsCapacityEnd;

    /// <summary>Allocator of FlagRanges</summary>
    [FieldOffset(0x20)]
    [Source("D21EA0 allocates FlagRanges with it")]
    public nint FlagRangeAllocator;

    /// <summary>Ranges of flags from the rows with usage type 0, 8 bytes each: first and last flag ID</summary>
    [FieldOffset(0x28)]
    [Source("D20B60 fills it from the rows with usage type 0 and has it sorted")]
    public nint FlagRanges;

    /// <summary>End of the used entries in FlagRanges</summary>
    [FieldOffset(0x30)]
    [Source("D20B60 raises it by 8 for each range")]
    public nint FlagRangesEnd;

    /// <summary>End of the memory of FlagRanges</summary>
    [FieldOffset(0x38)]
    [Source("D20B60 compares it before it adds a range")]
    public nint FlagRangesCapacityEnd;

    /// <summary>Allocator of PlaylogFlags</summary>
    [FieldOffset(0x40)]
    [Source("D22A10 hands the list and its allocator over; D20930 frees the list through it")]
    public nint PlaylogFlagAllocator;

    /// <summary>The flags that are written to the play log, sorted by ID; 16 bytes each: flag ID, playlog category, pointer</summary>
    [FieldOffset(0x48)]
    [Source("D216B0 looks a flag up by halving the range; when it is found 5D3540 passes its category to CSPlaylog_EventFlagOn")]
    public nint PlaylogFlags;

    /// <summary>End of the used entries in PlaylogFlags</summary>
    [FieldOffset(0x50)]
    [Source("D216B0 computes the count from it and PlaylogFlags")]
    public nint PlaylogFlagsEnd;

    /// <summary>End of the memory of PlaylogFlags</summary>
    [FieldOffset(0x58)]
    [Source("D22A10 swaps it together with the two before")]
    public nint PlaylogFlagsCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;
}
