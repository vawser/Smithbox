using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrBehaviorDataModule. Its size isn't known: the struct ends at the last field found. Values the behaviour script and the animations set for the behaviour graph</summary>
[GameClass("CS::CSChrBehaviorDataModule", Vtable = 0x2C0F278)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x32B)]
public unsafe struct CSChrBehaviorDataModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x230)]
    public ulong Unk_230;

    [FieldOffset(0x238)]
    public float Unk_238;

    [FieldOffset(0x248)]
    public byte Unk_248;

    /// <summary>Multiplier for the movement in the animations.</summary>
    [FieldOffset(0x24C)]
    [Source("behaviour script act 2001 (3F6314); 3FB720 resets it to 1 each frame")]
    public float MovementScale;

    /// <summary>Turning speed in degrees per second, instead of the character's own; -1 is none.</summary>
    [FieldOffset(0x250)]
    [Source("behaviour script act 2004; 3FB720 resets it to -1 each frame")]
    public float TurnSpeed;

    /// <summary>How much of an additive damage animation is blended in.</summary>
    [FieldOffset(0x254)]
    [Source("behaviour script act 2006 (3F6A1B)")]
    public float DamageMotionBlendRatio;

    [FieldOffset(0x300)]
    public ulong Unk_300;

    /// <summary>Flags the current animation sets for the behaviour graph, one bit for each number 0 to 63.</summary>
    [FieldOffset(0x308)]
    [Source("time act event 600 sets one bit of the 64 through 3FE0D0; 3FB720 clears them each frame")]
    public ulong AnimBehaviorFlags;

    /// <summary>Animation speed of the time act's debug speed event; 1 is normal.</summary>
    [FieldOffset(0x310)]
    [Source("time act event 603 stores its argument; 3FB720 resets it to 1 each frame")]
    public float DebugAnimSpeed;

    [FieldOffset(0x318)]
    public ulong Unk_318;

    [FieldOffset(0x320)]
    public uint Unk_320;

    [FieldOffset(0x324)]
    public uint Unk_324;

    [FieldOffset(0x328)]
    public byte Unk_328;

    [FieldOffset(0x329)]
    public byte Unk_329;

    [FieldOffset(0x32A)]
    public byte Unk_32A;
}
