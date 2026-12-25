using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrScratchedPartsModule</summary>
[GameClass("CS::CSChrScratchedPartsModule", Vtable = 0x2C14148, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrScratchedPartsModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: copied to CS::CSChrScratchedPartsModule+10+20; copied to CS::CSChrScratchedPartsModule+10+28; set to a pointer to CS::CSChrScratchedPartsModule+10+0.</summary>
    [FieldOffset(0x10)]
    public nint Unk_10;

    /// <summary>Allocator of the PendingScratches list.</summary>
    [FieldOffset(0x18)]
    [Source("DLVector: allocator at the start")]
    public nint PendingScratchesAllocator;

    /// <summary>First scratch still to be shown; each has a body part and a 16-bit value.</summary>
    [FieldOffset(0x20)]
    [Source("DLVector of 4-byte entries: 488840 adds one for a hit, 487BE0 goes through them and removes them")]
    public nint PendingScratchesBegin;

    /// <summary>Address after the last entry in PendingScratches.</summary>
    [FieldOffset(0x28)]
    [Source("DLVector: end of the used entries")]
    public nint PendingScratchesEnd;

    /// <summary>Address after the last entry there is room for in PendingScratches.</summary>
    [FieldOffset(0x30)]
    [Source("DLVector: end of the buffer")]
    public nint PendingScratchesCapacityEnd;
}
