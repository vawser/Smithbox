using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::FaceData points to at 0x128. It has no vtable, so the game doesn't tell its name. FaceParam rows laid over the character's own face.</summary>
[GameClass("CS::FaceData+128")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct FaceOverride
{
    /// <summary>True when the first override is on.</summary>
    [FieldOffset(0x0)]
    [Source("checked before the first FaceParam ID is applied")]
    public bool IsFirstOverrideOn;

    /// <summary>True when the second override is on.</summary>
    [FieldOffset(0x1)]
    [Source("checked before the second FaceParam ID is applied")]
    public bool IsSecondOverrideOn;

    /// <summary>FaceParam ID of the first override.</summary>
    [FieldOffset(0x4)]
    [Source("row of FaceParam applied to the copied face block")]
    public int FirstFaceParamId;

    /// <summary>FaceParam ID of the second override.</summary>
    [FieldOffset(0x8)]
    [Source("row of FaceParam applied after the first")]
    public int SecondFaceParamId;
}
