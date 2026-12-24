using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FaceData</summary>
[GameClass("CS::FaceData", Vtable = 0x2BE6998, Size = 0x168)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x168)]
public unsafe struct FaceData
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Changes an effect or NPC setup makes to the face, null when there are none.</summary>
    [FieldOffset(0x128)]
    [Source("1F7D80 sets null, 1F7ED0 frees it")]
    public nint FaceOverride;

    /// <summary>Scales of the body parts from the character's face settings.</summary>
    [FieldOffset(0x130)]
    [Source("1F8B40 and 1F8F70 store the result of the body scale conversion")]
    public fixed float BodyScales[7];

    /// <summary>Counts changes to the face, so users can tell it was updated.</summary>
    [FieldOffset(0x14C)]
    [Source("1F8F70 counts it up when a face block is copied in; 1F7EB0 copies it")]
    public int ChangeCount;

    /// <summary>Bit 0: IsFaceChanged. True once the face settings were changed after the last load or reset (1F9070, 1F8C30 and 1F8F70 set it when a face value changes; the save load 1F8B40 and the reset 1F8650 clear it)</summary>
    [FieldOffset(0x150)]
    public byte Flags_150;
    public readonly bool IsFaceChanged => (Flags_150 >> 0 & 1) != 0;

    /// <summary>While above 0, the override is not used for the body scales.</summary>
    [FieldOffset(0x154)]
    [Source("inferred: 1F7D80 sets 0; same place between the flags and the owner as in ER")]
    public int OverrideDisableCount;

    /// <summary>The player this face belongs to.</summary>
    [FieldOffset(0x158)]
    [Source("1F7CF0 stores its argument, PlayerGameData in 2087C0")]
    public PlayerGameData* PlayerGameData;
}
