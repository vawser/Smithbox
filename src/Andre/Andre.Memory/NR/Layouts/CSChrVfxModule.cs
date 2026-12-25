using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrVfxModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrVfxModule", Vtable = 0x2C15108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7A)]
public unsafe struct CSChrVfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Material parameter that slot 0 changes; -1 is a free slot.</summary>
    [FieldOffset(0x10)]
    [Source("function 49A470 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId0;

    /// <summary>SpEffectVfxParam row that drives slot 0 in this frame; -1 is none.</summary>
    [FieldOffset(0x14)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId0;

    /// <summary>SpEffectVfxParam row that drove slot 0 in the frame before; -1 is none.</summary>
    [FieldOffset(0x18)]
    [Source("update 4999B0 copies MaterialVfxId0 into it before the effects are looked at")]
    public int LastMaterialVfxId0;

    /// <summary>Material parameter that slot 1 changes; -1 is a free slot.</summary>
    [FieldOffset(0x1C)]
    [Source("function 49A470 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId1;

    /// <summary>SpEffectVfxParam row that drives slot 1 in this frame; -1 is none.</summary>
    [FieldOffset(0x20)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId1;

    /// <summary>SpEffectVfxParam row that drove slot 1 in the frame before; -1 is none.</summary>
    [FieldOffset(0x24)]
    [Source("update 4999B0 copies MaterialVfxId1 into it before the effects are looked at")]
    public int LastMaterialVfxId1;

    /// <summary>Material parameter that slot 2 changes; -1 is a free slot.</summary>
    [FieldOffset(0x28)]
    [Source("function 49A470 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId2;

    /// <summary>SpEffectVfxParam row that drives slot 2 in this frame; -1 is none.</summary>
    [FieldOffset(0x2C)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId2;

    /// <summary>SpEffectVfxParam row that drove slot 2 in the frame before; -1 is none.</summary>
    [FieldOffset(0x30)]
    [Source("update 4999B0 copies MaterialVfxId2 into it before the effects are looked at")]
    public int LastMaterialVfxId2;

    /// <summary>Material parameter that slot 3 changes; -1 is a free slot.</summary>
    [FieldOffset(0x34)]
    [Source("function 49A470 stores SpEffectVfxParam.materialParamId in the first free slot")]
    public int MaterialParamId3;

    /// <summary>SpEffectVfxParam row that drives slot 3 in this frame; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int MaterialVfxId3;

    /// <summary>SpEffectVfxParam row that drove slot 3 in the frame before; -1 is none.</summary>
    [FieldOffset(0x3C)]
    [Source("update 4999B0 copies MaterialVfxId3 into it before the effects are looked at")]
    public int LastMaterialVfxId3;

    /// <summary>OverlayMaterialParam row shown by overlay slot 0; -1 is a free slot.</summary>
    [FieldOffset(0x40)]
    [Source("function 49A470 stores SpEffectVfxParam.overlayMaterialParamId in the first free slot; update 4999B0 hands it to 42AE30, which reads OverlayMaterialParam")]
    public int OverlayParamId0;

    /// <summary>SpEffectVfxParam row that drives overlay slot 0 in this frame; -1 is none.</summary>
    [FieldOffset(0x44)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int OverlayVfxId0;

    /// <summary>SpEffectVfxParam row that drove overlay slot 0 in the frame before; -1 is none.</summary>
    [FieldOffset(0x48)]
    [Source("update 4999B0 copies OverlayVfxId0 into it before the effects are looked at; a different row starts the overlay anew")]
    public int LastOverlayVfxId0;

    /// <summary>OverlayMaterialParam row shown by overlay slot 1; -1 is a free slot.</summary>
    [FieldOffset(0x4C)]
    [Source("function 49A470 stores SpEffectVfxParam.overlayMaterialParamId in the first free slot; update 4999B0 hands it to 42AE30, which reads OverlayMaterialParam")]
    public int OverlayParamId1;

    /// <summary>SpEffectVfxParam row that drives overlay slot 1 in this frame; -1 is none.</summary>
    [FieldOffset(0x50)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int OverlayVfxId1;

    /// <summary>SpEffectVfxParam row that drove overlay slot 1 in the frame before; -1 is none.</summary>
    [FieldOffset(0x54)]
    [Source("update 4999B0 copies OverlayVfxId1 into it before the effects are looked at; a different row starts the overlay anew")]
    public int LastOverlayVfxId1;

    /// <summary>OverlayMaterialParam row shown by overlay slot 2; -1 is a free slot.</summary>
    [FieldOffset(0x58)]
    [Source("function 49A470 stores SpEffectVfxParam.overlayMaterialParamId in the first free slot; update 4999B0 hands it to 42AE30, which reads OverlayMaterialParam")]
    public int OverlayParamId2;

    /// <summary>SpEffectVfxParam row that drives overlay slot 2 in this frame; -1 is none.</summary>
    [FieldOffset(0x5C)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int OverlayVfxId2;

    /// <summary>SpEffectVfxParam row that drove overlay slot 2 in the frame before; -1 is none.</summary>
    [FieldOffset(0x60)]
    [Source("update 4999B0 copies OverlayVfxId2 into it before the effects are looked at; a different row starts the overlay anew")]
    public int LastOverlayVfxId2;

    /// <summary>OverlayMaterialParam row shown by overlay slot 3; -1 is a free slot.</summary>
    [FieldOffset(0x64)]
    [Source("function 49A470 stores SpEffectVfxParam.overlayMaterialParamId in the first free slot; update 4999B0 hands it to 42AE30, which reads OverlayMaterialParam")]
    public int OverlayParamId3;

    /// <summary>SpEffectVfxParam row that drives overlay slot 3 in this frame; -1 is none.</summary>
    [FieldOffset(0x68)]
    [Source("update 4999B0 clears it and 49A470 stores the row again; the row of the frame before keeps the slot")]
    public int OverlayVfxId3;

    /// <summary>SpEffectVfxParam row that drove overlay slot 3 in the frame before; -1 is none.</summary>
    [FieldOffset(0x6C)]
    [Source("update 4999B0 copies OverlayVfxId3 into it before the effects are looked at; a different row starts the overlay anew")]
    public int LastOverlayVfxId3;

    /// <summary>Material offset for footprints an effect asks for in this frame; -1 is none.</summary>
    [FieldOffset(0x70)]
    [Source("function 49A470 stores SpEffectVfxParam.footDecalMaterialOffsetOverwriteId; update 4999B0 resets it")]
    public int FootDecalOffsetId;

    /// <summary>PhantomParam row an effect gives the character in this frame; -2 is no override.</summary>
    [FieldOffset(0x74)]
    [Source("function 499D40 stores SpEffectVfxParam.phantomParamOverwriteId, or -1 for the other override type; update 4999B0 resets it to -2")]
    public int PhantomParamOverride;

    /// <summary>Deceased look an effect gives the character in this frame, as in the parameter.</summary>
    [FieldOffset(0x78)]
    [Source("function 49A470 stores SpEffectVfxParam.forceDeceasedType; update 4999B0 resets it to 0")]
    public byte ForceDeceasedType;

    /// <summary>Not named yet. Seen: bits 4 tested; bits 2 tested; and E3h.</summary>
    [FieldOffset(0x79)]
    public byte Unk_79;
}
