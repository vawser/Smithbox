using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPlayerToughnessModule</summary>
[GameClass("CS::CSPlayerToughnessModule", Vtable = 0x2A40F30, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSPlayerToughnessModule
{
    [FieldOffset(0x0)]
    public CSChrToughnessModule Base;

    /// <summary>Poise value the player's maximum is computed from.</summary>
    [FieldOffset(0x128)]
    [Source("constructor 487D00 sets it to 0; 4883AF and its neighbours work the maximum out from it")]
    public float BaseToughness;
}
