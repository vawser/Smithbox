using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EntityThumbnailManImp. Its size isn't known: the struct ends at the last field found. Loads the lighting for thumbnail pictures of game entities; used by the model viewer</summary>
[GameClass("CS::EntityThumbnailManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct EntityThumbnailMan
{
    /// <summary>Not named yet. Seen: compared with FFh; set to 2; set to 1.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>True once the files were asked for</summary>
    [FieldOffset(0x9)]
    [Source("E0EE90 does nothing when it is set and sets it with the first load")]
    public bool IsLoadStarted;

    /// <summary>True once the files are loaded and the lighting is set</summary>
    [FieldOffset(0xA)]
    [Source("E0F4F0 sets it when all files are loaded; the model viewer waits for it (28CA40)")]
    public bool IsReady;

    /// <summary>Not named yet. Seen: passed as rdx to 1F1AD0; address passed as rdx to 1202B0; address passed as rdx to 1F1AD0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: compared with 8.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>The file asked for by name, before the lighting files</summary>
    [FieldOffset(0x40)]
    [Source("E0EE90 opens the file of the given name with 1F1AD0; E0EC00 releases it")]
    public nint MainFile;

    /// <summary>The loaded iem picture for the lighting</summary>
    [FieldOffset(0x50)]
    [Source("E0EE90 loads testdata:/EntityThumbnail/name_iem.dds into it; E0EC00 releases it")]
    public nint IemTexture;

    /// <summary>The loaded rem picture for the lighting</summary>
    [FieldOffset(0x58)]
    [Source("E0EE90 loads testdata:/EntityThumbnail/name_rem.dds into it; E0EC00 releases it")]
    public nint RemTexture;

    /// <summary>The loaded background picture</summary>
    [FieldOffset(0x60)]
    [Source("E0EE90 loads testdata:/EntityThumbnail/name_bg.dds into it; E0EC00 releases it")]
    public nint BackgroundTexture;

    /// <summary>The loaded graphics parameters</summary>
    [FieldOffset(0x68)]
    [Source("E0EE90 loads the gparam file into it; E0F4F0 applies it; E0EC00 releases it")]
    public nint Gparam;
}
