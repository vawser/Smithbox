using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrMaterialModule. Material the character stands on and is made of</summary>
[GameClass("CS::CSChrMaterialModule", Vtable = 0x381F540, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrMaterialModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>HitMtrlParam row of the ground under the character; 0 in the air.</summary>
    [FieldOffset(0x10)]
    [Source("8C1400 stores it for the player, 0 without ground; 8C14E0 looks the HitMtrlParam row up with it")]
    public ushort GroundHitMaterialId;
}
