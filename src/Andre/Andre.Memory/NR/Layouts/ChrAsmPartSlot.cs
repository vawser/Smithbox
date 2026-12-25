using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrAsmModelRes points to at 0x28. It has no vtable, so the game doesn't tell its name. One part of ChrAsmModelRes: the model in use and the one that is being loaded</summary>
[GameClass("CS::ChrAsmModelRes+28", Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrAsmPartSlot
{
    /// <summary>Model in use, -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("ADA590 copies LoadingModelId here when the part is put in place")]
    public int ModelId;

    /// <summary>Model that is being loaded, or the one in use.</summary>
    [FieldOffset(0x4)]
    [Source("ADA590 stores the wanted model and compares it with ModelId")]
    public int LoadingModelId;

    /// <summary>Loaded model file in use.</summary>
    [FieldOffset(0x8)]
    [Source("ADA590 gives the old one to the delayed delete and stores LoadingFiles")]
    public nint Files;

    /// <summary>Model file that is being loaded.</summary>
    [FieldOffset(0x10)]
    [Source("ADA590 stores the file it asked for and moves it to Files later")]
    public nint LoadingFiles;

    /// <summary>Model masks 64 to 95 that this part hides.</summary>
    [FieldOffset(0x18)]
    [Source("ADA2F0 joins it over all slots and takes the bits out of the third part of the model mask")]
    public uint HiddenMask3;

    /// <summary>HiddenMask3 of the model that is being loaded.</summary>
    [FieldOffset(0x1C)]
    [Source("ADA590 moves it to HiddenMask3")]
    public uint LoadingHiddenMask3;

    /// <summary>Model masks 32 to 63 that this part hides.</summary>
    [FieldOffset(0x20)]
    [Source("ADA2F0 does the same for the second part")]
    public uint HiddenMask2;

    /// <summary>HiddenMask2 of the model that is being loaded.</summary>
    [FieldOffset(0x24)]
    [Source("ADA590 moves it to HiddenMask2")]
    public uint LoadingHiddenMask2;

    /// <summary>Model masks 0 to 31 that this part hides.</summary>
    [FieldOffset(0x28)]
    [Source("ADA2F0 does the same for the first part")]
    public uint HiddenMask1;

    /// <summary>HiddenMask1 of the model that is being loaded.</summary>
    [FieldOffset(0x2C)]
    [Source("ADA590 moves it to HiddenMask1")]
    public uint LoadingHiddenMask1;
}
