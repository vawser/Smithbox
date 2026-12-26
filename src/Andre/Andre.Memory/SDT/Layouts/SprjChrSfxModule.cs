using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrSfxModule</summary>
[GameClass("NS_SPRJ::SprjChrSfxModule", Vtable = 0x2A8B2B0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjChrSfxModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Bit 0: SkipStartEffects. Whether VFX that already run play without their start effect and start sound in this frame (set by constructor BD06D0 and by BD12A0 when the character is set up (ChrIns 9F47E0); BD1480 then starts the VFX without their initSfxId and initSeId; BD0A70 clears it after one update)</summary>
    [FieldOffset(0x18)]
    public byte Flags_18;
    public readonly bool SkipStartEffects => (Flags_18 >> 0 & 1) != 0;

    /// <summary>VFX whose glow the body of the character has now, -1 = none</summary>
    [FieldOffset(0x1C)]
    [Source("BD1480 stores the VFX that sets emissiveIntensity")]
    public int BodyGlowVfxId;

    /// <summary>VFX whose cinder glow the body of the character has now, -1 = none</summary>
    [FieldOffset(0x20)]
    [Source("BD1480 stores the VFX that sets cinderIntensityScale; BD1E00 sets -1 when none does")]
    public int BodyCinderVfxId;

    /// <summary>Material offset for the footprints, -1 = the floor's own</summary>
    [FieldOffset(0x24)]
    [Source("SpEffectVfxParam.footDecalMaterialOffsetOverwriteId in BD1480")]
    public int FootDecalMaterialOffset;

    /// <summary>Material offset for the footstep effects, -1 = the floor's own</summary>
    [FieldOffset(0x28)]
    [Source("SpEffectVfxParam.footSfxMaterialOffsetOverwriteId in BD1480")]
    public int FootSfxMaterialOffset;

    /// <summary>Material offset for the footstep sounds, -1 = the floor's own</summary>
    [FieldOffset(0x2C)]
    [Source("SpEffectVfxParam.footSeMaterialOffsetOverwriteId in BD1480")]
    public int FootSeMaterialOffset;

    /// <summary>Whether the VFX of BodyGlowVfxId still runs in this frame</summary>
    [FieldOffset(0x30)]
    [Source("BD1480 clears it and sets it again when the VFX has emissiveIntensity; BD1E00 forgets the VFX of +1C while it is 0")]
    public bool IsBodyGlowWanted;

    /// <summary>Whether the VFX of BodyCinderVfxId still runs in this frame</summary>
    [FieldOffset(0x31)]
    [Source("BD1480 clears it and sets it again when the VFX has cinderIntensityScale; BD1E00 forgets the VFX of +20 while it is 0")]
    public bool IsBodyCinderWanted;

    /// <summary>Whether camouflage has made the character fully invisible</summary>
    [FieldOffset(0x32)]
    [Source("BD0A70 clears it; BD1E00 sets it when a camouflage VFX runs and the character's opacity is below 0.01")]
    public bool IsCamouflageInvisible;

    /// <summary>Whether the character's opacity has reached the one that the camouflage or silence VFX asks for</summary>
    [FieldOffset(0x33)]
    [Source("BD0A70 clears it; BD1E00 sets it when the character's opacity has reached the one asked for by a VFX with camouflage, or 1 for a silence VFX without it; 9D7100 reads it")]
    public bool IsCamouflageComplete;

    /// <summary>PhantomParam row that colors the character instead of its own, -1 = none</summary>
    [FieldOffset(0x34)]
    [Source("SpEffectVfxParam.phantomParamOverwriteId in BD1E00 when phantomParamOverwriteType is 2")]
    public int PhantomParamOverwriteId;

    /// <summary>Ghost look that an effect forces on the character</summary>
    [FieldOffset(0x38)]
    [Source("SpEffectVfxParam.forceDeceasedType in BD1480")]
    public int ForceDeceasedType;
}
