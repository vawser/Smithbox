using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrAsmModelRes points to at 0x30. It has no vtable, so the game doesn't tell its name. One part of ChrAsmModelRes: the model in use and the one that is being loaded</summary>
[GameClass("CS::ChrAsmModelRes+30", Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct ChrAsmPartSlot
{
    /// <summary>Model in use, -1 for none.</summary>
    [FieldOffset(0x0)]
    [Source("9E8630 copies LoadingModelId here when the part is put in place")]
    public int ModelId;

    /// <summary>Model that is being loaded, or the one in use.</summary>
    [FieldOffset(0x4)]
    [Source("9E86F0 stores the wanted model and compares it with ModelId")]
    public int LoadingModelId;

    /// <summary>Loaded model file in use.</summary>
    [FieldOffset(0x8)]
    [Source("9E8630 gives the old one to the delayed delete and stores LoadingFiles")]
    public nint Files;

    /// <summary>Model file that is being loaded.</summary>
    [FieldOffset(0x10)]
    [Source("9E86F0 stores the file it asked for; 9E8630 moves it to Files")]
    public nint LoadingFiles;

    /// <summary>Model masks 96 to 127 that this part hides.</summary>
    [FieldOffset(0x18)]
    [Source("9E8360 joins it over all slots and takes the bits out of the fourth part of the model mask")]
    public uint HiddenMask4;

    /// <summary>HiddenMask4 of the model that is being loaded.</summary>
    [FieldOffset(0x1C)]
    [Source("9E8630 moves it to HiddenMask4")]
    public uint LoadingHiddenMask4;

    /// <summary>Model masks 64 to 95 that this part hides.</summary>
    [FieldOffset(0x20)]
    [Source("9E8360 does the same for the third part")]
    public uint HiddenMask3;

    /// <summary>HiddenMask3 of the model that is being loaded.</summary>
    [FieldOffset(0x24)]
    [Source("9E8630 moves it to HiddenMask3")]
    public uint LoadingHiddenMask3;

    /// <summary>Model masks 32 to 63 that this part hides.</summary>
    [FieldOffset(0x28)]
    [Source("9E8360 does the same for the second part")]
    public uint HiddenMask2;

    /// <summary>HiddenMask2 of the model that is being loaded.</summary>
    [FieldOffset(0x2C)]
    [Source("9E8630 moves it to HiddenMask2")]
    public uint LoadingHiddenMask2;

    /// <summary>Model masks 0 to 31 that this part hides.</summary>
    [FieldOffset(0x30)]
    [Source("9E8360 does the same for the first part")]
    public uint HiddenMask1;

    /// <summary>HiddenMask1 of the model that is being loaded.</summary>
    [FieldOffset(0x34)]
    [Source("9E8630 moves it to HiddenMask1")]
    public uint LoadingHiddenMask1;

    /// <summary>The part is left out of ray tracing.</summary>
    [FieldOffset(0x40)]
    [Source("9E8630 copies 41, which 9E86F0 reads from ChrEquipModelParam.isNoRayTracing")]
    public bool IsNoRayTracing;

    /// <summary>IsNoRayTracing of the model that is being loaded.</summary>
    [FieldOffset(0x41)]
    [Source("9E86F0 stores ChrEquipModelParam.isNoRayTracing")]
    public bool IsLoadingNoRayTracing;

    /// <summary>ChrEquipModelParam rayTracingCullingMode of the part.</summary>
    [FieldOffset(0x42)]
    [Source("9E8630 copies 43, which comes from ChrEquipModelParam")]
    public byte RayTracingCullingMode;

    /// <summary>RayTracingCullingMode of the model that is being loaded.</summary>
    [FieldOffset(0x43)]
    [Source("9E86F0 stores the value of ChrEquipModelParam")]
    public byte LoadingCullingMode;

    /// <summary>ChrEquipModelParam rayTracingBLASRebuildType of the part.</summary>
    [FieldOffset(0x44)]
    [Source("9E8630 copies 45, which comes from ChrEquipModelParam")]
    public byte RayTracingRebuildType;

    /// <summary>RayTracingRebuildType of the model that is being loaded.</summary>
    [FieldOffset(0x45)]
    [Source("9E86F0 stores the value of ChrEquipModelParam")]
    public byte LoadingRebuildType;
}
