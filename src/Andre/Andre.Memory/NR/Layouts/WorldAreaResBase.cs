using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldAreaResBase. The files that all blocks of a map area share</summary>
[GameClass("CS::WorldAreaResBase", Vtable = 0x2C2EAF0, Size = 0x540)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x540)]
public unsafe struct WorldAreaResBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>World information of the map area.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 6E8D9AE stores its argument; 6D94F60 reads the area through it")]
    public nint AreaInfo;

    /// <summary>Textures shared by the area.</summary>
    [FieldOffset(0x78)]
    [Source("625300 (at 6257A1) loads maptpf:/%s/Common/%s_9999.tpf")]
    public nint CommonTextureFile;

    /// <summary>Colour grading textures of the area.</summary>
    [FieldOffset(0xB8)]
    [Source("625300 loads %s:/%s/Common/%s_CGrading.tpf, 5CEAF73 stores it")]
    public nint ColorGradingTextureFile;

    /// <summary>Effect files of the area from a development patch.</summary>
    [FieldOffset(0xC0)]
    [Source("625300 (at 6261CD) loads patch_sfxbnd:/SfxBnd_%s.ffxbnd.devpatch")]
    public nint PatchSfxFile;

    /// <summary>Effect files of the area.</summary>
    [FieldOffset(0xC8)]
    [Source("625300 (at 62630D) loads sfxbnd:/SfxBnd_%s.ffxbnd")]
    public nint SfxFile;

    /// <summary>Effect files that the DLC adds, from a development patch.</summary>
    [FieldOffset(0xD0)]
    [Source("625300 (at 62614E) loads patch_sfxbnd:/SfxBnd_%s_DLC01.ffxbnd.devpatch")]
    public nint DlcPatchSfxFile;

    /// <summary>Effect files that the DLC adds to the area.</summary>
    [FieldOffset(0xD8)]
    [Source("625300 (at 62628E) loads sfxbnd:/SfxBnd_%s_DLC01.ffxbnd")]
    public nint DlcSfxFile;

    /// <summary>Not named yet. Seen: set to a new object of 40h bytes; passed as r9 to 19ADEE6; set to 0.</summary>
    [FieldOffset(0xE0)]
    public nint Unk_E0;

    /// <summary>Map file (MSB) of the area.</summary>
    [FieldOffset(0x4A0)]
    [Source("625300 (at 62643E) loads it with 1970A0 and the path of 764640 (%s.msb)")]
    public nint MsbFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x4A8)]
    public ulong Unk_4A8;

    /// <summary>The area's .fvb file.</summary>
    [FieldOffset(0x4F0)]
    [Source("625300 (at 626640) loads it with 195CC0, the loader of the block's .fvb file")]
    public nint FvbFile;

    /// <summary>Which map parts of the area belong together, such as distant view models and the real parts.</summary>
    [FieldOffset(0x4F8)]
    [Source("625300 (at 6266EE) loads it with 197EE0 (PartsRelationinfobndFileCap)")]
    public nint PartsRelationFile;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x518)]
    public ulong Unk_518;

    /// <summary>Not named yet. Seen: points to an object: reads its +90 (UInt64); tested for 0.</summary>
    [FieldOffset(0x520)]
    public ulong Unk_520;
}
