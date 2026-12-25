using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrVfxModule</summary>
[GameClass("CS::CSChrVfxModule", Vtable = 0x2A411A0, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSChrVfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Material parameter that slot 0 changes; -1 is a free slot.</summary>
    [FieldOffset(0x10)]
    [Source("function 489400 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId0;

    /// <summary>SpEffectVfxParam row that drives slot 0 in this frame; -1 is none.</summary>
    [FieldOffset(0x14)]
    [Source("update 488910 clears it and 489400 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId0;

    /// <summary>SpEffectVfxParam row that drove slot 0 in the frame before; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("update 488910 copies MaterialVfxId0 into it before the effects are looked at")]
    public int LastMaterialVfxId0;

    /// <summary>Material parameter that slot 1 changes; -1 is a free slot.</summary>
    [FieldOffset(0x1C)]
    [Source("function 489400 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId1;

    /// <summary>SpEffectVfxParam row that drives slot 1 in this frame; -1 is none.</summary>
    [FieldOffset(0x20)]
    [Source("update 488910 clears it and 489400 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId1;

    /// <summary>SpEffectVfxParam row that drove slot 1 in the frame before; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("update 488910 copies MaterialVfxId1 into it before the effects are looked at")]
    public int LastMaterialVfxId1;

    /// <summary>Material parameter that slot 2 changes; -1 is a free slot.</summary>
    [FieldOffset(0x28)]
    [Source("function 489400 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId2;

    /// <summary>SpEffectVfxParam row that drives slot 2 in this frame; -1 is none.</summary>
    [FieldOffset(0x2C)]
    [Source("update 488910 clears it and 489400 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId2;

    /// <summary>SpEffectVfxParam row that drove slot 2 in the frame before; -1 is none.</summary>
    [FieldOffset(0x30)]
    [Source("update 488910 copies MaterialVfxId2 into it before the effects are looked at")]
    public int LastMaterialVfxId2;

    /// <summary>Material parameter that slot 3 changes; -1 is a free slot.</summary>
    [FieldOffset(0x34)]
    [Source("function 489400 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId3;

    /// <summary>SpEffectVfxParam row that drives slot 3 in this frame; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("update 488910 clears it and 489400 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId3;

    /// <summary>SpEffectVfxParam row that drove slot 3 in the frame before; -1 is none.</summary>
    [FieldOffset(0x3C)]
    [Source("update 488910 copies MaterialVfxId3 into it before the effects are looked at")]
    public int LastMaterialVfxId3;

    /// <summary>Material offset for footprints an effect asks for in this frame; -1 is none.</summary>
    [FieldOffset(0x40)]
    [Source("function 489400 stores SpEffectVfxParam.footDecalMaterialOffsetOverwriteId; update 488910 resets it")]
    public int FootDecalOffsetId;

    /// <summary>PhantomParam row an effect gives the character in this frame; -2 is no override.</summary>
    [FieldOffset(0x44)]
    [Source("function 488B80 stores SpEffectVfxParam.phantomParamOverwriteId, or -1 for the other override type; 3F0C20 compares it with -2")]
    public int PhantomParamOverride;

    /// <summary>Deceased look an effect gives the character in this frame, as in the parameter.</summary>
    [FieldOffset(0x48)]
    [Source("function 489400 stores SpEffectVfxParam.forceDeceasedType; update 488910 resets it to 0")]
    public byte ForceDeceasedType;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 1); bits 4 tested; bits 2 tested.</summary>
    [FieldOffset(0x49)]
    public byte Unk_49;
}
