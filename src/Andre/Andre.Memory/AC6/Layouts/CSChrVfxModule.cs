using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrVfxModule. Changes the character's materials for special effects</summary>
[GameClass("CS::CSChrVfxModule", Vtable = 0x3828130, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSChrVfxModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Not named yet. Seen: changed by a calculation with itself (or 1); and FDh; and FEh.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Material parameter that slot 0 changes; -1 is a free slot.</summary>
    [FieldOffset(0x18)]
    [Source("8FDDB0 looks for the slot with the parameter among four, or a free one; 8FEA40 fills it from SpEffectVfxParam.materialParamId")]
    public int MaterialParamId0;

    /// <summary>SpEffectVfxParam row that drives slot 0 in this frame; -1 is none.</summary>
    [FieldOffset(0x1C)]
    [Source("update 8FDA40 clears it before the effects are looked at; the row of the frame before keeps the slot")]
    public int MaterialVfxId0;

    /// <summary>SpEffectVfxParam row that drove slot 0 in the frame before; -1 is none.</summary>
    [FieldOffset(0x20)]
    [Source("update 8FDA40 copies MaterialVfxId0 into it before the effects are looked at")]
    public int LastMaterialVfxId0;

    /// <summary>Material parameter that slot 1 changes; -1 is a free slot.</summary>
    [FieldOffset(0x24)]
    [Source("8FDDB0 looks through four slots of 12 bytes from 18 on")]
    public int MaterialParamId1;

    /// <summary>SpEffectVfxParam row that drives slot 1 in this frame; -1 is none.</summary>
    [FieldOffset(0x28)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int MaterialVfxId1;

    /// <summary>SpEffectVfxParam row that drove slot 1 in the frame before; -1 is none.</summary>
    [FieldOffset(0x2C)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int LastMaterialVfxId1;

    /// <summary>Material parameter that slot 2 changes; -1 is a free slot.</summary>
    [FieldOffset(0x30)]
    [Source("8FDDB0 looks through four slots of 12 bytes from 18 on")]
    public int MaterialParamId2;

    /// <summary>SpEffectVfxParam row that drives slot 2 in this frame; -1 is none.</summary>
    [FieldOffset(0x34)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int MaterialVfxId2;

    /// <summary>SpEffectVfxParam row that drove slot 2 in the frame before; -1 is none.</summary>
    [FieldOffset(0x38)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int LastMaterialVfxId2;

    /// <summary>Material parameter that slot 3 changes; -1 is a free slot.</summary>
    [FieldOffset(0x3C)]
    [Source("8FDDB0 looks through four slots of 12 bytes from 18 on")]
    public int MaterialParamId3;

    /// <summary>SpEffectVfxParam row that drives slot 3 in this frame; -1 is none.</summary>
    [FieldOffset(0x40)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int MaterialVfxId3;

    /// <summary>SpEffectVfxParam row that drove slot 3 in the frame before; -1 is none.</summary>
    [FieldOffset(0x44)]
    [Source("update 8FDA40 treats all four slots alike")]
    public int LastMaterialVfxId3;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public byte Unk_48;

    /// <summary>Not named yet. Seen: compared with -2; used in cmovne with a calculation with CS::ChrIns+320 Modules.</summary>
    [FieldOffset(0x50)]
    public uint Unk_50;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x54)]
    public byte Unk_54;

    /// <summary>Not named yet. Seen: passed as rcx to CC3CC0.</summary>
    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;
}
