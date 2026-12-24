using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EntityThumbnailManImp. Its size isn't known: the struct ends at the last field found. Loads the lighting for thumbnail pictures of game entities; used by the model viewer</summary>
[GameClass("CS::EntityThumbnailManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x70)]
public unsafe struct EntityThumbnailMan
{
    /// <summary>True once the files were asked for</summary>
    [FieldOffset(0x9)]
    [Source("F50AC0 does nothing when it is set and sets it with the first load")]
    public bool IsLoadStarted;

    /// <summary>True once the files are loaded and the lighting is set</summary>
    [FieldOffset(0xA)]
    [Source("F50FB0 sets it when all files are loaded; the model viewer waits for it (23DD50)")]
    public bool IsReady;

    /// <summary>The file asked for by name, before the lighting files</summary>
    [FieldOffset(0x40)]
    [Source("F50AC0 opens the file of the given name; code 182B565 stores it; F50830 releases it")]
    public nint MainFile;

    /// <summary>The loaded iem picture for the lighting</summary>
    [FieldOffset(0x50)]
    [Source("F50AC0 loads testdata:/EntityThumbnail/name_iem.dds into it; F50830 releases it")]
    public nint IemTexture;

    /// <summary>The loaded rem picture for the lighting</summary>
    [FieldOffset(0x58)]
    [Source("F50AC0 loads testdata:/EntityThumbnail/name_rem.dds into it; F50830 releases it")]
    public nint RemTexture;

    /// <summary>The loaded background picture</summary>
    [FieldOffset(0x60)]
    [Source("F50AC0 loads testdata:/EntityThumbnail/name_bg.dds into it; F50830 releases it")]
    public nint BackgroundTexture;

    /// <summary>The loaded graphics parameters</summary>
    [FieldOffset(0x68)]
    [Source("F50AC0 loads the gparam file into it; F50FB0 applies it; F50830 releases it")]
    public nint Gparam;
}
