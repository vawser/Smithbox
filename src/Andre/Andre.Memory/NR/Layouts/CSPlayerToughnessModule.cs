using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayerToughnessModule</summary>
[GameClass("CS::CSPlayerToughnessModule", Vtable = 0x2C14ED0, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSPlayerToughnessModule
{
    [FieldOffset(0x0)]
    public CSChrToughnessModule Base;

    /// <summary>Poise value the player's maximum is computed from.</summary>
    [FieldOffset(0x128)]
    [Source("setter 4984E0; 498770 multiplies it by the ToughnessParam rate for the maximum")]
    public float BaseToughness;
}
