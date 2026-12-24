using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrMaterialModule. Its size isn't known: the struct ends at the last field found. Material the character stands on and is made of</summary>
[GameClass("CS::CSChrMaterialModule", Vtable = 0x2A3DAC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C)]
public unsafe struct CSChrMaterialModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>HitMtrlParam row of the ground under the character; 0 in the air.</summary>
    [FieldOffset(0x10)]
    [Source("function 455250 sets it from the ground, 0 in the air; 455050 returns it")]
    public ushort GroundHitMaterialId;

    /// <summary>The two effect materials of the throw partner, for the effects of the throw; 139 is none.</summary>
    [FieldOffset(0x16)]
    [Source("function 486880 writes the partner's materials through 4553A0 when a throw starts; 4551D0 returns them for the effects of ThrowDirectionSfxParam")]
    public fixed ushort ThrowPartnerMaterials[2];

    [FieldOffset(0x1B)]
    [Source("state machine 328 ネットか")]
    public byte IsNet;
}
