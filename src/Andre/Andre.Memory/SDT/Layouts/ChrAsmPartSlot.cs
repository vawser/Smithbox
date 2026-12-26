using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::ChrAsmModelRes points to at 0x30. It has no vtable, so the game doesn't tell its name. One part of ChrAsmModelRes: the model in use and the one that is being loaded</summary>
[GameClass("NS_SPRJ::ChrAsmModelRes+30", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct ChrAsmPartSlot
{
    /// <summary>Model in use, -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("E7B000 copies LoadingModelId here when the part is put in place")]
    public int ModelId;

    /// <summary>Model that is being loaded, or the one in use.</summary>
    [FieldOffset(0x4)]
    [Source("E7B000 stores the wanted model and compares it with ModelId")]
    public int LoadingModelId;

    /// <summary>Loaded model file in use.</summary>
    [FieldOffset(0x8)]
    [Source("E7B000 gives the old one to the delayed delete and stores LoadingFiles; E7AE60 returns the model in it")]
    public nint Files;

    /// <summary>Model file that is being loaded.</summary>
    [FieldOffset(0x10)]
    [Source("E7B000 stores the file it asked for and moves it to Files")]
    public nint LoadingFiles;

    /// <summary>Model masks 64 to 95 that this part hides.</summary>
    [FieldOffset(0x18)]
    [Source("E7ADE0 joins it over all slots")]
    public uint HiddenMask3;

    /// <summary>HiddenMask3 of the model that is being loaded.</summary>
    [FieldOffset(0x1C)]
    [Source("E7B000 fills it from the invisibleFlag fields of EquipParamProtector (10C8710)")]
    public uint LoadingHiddenMask3;

    /// <summary>Model masks 32 to 63 that this part hides.</summary>
    [FieldOffset(0x20)]
    [Source("E7ADE0 joins it over all slots")]
    public uint HiddenMask2;

    /// <summary>HiddenMask2 of the model that is being loaded.</summary>
    [FieldOffset(0x24)]
    [Source("E7B000 fills it from the invisibleFlag fields of EquipParamProtector (10C9390)")]
    public uint LoadingHiddenMask2;

    /// <summary>Model masks 0 to 31 that this part hides.</summary>
    [FieldOffset(0x28)]
    [Source("E7ADE0 joins it over all slots")]
    public uint HiddenMask1;

    /// <summary>HiddenMask1 of the model that is being loaded.</summary>
    [FieldOffset(0x2C)]
    [Source("E7B000 fills it from the invisibleFlag fields of EquipParamProtector (10C8D50)")]
    public uint LoadingHiddenMask1;

    /// <summary>FaceScale is applied to the face while this part is worn.</summary>
    [FieldOffset(0x30)]
    [Source("E7B000 copies LoadingUsesFaceScale; E7AE90 returns it")]
    public bool UsesFaceScale;

    /// <summary>UsesFaceScale of the model that is being loaded.</summary>
    [FieldOffset(0x31)]
    [Source("E7B000 stores EquipParamProtector.useFaceScale for the head armour")]
    public bool LoadingUsesFaceScale;

    /// <summary>Size of the face under the part: ScaleX, ScaleZ, MaxX, MaxZ of the param row.</summary>
    [FieldOffset(0x34)]
    [Source("E7B000 copies LoadingFaceScale")]
    public Vector4 FaceScale;

    /// <summary>FaceScale of the model that is being loaded.</summary>
    [FieldOffset(0x44)]
    [Source("E7B000 fills it from the faceScale fields of EquipParamProtector in the order ScaleX, ScaleZ, MaxX, MaxZ")]
    public Vector4 LoadingFaceScale;
}
