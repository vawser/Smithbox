using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCheckpointReWorld. Puts mining ships and characters back to where they were when the player retries from a checkpoint.</summary>
[GameClass("CS::CSCheckpointReWorld", Size = 0x178)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct CSCheckpointReWorld
{
    [FieldOffset(0xB0)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint SavedAttachmentsAllocator;

    /// <summary>What was attached to a mining ship at the checkpoint.</summary>
    [FieldOffset(0xB8)]
    [Source("A68100 reads it from the saved data, A68390 attaches both again; 36 bytes each")]
    public nint SavedAttachmentsBegin;

    [FieldOffset(0xC0)]
    [Source("vector end")]
    public nint SavedAttachmentsEnd;

    [FieldOffset(0xC8)]
    [Source("vector end of the allocated memory")]
    public nint SavedAttachmentsCapacityEnd;

    [FieldOffset(0xD0)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint SavedWarpsAllocator;

    /// <summary>Warps to redo after the retry: the character and where it goes.</summary>
    [FieldOffset(0xD8)]
    [Source("A68100 reads it from the saved data, A682C0 moves each character to its target; 24 bytes each")]
    public nint SavedWarpsBegin;

    [FieldOffset(0xE0)]
    [Source("vector end")]
    public nint SavedWarpsEnd;

    [FieldOffset(0xE8)]
    [Source("vector end of the allocated memory")]
    public nint SavedWarpsCapacityEnd;

    [FieldOffset(0xF0)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint SavedAnimationsAllocator;

    /// <summary>Animations to redo after the retry.</summary>
    [FieldOffset(0xF8)]
    [Source("A68100 reads it from the saved data, A682C0 asks the character for one of three animations by the kind at C; 16 bytes each")]
    public nint SavedAnimationsBegin;

    [FieldOffset(0x100)]
    [Source("vector end")]
    public nint SavedAnimationsEnd;

    [FieldOffset(0x108)]
    [Source("vector end of the allocated memory")]
    public nint SavedAnimationsCapacityEnd;

    [FieldOffset(0x110)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint RetryAttachmentsAllocator;

    /// <summary>Mining ship attachments that an event registered for a retry.</summary>
    [FieldOffset(0x118)]
    [Source("A68550, EMEVD 2017[00] Register Mining Ship Attachment for Retry; 12 bytes each")]
    public nint RetryAttachmentsBegin;

    [FieldOffset(0x120)]
    [Source("vector end")]
    public nint RetryAttachmentsEnd;

    [FieldOffset(0x128)]
    [Source("vector end of the allocated memory")]
    public nint RetryAttachmentsCapacityEnd;

    [FieldOffset(0x130)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint RetryWarpsAllocator;

    /// <summary>Warps that an event registered for a retry.</summary>
    [FieldOffset(0x138)]
    [Source("EMEVD 2017[01] adds to it; 24 bytes each")]
    public nint RetryWarpsBegin;

    [FieldOffset(0x140)]
    [Source("vector end")]
    public nint RetryWarpsEnd;

    [FieldOffset(0x148)]
    [Source("vector end of the allocated memory")]
    public nint RetryWarpsCapacityEnd;

    [FieldOffset(0x150)]
    [Source("vector allocator, stored by constructor A66610")]
    public nint RetryAnimationsAllocator;

    /// <summary>Animations that an event registered for a retry.</summary>
    [FieldOffset(0x158)]
    [Source("EMEVD 2017[02] adds to it; 16 bytes each")]
    public nint RetryAnimationsBegin;

    [FieldOffset(0x160)]
    [Source("vector end")]
    public nint RetryAnimationsEnd;

    [FieldOffset(0x168)]
    [Source("vector end of the allocated memory")]
    public nint RetryAnimationsCapacityEnd;
}
