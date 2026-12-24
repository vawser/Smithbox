using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrMaterialModule. Its size isn't known: the struct ends at the last field found. Material the character stands on and is made of</summary>
[GameClass("CS::CSChrMaterialModule", Vtable = 0x2C130D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSChrMaterialModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>HitMtrlParam row of the ground under the character; 0 in the air.</summary>
    [FieldOffset(0x10)]
    [Source("function 459C90 sets it from the ground, 0 in the air; 459A10 returns it")]
    public ushort GroundHitMaterialId;

    /// <summary>The two effect materials of the throw partner, for the effects of the throw; 139 is none.</summary>
    [FieldOffset(0x16)]
    [Source("function 4971E0 writes the partner's materials through 459DE0 (this+16+index*2) when a throw starts; 459C10 returns them")]
    public fixed ushort ThrowPartnerMaterials[2];

    [FieldOffset(0x1B)]
    [Source("state machine 328 ネットか")]
    public byte IsNet;
}
