using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSAiThink points to at 0xDCB0. It has no vtable, so the game doesn't tell its name. Watches one map asset for breaking.</summary>
[GameClass("CS::CSAiThink+DCB0", Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct AiAssetBreakWatch
{
    /// <summary>Handle in the last frame.</summary>
    [FieldOffset(0x0)]
    [Source("2DACC0 copies Handle here at its end")]
    public long PreviousHandle;

    /// <summary>BreakAmount in the last frame.</summary>
    [FieldOffset(0x8)]
    [Source("2DACC0 copies BreakAmount here at its end")]
    public int PreviousBreakAmount;

    [FieldOffset(0xC)]
    [Source("2DACC0 copies MaxBreakAmount here at its end")]
    public int PreviousMaxBreakAmount;

    [FieldOffset(0x10)]
    [Source("2DACC0 stores the handle of the object it found")]
    public long Handle;

    /// <summary>1 once the asset is broken, 0 before.</summary>
    [FieldOffset(0x18)]
    [Source("2DACC0 stores the result of 6BC490, which tests the broken flag of the asset")]
    public int BreakAmount;

    /// <summary>1 for an asset that can break, 0 for others.</summary>
    [FieldOffset(0x1C)]
    [Source("2DACC0 stores the result of 6BC4D0, which tests for asset HP in the params")]
    public int MaxBreakAmount;

    /// <summary>Set for one frame; can't happen while the amounts are only 0 and 1.</summary>
    [FieldOffset(0x20)]
    [Source("2DACC0 sets it when BreakAmount went up but is below MaxBreakAmount; 2DA340 raises interrupt 36 for it")]
    public bool IsPartlyBroken;

    /// <summary>The asset broke in this frame.</summary>
    [FieldOffset(0x21)]
    [Source("2DACC0 sets it when BreakAmount went up to MaxBreakAmount; 2DA340 raises interrupt 37 for it")]
    public bool HasBroken;

    /// <summary>The watched object; -1 for none.</summary>
    [FieldOffset(0x40)]
    [Source("2DACC0 finds the object with it")]
    public long ObjectHandle;

    /// <summary>Entity ID of the object.</summary>
    [FieldOffset(0x48)]
    [Source("AI Lua GetRideObjEntityID reads it")]
    public int EntityId;

    [FieldOffset(0x50)]
    [Source("constructor 2D80A0 builds it, 2DACA0 gives it a position")]
    public CSFixedPosTarget Target;
}
