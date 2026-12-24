using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FaceData. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::FaceData", Vtable = 0x29EA338)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct FaceData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Size of the face data block in bytes.</summary>
    [FieldOffset(0x10)]
    [Source("set to 120 hex, the size saved for the block that starts with FACE and version 4")]
    public int FaceBlockSize;

    /// <summary>Changes an effect or NPC setup makes to the face, null when there are none.</summary>
    [FieldOffset(0x128)]
    [Source("holds FaceParam row IDs and a copy of the face block they are applied to")]
    public FaceOverride* FaceOverride;

    /// <summary>Scales of the body parts from the character's face settings.</summary>
    [FieldOffset(0x130)]
    [Source("written by the body scale conversion of the face block")]
    public fixed float BodyScales[7];

    /// <summary>Counts changes to the face, so users can tell it was updated.</summary>
    [FieldOffset(0x14C)]
    [Source("goes up by 1 each time the face block or the override is applied")]
    public int ChangeCount;

    /// <summary>
    /// Bit 0: HasFaceData. True once a face block was loaded (set when a face block is copied in; the override is skipped without it)<br/>
    /// Bit 1: IsOverrideActive. True while the overridden face is used (set when at least one FaceParam override applied)<br/>
    /// </summary>
    [FieldOffset(0x154)]
    public byte Flags_154;
    public readonly bool HasFaceData => (Flags_154 >> 0 & 1) != 0;
    public readonly bool IsOverrideActive => (Flags_154 >> 1 & 1) != 0;

    /// <summary>While above 0, the override is not used for the body scales.</summary>
    [FieldOffset(0x158)]
    [Source("body scales use the plain face block while this is not 0")]
    public int OverrideDisableCount;

    /// <summary>The player this face belongs to.</summary>
    [FieldOffset(0x160)]
    [Source("constructor argument")]
    public PlayerGameData* PlayerGameData;
}
