using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrPlayerResonanceModule. Resonance between players who stand close together</summary>
[GameClass("CS::CSChrPlayerResonanceModule", Vtable = 0x2C13A70, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrPlayerResonanceModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Another player is close enough for the resonance.</summary>
    [FieldOffset(0x10)]
    [Source("update 47DA30 sets it while another player is within the distance in GameSystemCommonParam (300, or 304 once it is on); env 374 reads it")]
    public bool IsResonating;

    /// <summary>IsResonating of the frame before.</summary>
    [FieldOffset(0x11)]
    [Source("update 47DA30 copies IsResonating into it first; 47DC60 starts and stops the effect when they differ")]
    public bool WasResonating;

    /// <summary>Visual effect shown while the resonance is on.</summary>
    [FieldOffset(0x18)]
    [Source("function 47DC60 creates the effect GameSystemCommonParam (308) names and keeps it here")]
    public nint ResonanceSfx;
}
