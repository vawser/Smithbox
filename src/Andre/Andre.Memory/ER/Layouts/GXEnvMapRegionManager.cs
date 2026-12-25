using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXEnvMapRegionManager. Draws the environment maps of the map's box shaped regions over the scene, with fades between them.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x2F1EB20, Size = 0x690)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x690)]
public unsafe struct GXEnvMapRegionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1A8A380 stores it; 1A8F130 allocates RegionConstants from it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("set at the end of 1A8F130; 1A8E050 and 1A8E180 do nothing without it")]
    public bool IsInitialized;

    [FieldOffset(0x20)]
    [Source("list allocator, 1A89500")]
    public nint ActiveRegionsAllocator;

    /// <summary>List of the handles of the regions in use.</summary>
    [FieldOffset(0x28)]
    [Source("1A8E180 walks it for the regions to draw; 1A8E050 takes a removed region out")]
    public nint ActiveRegionsBegin;

    [FieldOffset(0x30)]
    [Source("1A8DF90 and 1A8E050")]
    public nint ActiveRegionsEnd;

    [FieldOffset(0x38)]
    [Source("list capacity")]
    public nint ActiveRegionsCapacityEnd;

    [FieldOffset(0x40)]
    [Source("1A8F7A0 allocates Regions from it")]
    public nint RegionsAllocator;

    /// <summary>Table of the regions.</summary>
    [FieldOffset(0x48)]
    [Source("1A8F7A0 makes MaxRegionCount entries of 70h bytes; a handle's low 16 bits are the index")]
    public nint Regions;

    [FieldOffset(0x50)]
    [Source("1A8F7A0 stores the number of entries of Regions")]
    public uint RegionCapacity;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; set to argument rdx.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x78)]
    [Source("1A8F7A0 sets it after making Regions and frees them first when it is already set")]
    public bool AreRegionsAllocated;

    [FieldOffset(0x80)]
    [Source("1A8F130 stores its argument, 200h when that is 0")]
    public uint MaxRegionCount;

    /// <summary>Not named yet. Seen: passed as rdx to 1A28820; set to -1.</summary>
    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0x88)]
    [Source("1A8D9F0 returns it when no region could be made; starts at -1")]
    public int InvalidRegionHandle;

    [FieldOffset(0x1E0)]
    [Source("1A8F130 makes it with 1x1x1 texel")]
    public GXTexture3D* DefaultIrradianceTexture;

    /// <summary>Pixel shaders by kind of map and kind of blend. Every second entry stays empty.</summary>
    [FieldOffset(0x1E8)]
    [Source("1A92CE0 loads \"GXEnvMapRegion%s%s%s%s\" for five kinds of map ([Diff], [Spc] and so on), five kinds of blend ([Lerp], [PreLerp] and so on), always the one without [Eh], into every second entry")]
    public fixed ulong RegionShaders[50];

    [FieldOffset(0x378)]
    [Source("1A92CE0 loads \"GXEnvMapRegion[Stencil]\"")]
    public nint StencilPixelShader;

    [FieldOffset(0x380)]
    [Source("1A92CE0 loads \"GXEnvMapRegion\"")]
    public nint VertexShader;

    [FieldOffset(0x388)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_CopyCubeToCube\"")]
    public nint CopyCubeShader;

    [FieldOffset(0x390)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_CopyCubeToCubeLerp\"")]
    public nint BlendCubesShader;

    [FieldOffset(0x398)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_Copy3DTo3D\"")]
    public nint CopyVolumeShader;

    [FieldOffset(0x3A0)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_Copy3DTo3DLerp\"")]
    public nint BlendVolumesShader;

    [FieldOffset(0x3A8)]
    [Source("1A92CE0 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0x3B0)]
    [Source("1A8ACD0 fills its 240h bytes for each region it draws")]
    public nint RegionConstantBuffer;

    /// <summary>Corners of the box that is drawn for a region.</summary>
    [FieldOffset(0x3B8)]
    [Source("1A92520 makes it with 60h bytes; 1A938A0 binds it with 0Ch bytes per vertex")]
    public nint BoxVertexBuffer;

    [FieldOffset(0x3C0)]
    [Source("1A92520 makes it with 1Ch bytes; 1A938A0 binds it")]
    public nint BoxIndexBuffer;

    [FieldOffset(0x3C8)]
    [Source("1A8F130 creates it through 19F2210")]
    public nint BlendState;

    /// <summary>Depth and stencil settings of the drawing steps.</summary>
    [FieldOffset(0x3D0)]
    [Source("1A8F130 creates them in three groups of nine pairs")]
    public fixed ulong DepthStencilStates[54];

    [FieldOffset(0x580)]
    [Source("1A8F130 makes it with an edge of 64 and 7 mip levels")]
    public GXTextureCube* BlendedCubeSmall;

    [FieldOffset(0x588)]
    [Source("1A8F130 makes it with an edge of 128 and 8 mip levels")]
    public GXTextureCube* BlendedCubeMedium;

    [FieldOffset(0x590)]
    [Source("1A8F130 makes it with an edge of 256 and 8 mip levels")]
    public GXTextureCube* BlendedCubeLarge;

    [FieldOffset(0x598)]
    [Source("1A8F130 makes BlendedVolumes with this edge, 256 at most; 1A8ACD0 only uses them for irradiance volumes that fit")]
    public uint BlendedVolumeSize;

    /// <summary>One of four textures that hold the blend of two irradiance volumes.</summary>
    [FieldOffset(0x5A0)]
    [Source("1A8F130 makes it; 1A8ACD0 binds the four when two irradiance volumes are blended")]
    public GXTexture3D* BlendedVolume0;

    [FieldOffset(0x5A8)]
    [Source("1A8F130 and 1A8ACD0")]
    public GXTexture3D* BlendedVolume1;

    [FieldOffset(0x5B0)]
    [Source("1A8F130 and 1A8ACD0")]
    public GXTexture3D* BlendedVolume2;

    [FieldOffset(0x5B8)]
    [Source("1A8F130 and 1A8ACD0")]
    public GXTexture3D* BlendedVolume3;

    [FieldOffset(0x5E0)]
    [Source("1A8DF90, 1A8E050 and 1A8D9F0 hold it while they change the regions")]
    public nint RegionsLock;

    /// <summary>Size on screen below which a region without a draw distance is hidden.</summary>
    [FieldOffset(0x5F0)]
    [Source("inferred: 1A8D9F0 passes it with the size of the region to 1A8D6D0 when the region has no draw distance of its own; starts at 0.1")]
    public float DefaultDistanceScreenSize;

    /// <summary>Part of the draw distance after which the region fades.</summary>
    [FieldOffset(0x5F4)]
    [Source("1A8D9F0 takes this part of the draw distance off for a region without a fade length; starts at 0.9")]
    public float DefaultFadeStartRatio;

    [FieldOffset(0x5FA)]
    [Source("1A8E180 uses DrawDistanceOverride and FadeLengthOverride for every region while it is set")]
    public bool OverridesDistances;

    [FieldOffset(0x5FC)]
    [Source("1A8E180 uses it in place of the region's own distance")]
    public float DrawDistanceOverride;

    [FieldOffset(0x600)]
    [Source("1A8E180 puts it in place of the region's own fade length")]
    public float FadeLengthOverride;

    [FieldOffset(0x606)]
    [Source("1A8ACD0 then blends the two irradiance volumes into textures first when the region is large on screen")]
    public bool PreBlendsLargeRegions;

    [FieldOffset(0x608)]
    [Source("1A8ACD0 compares the region's size on screen (1A926C0) with it; starts at 0.8")]
    public float PreBlendMinScreenSize;

    [FieldOffset(0x618)]
    [Source("1A8F130 makes it")]
    public GXTextureAmbientCommandTask* AmbientTask;

    /// <summary>Table of the shader values of each region.</summary>
    [FieldOffset(0x620)]
    [Source("1A8F130 makes MaxRegionCount entries of 130h bytes; 1A8D9F0 fills the entry of a new region with its matrices")]
    public nint RegionConstants;

    [FieldOffset(0x628)]
    [Source("1A91710 clears DebugShownRegion when it is not open")]
    public nint DebugMenu;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x630)]
    public ulong Unk_630;

    /// <summary>Debug: menu with all regions.</summary>
    [FieldOffset(0x638)]
    [Source("1A8D9F0 adds each new region to it (1A91940, kind 0)")]
    public nint DebugAllRegionsMenu;

    /// <summary>Not named yet. Seen: compared with GXSR::GXEnvMapRegionManager+638 DebugAllRegionsMenu; passed as rcx to 13B4E0; tested for 0.</summary>
    [FieldOffset(0x640)]
    public ulong Unk_640;

    /// <summary>Debug: menu with the regions around the camera.</summary>
    [FieldOffset(0x648)]
    [Source("1A8E180 keeps the regions that hold the camera in it")]
    public nint DebugCameraRegionsMenu;

    [FieldOffset(0x652)]
    [Source("1A8ACD0 and 1A8F890 only draw the stencil pass for large regions while it is set")]
    public bool UsesStencilPass;

    [FieldOffset(0x654)]
    [Source("1A8ACD0 draws the stencil pass when the region's size on screen is larger; starts at 0.2")]
    public float StencilPassMinScreenSize;

    [FieldOffset(0x660)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_Dbg\"")]
    public nint DebugPixelShader;

    [FieldOffset(0x668)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_DbgA1\"")]
    public nint DebugA1Shader;

    [FieldOffset(0x670)]
    [Source("1A92CE0 loads \"GXEnvMapRegion_DbgFade\"")]
    public nint DebugFadeShader;

    /// <summary>Debug: region picked in the menu.</summary>
    [FieldOffset(0x67C)]
    [Source("1A8E180 draws an extra pass while it is not -1; 1A91710 resets it with the menu")]
    public int DebugShownRegion;

    [FieldOffset(0x685)]
    [Source("1A8E180 only keeps DebugCameraRegionsMenu up to date while it is set")]
    public bool ListsCameraRegions;
}
