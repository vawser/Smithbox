using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrMaterialModule. Material the character stands on and is made of</summary>
[GameClass("NS_SPRJ::SprjChrMaterialModule", Vtable = 0x2A85538, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct SprjChrMaterialModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>HitMtrlParam row of the ground under the character; 0 in the air.</summary>
    [FieldOffset(0x10)]
    [Source("BA86F0 stores it, 0 without ground contact; the foot effects 9D8710 read it")]
    public ushort GroundHitMaterialId;

    /// <summary>The two materials of the character's body that decide the sound when it is hit without guarding.</summary>
    [FieldOffset(0x12)]
    [Source("BA8D20 stores them: NpcParam.materialSe1 and 2 of an enemy (A16580), the armour of a player (A37560); BA8840 uses them for a hit that isn't guarded, and otherwise AtkParam.defSeMaterial1 and 2 of the guard or the guarding weapon")]
    public fixed ushort SoundMaterials[2];

    /// <summary>The two materials of the character's body that decide the effect when it is hit without guarding.</summary>
    [FieldOffset(0x16)]
    [Source("BA8D20 stores them: NpcParam.materialSfx1 and 2 of an enemy (A16580), the armour of a player (A37560); BA8A50 uses them for a hit that isn't guarded, and otherwise AtkParam.defSfxMaterial1 and 2 of the guard or the guarding weapon")]
    public fixed ushort EffectMaterials[2];

    /// <summary>EffectMaterials of the character this one throws.</summary>
    [FieldOffset(0x1A)]
    [Source("803070 copies 16 (EffectMaterials) of the partner here, on the one who throws; BE0B30 reads it in place of EffectMaterials; 8032E0, which starts the throw for the other one, stores nothing")]
    public fixed ushort ThrowPartnerEffectMaterials[2];

    /// <summary>SoundMaterials of the character this one throws.</summary>
    [FieldOffset(0x1E)]
    [Source("803070 copies 12 (SoundMaterials) of the partner here, on the one who throws; BE0C8C reads it in place of SoundMaterials; 8032E0, which starts the throw for the other one, stores nothing")]
    public fixed ushort ThrowPartnerSoundMaterials[2];
}
