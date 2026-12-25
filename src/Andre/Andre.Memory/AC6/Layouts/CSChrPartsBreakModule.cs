using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrPartsBreakModule. Parts that break off enemies</summary>
[GameClass("CS::CSChrPartsBreakModule", Vtable = 0x3805D00, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSChrPartsBreakModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>A part breaks off in the next update.</summary>
    [FieldOffset(0x10)]
    [Source("827710 sets it, update 8277F0 breaks the part and clears it")]
    public bool HasPendingBreak;

    /// <summary>PartsBreakParam row of the part that breaks.</summary>
    [FieldOffset(0x14)]
    [Source("828810 draws it with AtkParam.partsBreakLotteryId; time act event 8100 (8276D0) looks the PartsBreakParam row up with it")]
    public int PartsBreakParamId;

    /// <summary>Ragdoll the part that breaks off turns into.</summary>
    [FieldOffset(0x20)]
    [Source("827930 looks it up with 828510 by the name of the ragdoll; update 8277F0 gives it to the model when the part breaks")]
    public int RagdollPartId;

    /// <summary>Speed the part flies off with.</summary>
    [FieldOffset(0x30)]
    [Source("827930 works it out from AtkParam.brokenPartsBlowAwayForce, the mass and the movement of the character; 827710 stores it")]
    public Vector4 BlowAwayVelocity;

    /// <summary>Speed the part turns with when it flies off.</summary>
    [FieldOffset(0x40)]
    [Source("827930 works it out from AtkParam.brokenPartsRotationForce and the mass; 827710 stores it")]
    public Vector4 RotationVelocity;
}
