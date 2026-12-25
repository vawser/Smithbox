using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXEnvMapRegionManager. Draws the environment maps of the map's box shaped regions over the scene, with fades between them.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x3E63AE0, Size = 0x6B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6B0)]
public unsafe struct GXEnvMapRegionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("2400560 stores it; 24079E0 allocates RegionConstants from it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("set at the end of 24079E0; 2406670 and 24067A0 do nothing without it")]
    public bool IsInitialized;

    [FieldOffset(0x20)]
    [Source("the constructor 2400560 stores it; 2400B00 frees the list with it")]
    public nint ActiveRegionsAllocator;

    /// <summary>List of the handles of the regions in use.</summary>
    [FieldOffset(0x28)]
    [Source("24067A0 walks it for the regions to draw; 2406670 takes a removed region out")]
    public nint ActiveRegionsBegin;

    [FieldOffset(0x30)]
    [Source("24065B0 and 2406670")]
    public nint ActiveRegionsEnd;

    [FieldOffset(0x38)]
    [Source("the constructor 2400560 sets up the list with it; 2400B00 clears it")]
    public nint ActiveRegionsCapacityEnd;

    [FieldOffset(0x40)]
    [Source("2408050 allocates Regions from it")]
    public nint RegionsAllocator;

    /// <summary>Table of the regions.</summary>
    [FieldOffset(0x48)]
    [Source("2408050 makes MaxRegionCount entries of 70h bytes; a handle's low 16 bits are the index")]
    public nint Regions;

    [FieldOffset(0x50)]
    [Source("2408050 stores the number of entries of Regions")]
    public uint RegionCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    [Source("2408050 sets it after making Regions and frees them first when it is already set")]
    public bool AreRegionsAllocated;

    [FieldOffset(0x80)]
    [Source("24079E0 stores its argument, 200h when that is 0")]
    public uint MaxRegionCount;

    /// <summary>Not named yet. Seen: passed as rdx to 235C840; set to -1.</summary>
    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    [Source("2403F70 returns it when no region could be made; starts at -1")]
    public int InvalidRegionHandle;

    [FieldOffset(0x1E0)]
    [Source("24079E0 makes it with 1x1x1 texel")]
    public GXTexture3D* DefaultIrradianceTexture;

    /// <summary>Pixel shaders by kind of map and kind of blend. Every second entry stays empty.</summary>
    [FieldOffset(0x1E8)]
    [Source("240E8B0 loads \"GXEnvMapRegion%s%s%s%s\" for five kinds of map ([Diff], [Spc] and so on), five kinds of blend ([Lerp], [PreLerp] and so on), always the one without [Eh], into every second entry")]
    public fixed ulong RegionShaders[50];

    [FieldOffset(0x378)]
    [Source("240E8B0 loads \"GXEnvMapRegion[Stencil]\"")]
    public nint StencilPixelShader;

    [FieldOffset(0x380)]
    [Source("240E8B0 loads \"GXEnvMapRegion\"")]
    public nint VertexShader;

    [FieldOffset(0x388)]
    [Source("240E8B0 loads \"GXEnvMapRegion_CopyCubeToCube\"")]
    public nint CopyCubeShader;

    [FieldOffset(0x390)]
    [Source("240E8B0 loads \"GXEnvMapRegion_CopyCubeToCubeLerp\"")]
    public nint BlendCubesShader;

    [FieldOffset(0x398)]
    [Source("240E8B0 loads \"GXEnvMapRegion_Copy3DTo3D\"")]
    public nint CopyVolumeShader;

    [FieldOffset(0x3A0)]
    [Source("240E8B0 loads \"GXEnvMapRegion_Copy3DTo3DLerp\"")]
    public nint BlendVolumesShader;

    [FieldOffset(0x3A8)]
    [Source("240E8B0 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x3B0)]
    [Source("2401150 fills its 240h bytes for each region it draws")]
    public nint RegionConstantBuffer;

    /// <summary>Corners of the box that is drawn for a region.</summary>
    [FieldOffset(0x3B8)]
    [Source("240BD90 makes it with 60h bytes; 240F9A0 binds it with 0Ch bytes per vertex")]
    public nint BoxVertexBuffer;

    [FieldOffset(0x3C0)]
    [Source("240BD90 makes it with 1Ch bytes; 240F9A0 binds it")]
    public nint BoxIndexBuffer;

    [FieldOffset(0x3C8)]
    [Source("24079E0 creates it through 23A93A0")]
    public nint BlendState;

    /// <summary>Depth and stencil settings of the drawing steps.</summary>
    [FieldOffset(0x3D0)]
    [Source("24079E0 creates them in three groups of nine pairs")]
    public fixed ulong DepthStencilStates[54];

    [FieldOffset(0x580)]
    [Source("24079E0 makes it with an edge of 64 and 7 mip levels")]
    public GXTextureCube* BlendedCubeSmall;

    [FieldOffset(0x588)]
    [Source("24079E0 makes it with an edge of 128 and 8 mip levels")]
    public GXTextureCube* BlendedCubeMedium;

    [FieldOffset(0x590)]
    [Source("24079E0 makes it with an edge of 256 and 8 mip levels")]
    public GXTextureCube* BlendedCubeLarge;

    [FieldOffset(0x598)]
    [Source("24079E0 makes BlendedVolumes with this edge, 256 at most; 2401150 only uses them for irradiance volumes that fit")]
    public uint BlendedVolumeSize;

    /// <summary>One of four textures that hold the blend of two irradiance volumes.</summary>
    [FieldOffset(0x5A0)]
    [Source("24079E0 makes it; 2401150 binds the four when two irradiance volumes are blended")]
    public GXTexture3D* BlendedVolume0;

    [FieldOffset(0x5A8)]
    [Source("24079E0 and 2401150")]
    public GXTexture3D* BlendedVolume1;

    [FieldOffset(0x5B0)]
    [Source("24079E0 and 2401150")]
    public GXTexture3D* BlendedVolume2;

    [FieldOffset(0x5B8)]
    [Source("24079E0 and 2401150")]
    public GXTexture3D* BlendedVolume3;

    [FieldOffset(0x5E0)]
    [Source("the constructor 2400560 calls the lock's constructor 293CEC0 on it; 24065B0, 2406670 and 2403F70 hold it while they change the regions")]
    public DLPlainLightMutex RegionsLock;

    /// <summary>Part of the view a region must fill to be drawn, 0.1 for a tenth. Only for regions without a draw distance.</summary>
    [FieldOffset(0x610)]
    [Source("2403F70 passes it to 2403C40, which finds the distance at which the region fills this part of the view; used when the region has no draw distance of its own; starts at 0.1")]
    public float DefaultDistanceScreenSize;

    /// <summary>Part of the draw distance after which the region fades.</summary>
    [FieldOffset(0x614)]
    [Source("2403F70 takes this part of the draw distance off for a region without a fade length; starts at 0.9")]
    public float DefaultFadeStartRatio;

    [FieldOffset(0x61A)]
    [Source("24067A0 uses DrawDistanceOverride and FadeLengthOverride for every region while it is set")]
    public bool OverridesDistances;

    [FieldOffset(0x61C)]
    [Source("24067A0 uses it in place of the region's own distance")]
    public float DrawDistanceOverride;

    [FieldOffset(0x620)]
    [Source("label Override Draw DistanceMargin in 2404BD0; 24067A0 puts it in place of the region's own margin while OverridesDistances is set")]
    public float DrawDistanceMarginOverride;

    [FieldOffset(0x626)]
    [Source("2401150 then blends the two irradiance volumes into textures first when the region is large on screen")]
    public bool PreBlendsLargeRegions;

    [FieldOffset(0x628)]
    [Source("2401150 compares the region's size on screen (240E170) with it; starts at 0.8")]
    public float PreBlendMinScreenSize;

    [FieldOffset(0x638)]
    [Source("24079E0 makes it")]
    public GXTextureAmbientCommandTask* AmbientTask;

    /// <summary>Table of the shader values of each region.</summary>
    [FieldOffset(0x640)]
    [Source("24079E0 makes MaxRegionCount entries of 130h bytes; 2403F70 fills the entry of a new region with its matrices")]
    public nint RegionConstants;

    [FieldOffset(0x648)]
    [Source("240AEDF clears DebugShownRegion when it is not open")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x650)]
    public ulong Unk_650;

    /// <summary>Debug: menu with all regions.</summary>
    [FieldOffset(0x658)]
    [Source("2403F70 adds each new region to it (240B160, kind 0)")]
    public nint DebugAllRegionsMenu;

    /// <summary>Not named yet. Seen: compared with GXSR::GXEnvMapRegionManager+658 DebugAllRegionsMenu; passed as rcx to 290DE0; tested for 0.</summary>
    [FieldOffset(0x660)]
    public ulong Unk_660;

    /// <summary>Debug: menu with the regions around the camera.</summary>
    [FieldOffset(0x668)]
    [Source("24067A0 keeps the regions that hold the camera in it")]
    public nint DebugCameraRegionsMenu;

    [FieldOffset(0x672)]
    [Source("2401150 and 2408940 only draw the stencil pass for large regions while it is set")]
    public bool UsesStencilPass;

    [FieldOffset(0x674)]
    [Source("2401150 draws the stencil pass when the region's size on screen is larger; starts at 0.2")]
    public float StencilPassMinScreenSize;

    [FieldOffset(0x680)]
    [Source("240E8B0 loads \"GXEnvMapRegion_Dbg\"")]
    public nint DebugPixelShader;

    [FieldOffset(0x688)]
    [Source("240E8B0 loads \"GXEnvMapRegion_DbgA1\"")]
    public nint DebugA1Shader;

    [FieldOffset(0x690)]
    [Source("240E8B0 loads \"GXEnvMapRegion_DbgFade\"")]
    public nint DebugFadeShader;

    /// <summary>Debug: region picked in the menu.</summary>
    [FieldOffset(0x69C)]
    [Source("24067A0 draws an extra pass while it is not -1; 240AEDF resets it with the menu")]
    public int DebugShownRegion;

    [FieldOffset(0x6A5)]
    [Source("24067A0 only keeps DebugCameraRegionsMenu up to date while it is set")]
    public bool ListsCameraRegions;
}
