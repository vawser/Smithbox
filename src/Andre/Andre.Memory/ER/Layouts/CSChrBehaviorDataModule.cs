using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrBehaviorDataModule. Values the behaviour script and the animations set for the behaviour graph</summary>
[GameClass("CS::CSChrBehaviorDataModule", Vtable = 0x2A37338, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct CSChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x1D8)]
    public long Unk_1D8;

    /// <summary>Multiplier for the movement in the animations.</summary>
    [FieldOffset(0x24C)]
    [Source("behaviour script act 2001")]
    public float MovementScale;

    /// <summary>Turning speed in degrees per second, instead of the character's own; -1 is none.</summary>
    [FieldOffset(0x250)]
    [Source("behaviour script act 2004; turning code 3C40F0 converts it from degrees and uses it before the NpcParam value unless negative")]
    public float TurnSpeed;

    /// <summary>How much of an additive damage animation is blended in.</summary>
    [FieldOffset(0x254)]
    [Source("behaviour script act 2006")]
    public float DamageMotionBlendRatio;

    [FieldOffset(0x318)]
    public ulong Unk_318;
}
