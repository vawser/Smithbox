using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXEnvMapRegionManager. Draws the environment maps of the map's box shaped regions over the scene, with fades between them.</summary>
[GameClass("GXSR::GXEnvMapRegionManager", Vtable = 0x3242B68, Size = 0x480)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x480)]
public unsafe struct GXEnvMapRegionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1AA7E0 stores it; 1AAC30 allocates RegionConstants from it")]
    public nint Allocator;

    [FieldOffset(0x18)]
    [Source("1AAC30 sets it when everything is made; 1AB370 and 1AD970 do nothing before")]
    public bool IsInitialized;

    [FieldOffset(0x20)]
    [Source("list allocator, 1B8500")]
    public nint ActiveRegionsAllocator;

    /// <summary>List of the handles of the regions in use.</summary>
    [FieldOffset(0x28)]
    [Source("1AB370 adds the handle of a new region (1B6860); 1B34A0 looks a handle up in it")]
    public nint ActiveRegionsBegin;

    [FieldOffset(0x30)]
    [Source("1B6860 grows it; 1ABE90 sets it back to the start")]
    public nint ActiveRegionsEnd;

    [FieldOffset(0x38)]
    [Source("list capacity")]
    public nint ActiveRegionsCapacityEnd;

    [FieldOffset(0x40)]
    [Source("1AAB10 frees SortedRegionsBegin with it")]
    public nint RegionsAllocator;

    /// <summary>List of the regions, lowest priority first.</summary>
    [FieldOffset(0x48)]
    [Source("1B3510 puts a region of 10h bytes (pointer and handle) in before the first with a higher Priority")]
    public nint SortedRegionsBegin;

    [FieldOffset(0x50)]
    [Source("1B3510 adds at it; 1ABE90 sets it back to the start")]
    public nint SortedRegionsEnd;

    [FieldOffset(0x58)]
    [Source("cleared with the two before it by 1AAB10")]
    public nint SortedRegionsCapacityEnd;

    /// <summary>Table of the regions.</summary>
    [FieldOffset(0x60)]
    [Source("1AAC30 makes MaxRegionCount entries of 70h bytes; a handle's low 16 bits are the index (1B34A0)")]
    public nint Regions;

    [FieldOffset(0x68)]
    [Source("1AAC30 stores its argument, 200h when that is 0")]
    public uint MaxRegionCount;

    [FieldOffset(0x6C)]
    [Source("1AB370 searches the next free entry of Regions from here; starts at -1")]
    public uint LastRegionIndex;

    /// <summary>Not named yet. Seen: copied to GXSR::GXEnvMapRegionManager+74 InvalidRegionHandle.</summary>
    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    [Source("1AB370 returns it when no region could be made; starts at -1")]
    public int InvalidRegionHandle;

    [FieldOffset(0x80)]
    [Source("1AA3C0 fills it with the start values; 1AAA50 releases its textures")]
    public EnvMapRegion DefaultRegion;

    [FieldOffset(0x1D0)]
    [Source("1AAC30 makes it with 1x1x1 texel")]
    public GXTexture3D* DefaultIrradianceTexture;

    /// <summary>One shader for each mix of diffuse and specular light, parallax, blend of two maps, and highlight emphasis.</summary>
    [FieldOffset(0x1D8)]
    [Source("1B2DE0 loads \"GXEnvMapRegion[Box]...\" for five kinds of map ([Diff], [Spc], [SpcPcc], [DiffSpc], [DiffSpcPcc]), with and without [Lerp], with and without [Eh]")]
    public fixed ulong RegionShaders[20];

    [FieldOffset(0x278)]
    [Source("1B2DE0 loads \"GXEnvMapRegion[Stencil]\"")]
    public nint StencilPixelShader;

    [FieldOffset(0x280)]
    [Source("1B2DE0 loads \"GXEnvMapRegion\"")]
    public nint VertexShader;

    [FieldOffset(0x288)]
    [Source("1B2DE0 makes it from VertexShader; 1B38D0 binds it")]
    public nint InputLayout;

    [FieldOffset(0x290)]
    [Source("1B31A0 makes it for 1F0h bytes (364480); 1AEDC0 fills it for each region it draws")]
    public nint RegionConstantBuffer;

    /// <summary>Corners of the box that is drawn for a region.</summary>
    [FieldOffset(0x298)]
    [Source("1B31A0 makes it with 60h bytes from the table at 3113530")]
    public nint BoxVertexBuffer;

    [FieldOffset(0x2A0)]
    [Source("1B31A0 makes it with 1Ch bytes from the table at 3113590")]
    public nint BoxIndexBuffer;

    [FieldOffset(0x2A8)]
    [Source("1AAC30 makes it as a \"CGBlendState\"")]
    public nint BlendState;

    /// <summary>Depth and stencil settings of the drawing steps.</summary>
    [FieldOffset(0x2B0)]
    [Source("1AAC30 creates them in two groups of nine pairs")]
    public fixed ulong DepthStencilStates[36];

    [FieldOffset(0x3D0)]
    [Source("1AA7E0 constructs it; 1AB370 and 1ABE90 hold it while they change the regions")]
    public DLPlainSpinLock RegionsLock;

    /// <summary>Size on screen at which a region without its own draw distance is hidden: half the diagonal of its box as a part of the screen's height.</summary>
    [FieldOffset(0x3E0)]
    [Source("1AB370 passes it to 1AD610 when the region has no draw distance of its own; that divides the region's size by it and a fixed view angle; starts at 0.1")]
    public float DefaultDistanceScreenSize;

    /// <summary>Part of the draw distance after which the region fades.</summary>
    [FieldOffset(0x3E4)]
    [Source("1AB370 takes this part of the draw distance off for a region without a fade length; starts at 0.9")]
    public float DefaultFadeStartRatio;

    /// <summary>Regions also give diffuse light.</summary>
    [FieldOffset(0x3E8)]
    [Source("label \"Enable Ambient Diffuse\" in 1B0FE0")]
    public bool IsDiffuseEnabled;

    [FieldOffset(0x3EC)]
    [Source("label \"Sampling Position Offset\" in 1B0FE0; starts at 1")]
    public float SamplingOffset;

    [FieldOffset(0x3F0)]
    [Source("label \"Force Disable Parallax Corrected\" in 1B0FE0")]
    public bool ForcesParallaxOff;

    /// <summary>DrawDistanceOverride and DrawMarginOverride are used for every region.</summary>
    [FieldOffset(0x3F1)]
    [Source("label \"Force Override Draw Distance\" in 1B0FE0")]
    public bool OverridesDistances;

    [FieldOffset(0x3F4)]
    [Source("label \"Override Draw Distance\" in 1B0FE0; 1AD970 reads it")]
    public float DrawDistanceOverride;

    [FieldOffset(0x3F8)]
    [Source("label \"Override Draw DistanceMargin\" in 1B0FE0; 1AD970 reads it")]
    public float DrawMarginOverride;

    [FieldOffset(0x400)]
    [Source("1AAC30 makes it")]
    public GXTextureAmbientCommandTask* AmbientTask;

    /// <summary>Table of the shader values of each region.</summary>
    [FieldOffset(0x408)]
    [Source("1AAC30 makes MaxRegionCount entries of 130h bytes; 1AB370 fills the entry of a new region with its matrices")]
    public nint RegionConstants;

    [FieldOffset(0x410)]
    [Source("18A7E0 clears DebugShownRegion when it is not open")]
    public nint DebugMenu;

    [FieldOffset(0x418)]
    [Source("1B1C90 stores the menu \"EnvMapRegion Param\" here")]
    public nint DebugParamMenu;

    /// <summary>Debug: menu with all regions.</summary>
    [FieldOffset(0x420)]
    [Source("1AB370 adds each new region to it (1B6360, kind 0)")]
    public nint DebugAllRegionsMenu;

    [FieldOffset(0x428)]
    [Source("1B1F40 stores the region list of the \"Singular Param Tweaker\" here; 1B6360 adds to it for kind 1")]
    public nint DebugParamRegionsMenu;

    /// <summary>Debug: menu with the regions around the camera.</summary>
    [FieldOffset(0x430)]
    [Source("1AD970 keeps the regions that hold the camera in it")]
    public nint DebugCameraRegionsMenu;

    [FieldOffset(0x438)]
    [Source("label \"Enable Depth Bounds Test\" in 1B0FE0; starts on")]
    public bool UsesDepthBounds;

    [FieldOffset(0x439)]
    [Source("label \"Enable Stencil Test\" in 1B0FE0; starts on")]
    public bool UsesStencilTest;

    [FieldOffset(0x43A)]
    [Source("1AEDC0 and 1AE590 only draw the stencil pass for large regions while it is set")]
    public bool UsesStencilPass;

    [FieldOffset(0x43C)]
    [Source("1AEDC0 draws the stencil pass when the region's size on screen is larger; starts at 0.2")]
    public float StencilPassMinScreenSize;

    [FieldOffset(0x440)]
    [Source("label \"Enable Stencil Test Optimize\" in 1B0FE0")]
    public bool OptimizesStencilTest;

    [FieldOffset(0x441)]
    [Source("label \"Force Disable Ambient Specular\" in 1B0FE0")]
    public bool ForcesSpecularOff;

    [FieldOffset(0x442)]
    [Source("label \"Force Disable Ambient Diffuse\" in 1B0FE0")]
    public bool ForcesDiffuseOff;

    [FieldOffset(0x448)]
    [Source("1B2DE0 loads \"GXEnvMapRegion_Dbg\"")]
    public nint DebugPixelShader;

    [FieldOffset(0x450)]
    [Source("1B2DE0 loads \"GXEnvMapRegion_DbgA1\"")]
    public nint DebugA1Shader;

    [FieldOffset(0x458)]
    [Source("1B2DE0 loads \"GXEnvMapRegion_DbgFade\"")]
    public nint DebugFadeShader;

    [FieldOffset(0x460)]
    [Source("label \"Singular Param Tweaker\" in 1B0FE0; starts on")]
    public bool UsesSingleParamMenu;

    /// <summary>Debug: region picked in the menu.</summary>
    [FieldOffset(0x464)]
    [Source("1AD970 draws an extra pass while it is not -1; 18A7E0 resets it with the menu")]
    public int DebugShownRegion;

    [FieldOffset(0x46C)]
    [Source("label \"Force Disable FullScreen Draw\" in 1B0FE0")]
    public bool ForcesFullScreenOff;

    [FieldOffset(0x46D)]
    [Source("label \"Calculate\" under \"Camera Intersect\" in 1B0FE0; 1AD970 only then keeps DebugCameraRegionsMenu up to date")]
    public bool ListsCameraRegions;

    [FieldOffset(0x470)]
    [Source("label \"Debug Render Mode\" in 1B0FE0 with \"None\" first; 0 is none")]
    public int DebugRenderMode;
}
