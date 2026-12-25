using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrAnalyzeCamModule</summary>
[GameClass("CS::CSChrAnalyzeCamModule", Vtable = 0x2C0C8D8, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrAnalyzeCamModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>A player's analysis camera is on this character in this frame.</summary>
    [FieldOffset(0x10)]
    [Source("function 3EEBB0 of the player's module sets it on each character it analyzes; the character's update moves it to WasAnalyzed and clears it")]
    public bool IsAnalyzed;

    /// <summary>IsAnalyzed of the last update.</summary>
    [FieldOffset(0x11)]
    [Source("the character's update (3E1D60, 3E2EF0) copies IsAnalyzed into it")]
    public bool WasAnalyzed;

    /// <summary>The character is being analyzed, so its progress grows.</summary>
    [FieldOffset(0x12)]
    [Source("function 3EEBB0 sets it together with IsAnalyzed; 3EAD60 clears it when the analysis has stopped; 3EA8F0 raises AnalyzeProgress only with it")]
    public bool IsAnalyzing;

    /// <summary>The progress goes back to 0 at the next update.</summary>
    [FieldOffset(0x13)]
    [Source("the player's module sets it on the analyzed characters when the analysis ends (3EA8C0); 3EAD60 then sets AnalyzeProgress to 0 and ends the analysis")]
    public bool IsResetRequested;

    /// <summary>The analysis has just given the character its effect.</summary>
    [FieldOffset(0x14)]
    [Source("function 3ED220 sets it when it gives the character the effect of a PlayerCommonParam level or the one for allies; 3EAD60 clears it")]
    public bool HasAnalyzeEffect;

    /// <summary>How far the analysis is, 0 to 1000; 1000 is 100 percent.</summary>
    [FieldOffset(0x18)]
    [Source("function 3EA8F0 raises it while IsAnalyzing is set, lowers it otherwise and keeps it between 0 and 1000; 3EADD0 compares a tenth of it with the PlayerCommonParam trigger levels")]
    public float AnalyzeProgress;
}
