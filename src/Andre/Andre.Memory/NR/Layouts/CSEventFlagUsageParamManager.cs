using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagUsageParamManagerImp. Its size isn't known: the struct ends at the last field found. Knows from the loaded EventFlagUsageParam files which event flags are written to the play log</summary>
[GameClass("CS::CSEventFlagUsageParamManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x61)]
public unsafe struct CSEventFlagUsageParamManager
{
    /// <summary>The loaded EventFlagUsageParam files, 16 bytes each, the param first</summary>
    [FieldOffset(0x8)]
    [Source("E674E0 walks the params in it, 16 bytes each; E67EF0 looks for EFID_common")]
    public nint Params;

    /// <summary>End of the used entries in Params</summary>
    [FieldOffset(0x10)]
    [Source("E674E0 stops at it")]
    public nint ParamsEnd;

    /// <summary>End of the memory of Params</summary>
    [FieldOffset(0x18)]
    [Source("E67EF0 compares ParamsEnd with it before it adds a param")]
    public nint ParamsCapacityEnd;

    /// <summary>Allocator of FlagRanges</summary>
    [FieldOffset(0x20)]
    [Source("E67C70 frees FlagRanges through it")]
    public nint FlagRangeAllocator;

    /// <summary>Ranges of flags from the rows with usage type 0, 8 bytes each: first and last flag ID</summary>
    [FieldOffset(0x28)]
    [Source("E674E0 fills it from the rows with usage type 0 and has it sorted")]
    public nint FlagRanges;

    /// <summary>End of the used entries in FlagRanges</summary>
    [FieldOffset(0x30)]
    [Source("E674E0 raises it by 8 for each range")]
    public nint FlagRangesEnd;

    /// <summary>End of the memory of FlagRanges</summary>
    [FieldOffset(0x38)]
    [Source("E674E0 compares it before it adds a range")]
    public nint FlagRangesCapacityEnd;

    /// <summary>Allocator of PlaylogFlags</summary>
    [FieldOffset(0x40)]
    [Source("E67400 frees PlaylogFlags through it")]
    public nint PlaylogFlagAllocator;

    /// <summary>The flags that are written to the play log, sorted by ID; 16 bytes each</summary>
    [FieldOffset(0x48)]
    [Source("E674E0 fills it from the rows with usage type 1, sorted by ID and each flag once")]
    public nint PlaylogFlags;

    /// <summary>End of the used entries in PlaylogFlags</summary>
    [FieldOffset(0x50)]
    [Source("E674E0 sets it to the end of the copied entries")]
    public nint PlaylogFlagsEnd;

    /// <summary>End of the memory of PlaylogFlags</summary>
    [FieldOffset(0x58)]
    [Source("E674E0 makes a new list when the entries don't fit up to it")]
    public nint PlaylogFlagsCapacityEnd;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x60)]
    public byte Unk_60;
}
